using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private static readonly int Die = Animator.StringToHash(ISDIE);
    private static readonly int Running = Animator.StringToHash(ISRUNNING);


    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Flashblink _flashblink;


    private const string ISRUNNING = "IsRunning";
    private const string ISDIE = "IsDie";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _flashblink = GetComponent<Flashblink>();
    }

    private void Start()
    {
        Player.Instance.OnPlayerDeath += Player_OnPlayerDeath;

    }

    private void Player_OnPlayerDeath(object sender, System.EventArgs e)
    {
        _animator.SetBool(Die, true);
        _flashblink.StopBlinking();
    }

    private void Update()
    {
        _animator.SetBool(Running, Player.Instance.IsRunning());

        if (Player.Instance.IsAlive())
        {
            AdjustPlayerFacingDirecton();
        }
    }


    private void AdjustPlayerFacingDirecton()
    {
        Vector3 mousePos = GameInput.Instance.GetMousePosition();
        Vector3 playerPosition = Player.Instance.GetPlayerScreenPosition();

        if (mousePos.x < playerPosition.x)
        {
            _spriteRenderer.flipX = true;
        }
        else
        {
            _spriteRenderer.flipX = false;
        }
    }

    private void OnDestroy()
    {
        Player.Instance.OnPlayerDeath -= Player_OnPlayerDeath;
    }

}
