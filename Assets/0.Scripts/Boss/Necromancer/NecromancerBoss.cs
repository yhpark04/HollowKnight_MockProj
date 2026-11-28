using UnityEngine;
using System.Collections.Generic;

public class NecromancerBoss : EnemyMovement
{
    public NecromancerPhase CurrentPhase { get; private set; } 
        = NecromancerPhase.PhaseOne;

    [Header("References")]
    [SerializeField] private float _facingDirection = 1f;
    [SerializeField] private Collider2D _collider;

    [Header("Arena")]
    [SerializeField] private NecromancerArenaPositions _arenaPositions;

    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _groundCheckRadius = 0.2f;

    [Header("Attack")]
    [SerializeField] private float prepareVanishDuration = 0.3f;
    [SerializeField] private float vanishDuration = 0.75f;
    [SerializeField] private float _dashSpeed = 15f;
    [SerializeField] private float _dashChargeTime = 0.5f;
    
    [SerializeField] private float _dropHeight = -11.6f;
    [SerializeField] private float _dropDelay = 0.4f;
    [SerializeField] private float _dropGravityScale = 3f;

    [SerializeField] private Transform boomerangSpawnPoint;
    [SerializeField] private NecromancerBoomerang boomerangPrefab;

    [SerializeField] private float _defeatDuration = 1.2f;

    public float DefeatDuration => _defeatDuration;

    private NecromancerCoordinator _coordinator;
    public NecromancerCoordinator Coordinator => _coordinator;


    private NecromancerBoomerang _activateBoomerang;
    public bool IsBoomerangActive => _activateBoomerang != null;

    private Node _rootNode;
    private Transform playerTransform;

    private float dashDirection;

    public Animator Animator => _animator;
    public Rigidbody2D Rigidbody => _rb;
    public Collider2D Collider => _collider;

    public float PrepareVanishDuration => prepareVanishDuration;
    public float VanishDuration => vanishDuration;
    public float DashSpeed => _dashSpeed;
    public float DashChargeTime => _dashChargeTime;

    public float DropHeight => _dropHeight;
    public float DropDelay => _dropDelay;
    

    public bool IsActive { get; private set; }
    public bool IsDefeated {  get; private set; }


    public NecromancerAttackSelector CurrentAttack { get; set; }


    protected override void Awake()
    {
        base.Awake();
        _collider.enabled = false;

        StopMovement();

        BuildBehaviourTree();
    }

    protected override void Start()
    {
        base.Start();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }

    private void Update()
    {
        _rootNode?.Evaluate();
    }

    public void Activate()
    {
        IsActive = true;
        _collider.enabled = true;
        SetVisible(true);
    }
    public void ResetState()
    {
        currentHealth = maxHealth;
        IsDefeated = false;
        CurrentAttack = null;
        _activateBoomerang = null;

        StopMovement();
        _animator.Rebind();
        BuildBehaviourTree();

        Activate();
    }


    private void BuildBehaviourTree()
    {
        _rootNode = new Selector(
            new List<Node>
            {
                CreateDefeatBranch(),
                IsActiveBranch(),
            });
    }

    private Node CreateDefeatBranch()
    {
        return new Sequence(
            new List<Node>
            {
            new IsDefeatedNode(this),
            new DefeatNode(this)
            });
    }

    private Node IsActiveBranch()
    {
        return new Sequence(
            new List<Node>
            {
                new WaitForActivationNode(this),

                new Selector(
                    new List<Node>
                    {
                        CreatePhase1Branch(),
                        CreatePhase2Branch()
                    })
            });
    }

    private Node CreatePhase1Branch()
    {
        Node combatLoop = new Repeater(new Sequence(
            new List<Node>
            {
                new SelectAttackNode(this),
                new VanishNode(this),
                new ExecuteAttackNode(this)
            }),
            () => CurrentPhase == NecromancerPhase.PhaseOne
        );

        return new Sequence(
            new List<Node>
            {
                new IsPhase1Node(this),
                combatLoop
            });
    }

    private Node CreatePhase2Branch()
    {
        CoordinatorNode coordinatorNode = new CoordinatorNode(this);

        Node combatLoop = new Repeater(new Sequence(
            new List<Node>
            {
                new SelectAttackNode(this),
                coordinatorNode,
                new AppearNode(this),
                new ExecuteAttackNode(this),
                new VanishOutNode(this),
                new CoordinatorCompleteNode(this, coordinatorNode)
            }),
            () =>  CurrentPhase == NecromancerPhase.PhaseTwo
        );

        return new Sequence(
            new List<Node>
            {
                new IsPhase2Node(this),
                combatLoop
            });
    }

    public void EnterPhase2()
    {
        CurrentPhase = NecromancerPhase.PhaseTwo;
    }
    public void SetVisible(bool visible)
    {
        _sr.enabled = visible;
        _collider.enabled = visible && !IsDefeated;
    }

