using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent (typeof(SpriteRenderer))]
public class KnightVisual : MonoBehaviour
{
    private const string ISRUNNING = "IsRunning";
    private const string CHASINGSPEEDMULTIPLIER = "ChasingSpeedMultiplier";
    private const string ATTACK = "Attack";
    private const string TAKEHIT = "TakeHit";
    private const string ISDIE = "IsDie";

    private static readonly int Running = Animator.StringToHash(ISRUNNING);
    private static readonly int Chasing = Animator.StringToHash(CHASINGSPEEDMULTIPLIER);
    private static readonly int Attack = Animator.StringToHash(ATTACK);
    private static readonly int TakeHit = Animator.StringToHash(TAKEHIT);
    private static readonly int Die = Animator.StringToHash(ISDIE);



    [SerializeField] private EnemyAi enemyAi;
    [SerializeField] private EnemyEntity enemyEntity;
    [SerializeField] private GameObject enemyShadow;

    private Animator _animator;

    

    SpriteRenderer _spriteRenderer;

    private void Awake()    
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        enemyAi.OnEnemyAttack += _enemyAi_OnEnemyAttack;
        enemyEntity.OnTakeHit += _enemyEntity_OnTakeHit;
        enemyEntity.OnDeath += _enemyEntity_OnDeath;
    }

    

    private void Update()
    {
        _animator.SetBool(Running, enemyAi.IsRunning());
        _animator.SetFloat(Chasing, enemyAi.GetRoamingAnimationSpeed());

    }

    public void TriggerAttackAnimationTurnOff()
    {
        enemyEntity.PolygonColliderTurnOff();
    }
    public void TriggerAttackAnimationTurnOn()
    {
        enemyEntity.PolygonColliderTurnOn();
    }

    private void _enemyAi_OnEnemyAttack(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(Attack);
    }

    private void _enemyEntity_OnTakeHit(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(TakeHit);
    }

    private void _enemyEntity_OnDeath(object sender, System.EventArgs e)
    {
        _animator.SetBool(Die, true);
        _spriteRenderer.sortingOrder = -1;
        enemyShadow.SetActive(false);
    }

    private void OnDestroy()
    {
        enemyAi.OnEnemyAttack -= _enemyAi_OnEnemyAttack;
        enemyEntity.OnTakeHit -= _enemyEntity_OnTakeHit;
        enemyEntity.OnDeath -= _enemyEntity_OnDeath;
    }

}
