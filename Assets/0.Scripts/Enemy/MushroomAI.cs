using UnityEngine;

public class MushroomAI : EnemyMovement, ISoulSource
{
    enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Attack,
        Die,
    };

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 5f;
    [SerializeField] private float chaseSpeed = 7f;
    [SerializeField] private int startDirection = -1;

    [Header("Timers")]
    [SerializeField] private float idleTime = 2f;
    [SerializeField] private float patrolTime = 4f;
    [SerializeField] private float attackTime = 2f;

    [Header("Player Detection")]
    [SerializeField] private float detectionDistance = 6f;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float attackDistance = 2f;

    [Header("Ground/Wall Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float wallCheckDistance = 0.2f;
    [SerializeField] private float ledgeCheckDistance = 0.2f;

    private Collider2D _col;

    private EnemyState _currentState = EnemyState.Idle;
    private int _currentDirection;
    private float _halfWidth;
    
    private float _stateTimer;

    [SerializeField] private int soulAmount = 10;
    public int SoulAmount => soulAmount;

    protected override void Start()
    {
        base.Start();

        if(_sr != null) _halfWidth = _sr.bounds.extents.x;
        _currentDirection = startDirection;

        _col = GetComponent<Collider2D>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            playerTransform = player.transform;
        }

        UpdateSpriteDirection();

    }

    private void Update()
    {
        if (_currentState == EnemyState.Die) return;

        switch (_currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Patrol:
                Patrol();
                break;
            case EnemyState.Chase:
                Chase();
                break;
            case EnemyState.Attack:
                Attack();
                break;
        }
    }

    private bool DetectPlayer()
    {
        if (playerTransform == null) return false;

        float distance = Vector2.Distance(transform.position, playerTransform.position);
        

        if(distance <= detectionDistance)
        {
            // check line of sight
            Vector2 dirToPlayer = (playerTransform.position - transform.position).normalized;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dirToPlayer, detectionDistance, LayerMask.GetMask("Player", "Ground"));

            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                return true;
            }
        }
        return false;
    }

    public override void TakeDamage(int amount, Vector2 sourcePosition)
    {
        base.TakeDamage(amount, sourcePosition);

        if (currentHealth <= 0) _currentState = EnemyState.Die;
        
        if(_currentState != EnemyState.Die)
        {
            // add a stun delay
        }
    }

    //private void SetDirection()
    //{
    //    if (Physics2D.Raycast(transform.position, Vector2.right, _halfWidth + 0.1f, LayerMask.GetMask("Ground")) &&
    //        _rb.linearVelocity.x > 0)
    //    {
    //        _currentDirection *= -1;
    //        _sr.flipX = false;
    //    }
    //    else if (Physics2D.Raycast(transform.position, Vector2.left, _halfWidth + 0.1f, LayerMask.GetMask("Ground")) &&
    //        _rb.linearVelocity.x < 0)
    //    {
    //        _currentDirection *= -1;
    //        _sr.flipX = true;
    //    }

    //}

    private void Idle()
    {
        if (_animator != null) _animator.SetBool("isRunning", false);
        _rb.linearVelocity = new Vector2(0, _rb.linearVelocity.y);

        if(DetectPlayer())
        {
            float distance = Vector2.Distance(transform.position, playerTransform.position);
            if(distance <= attackDistance)
            {
                ChangeState(EnemyState.Attack);
            }
            else
            {
                ChangeState(EnemyState.Chase);
            }
            return;
        }

        _stateTimer += Time.deltaTime;
        
        if (_stateTimer >= idleTime)
        {
            ChangeState(EnemyState.Patrol);
        }

    }

    private void Patrol()
    {
        _animator.SetBool("isRunning", true);
        
        if(DetectPlayer())
        {
            float distance = Vector2.Distance(transform.position, playerTransform.position);
            if(distance <= attackDistance)
            {
                ChangeState(EnemyState.Attack);
            }
            else
            {
                ChangeState(EnemyState.Chase);
            }
            return;
        }

        if(IsHittingWall() || IsLedgeAhead())
        {
            _currentDirection *= -1;
            UpdateSpriteDirection();
        }
        
        _rb.linearVelocity = new Vector2(patrolSpeed * _currentDirection, _rb.linearVelocity.y);

        _stateTimer += Time.deltaTime;
        if (_stateTimer >= patrolTime)
        {
            ChangeState(EnemyState.Idle);
        }
    }

    private void Chase()
    {
        if(playerTransform == null)
        {
            _currentState = EnemyState.Idle;
            return;
        }

        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if (distance <= attackDistance)
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        if(distance > detectionDistance * 1.5f) {
            ChangeState(EnemyState.Idle);
            return;
        }

        if (_animator != null)
            _animator.SetBool("isRunning", true);

        float directionToPlayer = playerTransform.position.x - transform.position.x;
        _currentDirection = directionToPlayer > 0 ? 1 : -1;
        UpdateSpriteDirection();

        _rb.linearVelocity = new Vector2(chaseSpeed * _currentDirection, _rb.linearVelocity.y);

       
    }

    private void Attack() {
        _rb.linearVelocity = new Vector2(0, _rb.linearVelocity.y);
        _stateTimer += Time.deltaTime;
        if (_stateTimer >= attackTime)
        {
            _stateTimer = 0;
            float distance = Vector2.Distance(transform.position, playerTransform.position);
            
            float directionToPlayer = playerTransform.position.x - transform.position.x;
            _currentDirection = directionToPlayer > 0 ? 1 : -1;
            UpdateSpriteDirection();

            if (distance <= attackDistance)
            {
                //아직도 공격범위에 있을때 공격할려면 공격 쿨다운 넣기 (TODO)
                _currentState = EnemyState.Idle;
            }
            else
            {
                _currentState = EnemyState.Chase;
            }

        }
        
    }
    private void ChangeState(EnemyState newState)
    {
        if (_currentState == newState) return;

        _currentState = newState;
        _stateTimer = 0f;

        switch(newState)
        {
            case EnemyState.Attack:
                _animator.SetBool("isRunning", false);
                _animator.SetTrigger("attackTrigg");
                break;
        }
    }

    private bool IsHittingWall()
    {
        Vector2 checkDir = _currentDirection == 1 ? Vector2.right : Vector2.left;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, checkDir, _halfWidth + wallCheckDistance, groundLayer);

        return hit.collider != null;
    }

    private bool IsLedgeAhead()
    {
        float xOrigin = _col.bounds.center.x + (_currentDirection * (_col.bounds.extents.x + 0.05f));
        float yOrigin = _col.bounds.min.y + 0.1f;
        
        Vector2 rayOrigin = new Vector2(xOrigin, yOrigin);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, ledgeCheckDistance, groundLayer);

        return hit.collider == null;
    }
    private void UpdateSpriteDirection()
    {
        if(_sr != null)
        {
            _sr.flipX = _currentDirection == 1 ? true : false;
        }
    }

    private void OnDrawGizmos()
    {
        // detection range gizmos
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionDistance);

        // ledge gizmos
        Gizmos.color = Color.yellow;
        Vector2 rayOrigin = (Vector2)transform.position + new Vector2(_currentDirection * (_halfWidth + 0.1f), -0.1f);
        Gizmos.DrawRay(rayOrigin, Vector2.down * ledgeCheckDistance);
    }
}
