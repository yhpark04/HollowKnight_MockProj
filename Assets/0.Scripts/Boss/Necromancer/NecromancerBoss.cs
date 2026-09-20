using UnityEngine;
using System.Collections.Generic;

public class NecromancerBoss : MonoBehaviour, IDamageable, ISoulSource
{
    [Header("References")]
    [SerializeField] private Animator _animator;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _facingDirection = 1f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private int contactDamage = 1;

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
    
    [SerializeField] private float _dropHeight = 7f;
    [SerializeField] private float _dropDelay = 0.4f;
    [SerializeField] private float _normalGravityScale = 1f;
    [SerializeField] private float _dropGravityScale = 3f;

    [SerializeField] private Transform boomerangSpawnPoint;
    [SerializeField] private NecromancerBoomerang boomerangPrefab;
    [SerializeField] private int soulAmount = 11; 

    [SerializeField] private float _defeatDuration = 1.2f;
    [SerializeField] private int _maxHealth = 20;
    private int _currentHealth;

    public float DefeatDuration => _defeatDuration;

    private NecromancerBoomerang _activateBoomerang;
    public bool IsBoomerangActive => _activateBoomerang != null;
    

    private Node _rootNode;
    private Transform playerTransform;

    private float dashDirection;

    public Animator Animator => _animator;
    public Rigidbody2D Rigidbody => _rb;

    public float PrepareVanishDuration => prepareVanishDuration;
    public float VanishDuration => vanishDuration;
    public float DashSpeed => _dashSpeed;
    public float DashChargeTime => _dashChargeTime;

    public float DropHeight => _dropHeight;
    public float DropDelay => _dropDelay;
    

    public bool IsActive { get; private set; }
    public bool IsDefeated {  get; private set; }


    public NecromancerAttackSelector CurrentAttack { get; set; }

    public int SoulAmount => SoulAmount;

    private void Awake()
    {
        _rb.gravityScale = 0f;

        BuildBehaviourTree();
    }

    private void Start()
    {
        _currentHealth = _maxHealth;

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
        Debug.Log("Necromancer Boss is activated");
        IsActive = true;
        SetVisible(true);
    }


    private void BuildBehaviourTree()
    {
        _rootNode = new Selector(
            new List<Node>
            {
                CreateDefeatBranch(),
                CreateCombatBranch()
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

    private Node CreateCombatBranch()
    {
        Node combatLoop = new Repeater(new Sequence(
            new List<Node>
            {
                new SelectAttackNode(this),
                new VanishNode(this),
                new ExecuteAttackNode(this)
            }));

        return new Sequence(
            new List<Node>
            {
                new WaitForActivationNode(this),
                combatLoop
            });
    }

    public void SetVisible(bool visible)
    {
        _spriteRenderer.enabled = visible;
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

    public void TakeDamage(int damage, Vector2 sourcePosition)
    {
        if (IsDefeated)
            return;

        _currentHealth -= damage;
        _currentHealth = Mathf.Max(0, _currentHealth);
        EventBus.Publish(new SoulAddedEvent(soulAmount));

        if(_currentHealth <= 0)
        {
            IsDefeated = true;
            return;
        }
        
        _animator.Play("hurt");

    }

    public void PrepareVanish()
    {
        StopMovement();
        _rb.gravityScale = 0f;
        _animator.Play("vanish");
    }

    public void PrepareDash()
    {
        _rb.gravityScale = 0f;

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
        _rb.gravityScale = _normalGravityScale;
        Transform target = CurrentAttack.StartFromLeft ? _arenaPositions.DashRightStart : _arenaPositions.DashLeftStart;

        transform.position = new Vector3(target.position.x, transform.position.y, transform.position.z);
        StopMovement();
    }

    public void PrepareDrop()
    {
        _rb.linearVelocity = Vector2.zero;
        _rb.gravityScale = 0f;
        
        Vector3 playerPosition = playerTransform.position;

        transform.position = new Vector3(playerPosition.x, playerPosition.y + _dropHeight, transform.position.z);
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
        _rb.linearVelocity = Vector2.zero;
        _rb.gravityScale = _normalGravityScale;
    }


    public void PrepareBoomerang()
    {
        _rb.gravityScale = 0f;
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
        FightEvents.RaiseFightEnded();

        gameObject.SetActive(false);
    }


    public void StopMovement()
    {
        _rb.linearVelocity = Vector2.zero;
    }
    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer);
    }

    public void Flip(float direction)
    {
        _facingDirection = Mathf.Sign(direction);


        _spriteRenderer.flipX = _facingDirection == 1f ? false: true;
        Vector3 localPosition = boomerangSpawnPoint.localPosition;

        localPosition.x = Mathf.Abs(localPosition.x) * _facingDirection;

        boomerangSpawnPoint.localPosition = localPosition;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckContactDamage(collision.gameObject);
    }

    private void CheckContactDamage(GameObject target)
    {
        if (((1 << target.layer) & playerLayer) != 0 || target.CompareTag("Player"))
        {
            if (target.transform.root.TryGetComponent<IDamageable>(out var playerDamageable))
            {
                playerDamageable.TakeDamage(contactDamage, transform.position);
            }
        }
    }
}
