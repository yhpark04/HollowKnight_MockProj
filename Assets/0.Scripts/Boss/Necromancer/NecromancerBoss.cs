using UnityEngine;
using UnityEngine.UIElements;

public class NecromancerBoss : EnemyMovement
{
    [SerializeField] private int startDirection = 1;

    [Header("Attack")]
    [SerializeField] private float introDuration = 3f;
    [SerializeField] private float vanishDuration = 1f;
    public float VanishDuration => vanishDuration;
    [SerializeField] private float _dashSpeed = 15f;
    [SerializeField] private float _dropSpeed = 20f;

    [Header("Position")]
    [SerializeField] private Transform positionForDashLeft;
    [SerializeField] private Transform positionForDashRight;
    [SerializeField] private Transform positionForBoomerangHigh;
    [SerializeField] private Transform positionForBoomerangLow;
    private Transform positionForDrop;


    public Animator Animator => _animator;
    public NecromancerStateMachine StateMachine { get; private set; }
    public NecromancerStates States { get; private set; }

    public NecromancerAttackType SelectedAttack {  get; set; }

    private Transform playerTransform;
    public Transform Player => playerTransform;

    private int _currentDirection;

    protected override void Start()
    {
        base.Start();

        _currentDirection = startDirection;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            playerTransform = player.transform;
        }

        States = new NecromancerStates();
        StateMachine = new NecromancerStateMachine();

        UpdateSpriteDirection();
    }

    private void Update()
    {
        StateMachine.Tick();
    }
    public void Activate()
    {
        StateMachine.ChangeState(States.Idle, this);
    }

    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }

    private void UpdateSpriteDirection()
    {
        if (_sr != null)
        {
            _sr.flipX = _currentDirection == 1 ? false : true;
        }
    }

    public override void TakeDamage(int amount, Vector2 sourcePosition)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        EventBus.Publish(new SoulAddedEvent(soulAmount));

    }
}