    public void PrepareAttackPosition()
    {
        switch(CurrentAttack.AttackType)
        {
            case NecromancerAttackType.Dash:
                PrepareDash();
                break;
            case NecromancerAttackType.Drop:
                PrepareDrop();
                break;
            case NecromancerAttackType.Boomerang:
                PrepareBoomerang();
                break;
        }
    }

    public void SetCoordinator(NecromancerCoordinator coordinator)
    {
        _coordinator = coordinator;
    }

    public void SetCoordinatedAttack(NecromancerAttackSelector attack)
    {
        CurrentAttack = attack;
    }

    public override void TakeDamage(int damage, Vector2 sourcePosition)
    {
        if (IsDefeated)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        EventBus.Publish(new SoulAddedEvent(soulAmount));

        if(currentHealth <= 0)
        {
            IsDefeated = true;

            if (CurrentPhase == NecromancerPhase.PhaseTwo && _coordinator != null)
                _coordinator.OnBossDefeated(this);

            FightEvents.RaiseBossDefeated(this);
            return;
        }
        
        _animator.Play("hurt");

    }

    public void PrepareVanish()
    {
        StopMovement();
        _animator.Play("vanish");
    }

    public void PrepareDash()
    {
        StopMovement();

        if (CurrentAttack.StartFromLeft)
        {
            transform.position = _arenaPositions.DashLeftStart.position;

            dashDirection = 1f;
        }
        else
        {
            transform.position = _arenaPositions.DashRightStart.position;

            dashDirection = -1f;
        }
        
        Flip(dashDirection);
    
    }

    public void StartChargeDash()
    {
        StopMovement();
        _animator.Play("attack");
    }
    public void StartDash()
    {
        dashDirection = CurrentAttack.StartFromLeft ? 1f: -1f;
        _animator.Play("move");

        _rb.linearVelocity = new Vector2(dashDirection * _dashSpeed, 0f);
    }

    public bool HasReachedDashTarget()
    {
        
        float targetX = CurrentAttack.StartFromLeft ? _arenaPositions.DashRightStart.position.x : _arenaPositions.DashLeftStart.position.x;

        if (dashDirection > 0f)
            return transform.position.x >= targetX;
        return transform.position.x <= targetX;
    }

    public void FinishDash()
    {
        Transform target = CurrentAttack.StartFromLeft ? _arenaPositions.DashRightStart : _arenaPositions.DashLeftStart;

        transform.position = new Vector3(target.position.x, transform.position.y, transform.position.z);
        StopMovement();
    }

    public void PrepareDrop()
    {
        StopMovement();
        
        Vector3 playerPosition = playerTransform.position;

        transform.position = new Vector3(playerPosition.x, _dropHeight, transform.position.z);
    }
    public void StartDrop()
    {
        _animator.Play("DropPrepare");
    }
    public void ExecuteDrop()
    {

        _animator.Play("Drop");
        _rb.gravityScale = _dropGravityScale;
    }
    public void FinishDrop()
    {
        StopMovement();
    }


    public void PrepareBoomerang()
    {
        StopMovement();
        Transform position;

        if(CurrentAttack.StartFromLeft)
        {
            position = CurrentAttack.HighPosition ? _arenaPositions.BoomerangLeftHigh : _arenaPositions.BoomerangLeftLow;
        }
        else
        {
            position = CurrentAttack.HighPosition ? _arenaPositions.BoomerangRightHigh : _arenaPositions.BoomerangRightLow;
        }

        transform.position = position.position;

        float direction = CurrentAttack.StartFromLeft ? 1f : -1f;

        Flip(direction);
    }
    public void ThrowBoomerang()
    {
        _animator.Play("chargeAttack");
        

        _activateBoomerang = Instantiate(boomerangPrefab, boomerangSpawnPoint.position, Quaternion.identity);

        float direction = CurrentAttack.StartFromLeft ? 1f : -1f;
        BoomerangArc arc = CurrentAttack.HighPosition ? BoomerangArc.Falling : BoomerangArc.Rising;

        _activateBoomerang.Initialize(this, direction, arc);
        
    }
    public void OnBoomerangFinished()
    {
        _activateBoomerang = null;
    }

    public void StartDefeat()
    {
        StopMovement();

        _animator.Play("Dead");
    }
    public void FinishDefeat()
    {
        IsActive = false;
        gameObject.SetActive(false);
    }


    public void StopMovement()
    {
        _rb.linearVelocity = Vector2.zero;
        _rb.gravityScale = 0f;
    }
    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer);
    }

    public void Flip(float direction)
    {
        _facingDirection = Mathf.Sign(direction);


        _sr.flipX = _facingDirection == 1f ? false: true;
        Vector3 localPosition = boomerangSpawnPoint.localPosition;

        localPosition.x = Mathf.Abs(localPosition.x) * _facingDirection;

        boomerangSpawnPoint.localPosition = localPosition;

    }

}
