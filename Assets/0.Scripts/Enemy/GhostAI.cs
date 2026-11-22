using UnityEngine;

public class GhostAI : EnemyMovement
{
    enum EnemyState
    {
        Idle,
        Chase,
        MeleeAttack,
        Shoot,
        Cooldown,
        Die,
    };

    [Header("Floating")]
    [SerializeField] private Transform visual;
    [SerializeField] private float amp = 0.3f;
    [SerializeField] private float freq;
    private Vector3 _visualStartPosition;


    [Header("Player Detection")]
    [SerializeField] private float detectionDistance = 8f;
    [SerializeField] private float attackDistance = 1.5f;
    [SerializeField] private float verticalAlignSpeed = 3f;
    [SerializeField] private float verticalAlignTolerance = 0.2f;
    [SerializeField] private float verticalAttackTolerance = 0.5f;
    
    private Transform playerTransform;
    private PlayerUnlockAbilities _playerAbilities;


    [Header("Attack Movement")]
    [SerializeField] private float hoverSpeed = 4f;
    //[SerializeField] private Collider2D attackColl;
    [SerializeField] private float attackDuration = 0.4f;
    [SerializeField] private float meleeCooldown = 1.5f;

    [Header("Fireball")]
    [SerializeField] private Fireball _ghostFireballPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private LayerMask _ghostFireballTargets;
    [SerializeField] private float shootCooldown = 8f;


    private DeathManager _deathManager;
    private EnemyState _currentState = EnemyState.Idle;
    private float _stateTimer;
    private float _attackCooldown;
    private float _currentCooldown;
    
    private int _remainingSoul;
    private int _hitsRemaining;

    private bool _hasShot;


    public void Initialize(int coins, int soul, int health, DeathManager deathManager)
    {
        coinAmount = coins;
        maxHealth = health;

        _remainingSoul = soul;
        _hitsRemaining = health;

        _deathManager = deathManager;
    }

    protected override void Start()
    {
        base.Start();

        if (visual != null)
            _visualStartPosition = visual.localPosition;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            _playerAbilities = player.GetComponent<PlayerUnlockAbilities>();
        }

