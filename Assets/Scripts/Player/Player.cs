using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

[SelectionBase]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    public event EventHandler OnPlayerDeath;
    public event EventHandler OnFlashBlink;


    [SerializeField] private float movingSpeed = 5f;
    [SerializeField] private int maxHealth=10;
    [SerializeField] private float damagerecoveryTime = 0.5f;
    [Header("Dash Settings")]
    [SerializeField] private int dashSpeed = 4;
    [SerializeField] private float dashTime = 0.1f;
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private float dashCoolDownTime = 0.4f;


    private Player _player;
    private Rigidbody2D _rb;
    private KnockBack _knockBack;

    private readonly float _minMovingSpeed = 0.1f;
    private bool _isRunning = false;

    private int _currentHealth;
    private bool _canTakeDamage;
    private bool _isAlive;
    private float _initialMovingSpeed;
    private bool _isDashing;

    private Camera _mainCamera;

    private void Awake()
    {
        Instance = this;
        _rb = GetComponent<Rigidbody2D>();
        _knockBack = GetComponent<KnockBack>();
        _mainCamera = Camera.main;
        _initialMovingSpeed = movingSpeed;
    }

    private void Start()
    {
        _currentHealth = maxHealth;
        _canTakeDamage = true;
        _isAlive = true;


        GameInput.Instance.onPlayerAttack += Player_OnPlayerAttack;
        GameInput.Instance.onPlayerDash += GameInput_OnPlayerDash;

    }

    private void FixedUpdate()
    {
        if (_knockBack.IsGettingKnockedBack) { return; }
        HandelMovement();
        if (_player == null)
        {
            // ѕытаемс€ найти игрока заново
            _player = FindObjectOfType<Player>();

            if (_player == null)
            {
                // »грока нет - выходим из метода
                return;
            }


        }
    }
    public bool IsAlive()
    {
        return _isAlive;
    }

    public void TakeDamage(Transform damageSource, int damage)
    {
        if (_canTakeDamage && _isAlive)
        {
            _canTakeDamage = false;
            _currentHealth = Mathf.Max(0, _currentHealth -= damage);
            Debug.Log(_currentHealth);
            _knockBack.GetKnockBack(damageSource);

            OnFlashBlink?.Invoke(this,EventArgs.Empty);

            StartCoroutine(DamageRecoveryRoutime());

        }
        Debug.Log(_currentHealth);
        DetectDeath();
    }

    public bool IsRunning()
    {
        return _isRunning;
    }


    private void DetectDeath()
    {
        if (_currentHealth <= 0 && _isAlive)
        {
            _isAlive = false;
            _knockBack.StopKnokBackMovement();
            GameInput.Instance.DisableMovement();

            OnPlayerDeath?.Invoke(this, EventArgs.Empty);

        }
    }

    private void GameInput_OnPlayerDash(object sender, System.EventArgs e)
    {
        Dash();
    }

    private void Dash()
    {
        if (!_isDashing)
        {
            StartCoroutine(DashRoutine());
        }
        
    }

    private IEnumerator DashRoutine()
    {
        _isDashing = true;
        movingSpeed *= dashSpeed;
        trailRenderer.emitting = true;
        yield return new WaitForSeconds(dashTime);

        trailRenderer.emitting = false;
        movingSpeed = _initialMovingSpeed;

        yield return new WaitForSeconds(dashCoolDownTime);
        _isDashing = false;
    }

    private IEnumerator DamageRecoveryRoutime()
    {
        yield return new WaitForSeconds(damagerecoveryTime);
        _canTakeDamage = true;
    }



   
    public Vector3 GetPlayerScreenPosition()
    {
        Vector3 playerScreenPosition = _mainCamera.WorldToScreenPoint(transform.position);
        return playerScreenPosition;
    }



    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
        ActiveWeapon.Instance.GetActiveWeapon().Attack();
    }

    private void HandelMovement()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementActions();
        inputVector = inputVector.normalized;
        _rb.MovePosition(_rb.position + inputVector * movingSpeed * Time.fixedDeltaTime);


        if (Mathf.Abs(inputVector.x)>_minMovingSpeed || Mathf.Abs(inputVector.y) > _minMovingSpeed){
            _isRunning = true;
        }
        else
        {
            _isRunning = false;
        }



    }

    private void OnDestroy()
    {
        GameInput.Instance.onPlayerAttack -= Player_OnPlayerAttack;
        GameInput.Instance.onPlayerAttack += GameInput_OnPlayerDash;

    }

}