        //attackColl.enabled = false;
    }

    private void Update()
    {
        if (_currentState == EnemyState.Die) return;

        _attackCooldown = Mathf.Max(0f, _attackCooldown - Time.deltaTime);

        UpdateFloating();

        switch (_currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Chase:
                Chase();
                break;
            case EnemyState.MeleeAttack:
                MeleeAttack();
                break;
            case EnemyState.Shoot:
                Shoot();
                break;
            case EnemyState.Cooldown:
                Cooldown();
                break;
        }
    }

    private void UpdateFloating()
    {
        //transform.position = new Vector3(initPos.x, initPos.y + amp * Mathf.Sin(Time.time * freq), 0);
        if (visual == null)
            return;

        visual.localPosition = _visualStartPosition + Vector3.up * (amp * Mathf.Sin(Time.time * freq));

    }

    private bool DetectPlayer()
    {
        if (playerTransform == null) return false;

        return Vector2.Distance(transform.position, playerTransform.position) <= detectionDistance;
    }

    private bool CanShootFireball()
    {
        return _playerAbilities != null && _playerAbilities.HasFBSpell;
    }

    private bool IsPlayerOnSameYLevel()
    {
        if (playerTransform == null)
            return false;

        float verticalDifference = Mathf.Abs(playerTransform.position.y - _firePoint.position.y);

        return verticalDifference <= verticalAttackTolerance;
    }

    private bool CanAttack()
    {
        return _attackCooldown <= 0f;
    }

    private void Idle()
    {
        _rb.linearVelocity = Vector2.zero;

        if (DetectPlayer())
        {
            ChangeState(EnemyState.Chase);
        }
    }

    //플레이어를 봤을떄 이동하기 (너무 멀면 원거리 공격, 근거리 공격 범위에 있으면 근거리 공격)
    private void Chase()
    {
        if (playerTransform == null)
        {
            _rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
            return;
        }

        Vector2 toPlayer = (Vector2)playerTransform.position - _rb.position;
        float distance = toPlayer.magnitude;

        FacePlayer();

        // 공격 범위 내에 있으면 일반 공격
        if(IsPlayerOnSameYLevel() && distance <= attackDistance)
        {
            ChangeState(EnemyState.MeleeAttack);
            return;
        }

        // 거리 멀다 + 불 능력을 해금 + y level 같다 + cooldown 채웠으면 불공격
        if (CanShootFireball() && IsPlayerOnSameYLevel() && CanAttack())
        {
            ChangeState(EnemyState.Shoot);
            return;
        }

        // Horizontal Movement
        float horizontalDirection = Mathf.Sign(playerTransform.position.x - transform.position.x);
        // Vertical Alignment
        float verticalDifference = playerTransform.position.y - transform.position.y;

        float verticalVelocity = 0f;

        if (Mathf.Abs(verticalDifference) > verticalAlignTolerance)
        {
            verticalVelocity = Mathf.Sign(verticalDifference) * verticalAlignSpeed;
        }
        _rb.linearVelocity = new Vector2(horizontalDirection * hoverSpeed, verticalVelocity);

        //_rb.linearVelocity = toPlayer.normalized * hoverSpeed;

    }

    // 기본 공격
    private void MeleeAttack()
    {
        _rb.linearVelocity = Vector2.zero;

        _stateTimer += Time.deltaTime;

        if (_stateTimer >= attackDuration)
        {
            //if (attackColl != null)
            //    attackColl.enabled = false;

            _attackCooldown = meleeCooldown;
            _currentCooldown = meleeCooldown;

            ChangeState(EnemyState.Cooldown);
        }
    }

    private void Shoot()
    {
        _rb.linearVelocity = Vector2.zero;

        _stateTimer += Time.deltaTime;

        if(_stateTimer >= attackDuration && !_hasShot)
        {
            ShootFireball();
            _hasShot = true;

            _attackCooldown = shootCooldown;
            _currentCooldown = shootCooldown;

            ChangeState(EnemyState.Cooldown);
        }
    }

    private void ShootFireball()
    {
        if (playerTransform == null)
            return;

        bool faceRight = playerTransform.position.x > transform.position.x;

        Fireball fireball = Instantiate(_ghostFireballPrefab, _firePoint.position, Quaternion.identity);

        fireball.Initialize(faceRight, _ghostFireballTargets);
    }

    private void Cooldown()
    {
        _rb.linearVelocity = Vector2.zero;

        _stateTimer += Time.deltaTime;

        if(_stateTimer >= _currentCooldown)
        {
            ChangeState(EnemyState.Chase);
        }
    }

    private void FacePlayer()
    {
        if (playerTransform == null) return;

        float direction = playerTransform.position.x - transform.position.x > 0? 1: -1;

        transform.localScale = new Vector2(direction, 1f);
        //_sr.flipX = direction < 0 ? true : false ;
    }

    private void ChangeState(EnemyState newState)
    {
        if (_currentState == newState) return;

        _currentState = newState;
        _stateTimer = 0f;

        //if (newState != EnemyState.MeleeAttack && attackColl != null)
        //    attackColl.enabled = false;

        if(newState == EnemyState.MeleeAttack)
        {
            //if (attackColl != null)
            //    attackColl.enabled = true;
            if (_animator != null)
                _animator.SetTrigger("attackTrigg");
        }

        if(newState == EnemyState.Shoot)
        {
            _hasShot = false;

            if (_animator != null)
                _animator.SetTrigger("attackTrigg");
        }
    }

    protected override void GiveSoul()
    {
        if (_hitsRemaining <= 0)
            return;

        int soulToGive = Mathf.CeilToInt((float)_remainingSoul / _hitsRemaining);
        
        _remainingSoul -= soulToGive;
        _hitsRemaining--;

        EventBus.Publish(new SoulAddedEvent(soulToGive));
    }

    public override void TakeDamage(int amount, Vector2 sourcePosition)
    {
        if (_currentState == EnemyState.Die)
            return;

        base.TakeDamage(amount, sourcePosition);

    }


    protected override void Die()
    {
        if (_currentState == EnemyState.Die)
            return;

        ChangeState(EnemyState.Die);

        if (_rb != null)
            _rb.linearVelocity = Vector2.zero;
        //if (attackColl != null)
        //    attackColl.enabled = false;
        if (_animator != null)
            _animator.SetTrigger("deadTrigg");

        GetComponent<Collider2D>().enabled = false;

        _deathManager?.RecoverLostResources();

        Destroy(gameObject, 1f);
    }


}
