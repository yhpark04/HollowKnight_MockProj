using UnityEngine;

public class BeeAI : EnemyMovement
{
    enum EnemyState
    {
        Idle,
        Chase,
        Hover,
        Charge,
        Attack,
        Return,
        Die,
    };


    [Header("Player Detection")]
    [SerializeField] private float detectionDistance = 8f;
    private Transform playerTransform;

    [Header("Movement")]
    [SerializeField] private float hoverDistance = 4f;
    [SerializeField] private float hoverSpeed = 4f;

    [Header("Attack Movement")]
    [SerializeField] private float chargeTime = 0.5f;
    [SerializeField] private float attackSpeed = 15f;
    [SerializeField] private float attackDuration = 0.4f;
    [SerializeField] private float attackCooldown = 1.5f;

    [SerializeField] private Collider2D attackColl;

    private EnemyState _currentState = EnemyState.Idle;
    private float _stateTimer;
    private Vector2 _attackDirection;

    protected override void Start()
    {
        base.Start();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            playerTransform = player.transform;
        }

        attackColl.enabled = false;
    }
    private void Update()
    {
        if (_currentState == EnemyState.Die) return;

        switch(_currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Chase:
                Chase();
                break;
            case EnemyState.Hover:
                Hover();
                break;
            case EnemyState.Charge:
                Charge();
                break;
            case EnemyState.Attack:
                Attack();
                break;
            case EnemyState.Return:
                Return();
                break;
        }
    }

    private bool DetectPlayer()
    {
        if (playerTransform == null) return false;

        return Vector2.Distance(transform.position, playerTransform.position) <= detectionDistance;
    }

    private void Idle()
    {
        if (_animator != null) _animator.SetBool("isFlying", false);
        _rb.linearVelocity = Vector2.zero;

        if(DetectPlayer())
        {
            ChangeState(EnemyState.Chase);
        }
    }
    
    private void Chase()
    {
        if(playerTransform == null)
        {
            _currentState = EnemyState.Idle;
            return;
        }
        
        Vector2 toPlayer = (Vector2)playerTransform.position - _rb.position;
        float distance = toPlayer.magnitude;

        if(distance <= hoverDistance)
        {
            ChangeState(EnemyState.Hover);
            return;
        }

        Vector2 direction = toPlayer.normalized;
        _rb.linearVelocity = direction * hoverSpeed;

        FacePlayer();
    }

    private void Hover()
    {
        if (playerTransform == null)
        {
            _currentState = EnemyState.Idle;
            return;
        }

        Vector2 playerPosition = playerTransform.position;
        Vector2 offset = ((Vector2)transform.position - playerPosition).normalized;
        Vector2 targetPosition = playerPosition + offset * hoverDistance;

        float hoverOffset = Mathf.Sin(Time.time * 3f) * 0.5f;
        targetPosition.y += hoverOffset;

        Vector2 direction = targetPosition - (Vector2)transform.position;

        _rb.linearVelocity = direction * hoverSpeed;

        FacePlayer();

        _stateTimer += Time.deltaTime;
        if(_stateTimer >= attackCooldown)
        {
            _stateTimer = 0f;
            
            ChangeState(EnemyState.Charge);
        }
    }

    private void Charge()
    {
        if(playerTransform == null)
        {
            _currentState = EnemyState.Idle;
            return;
        }

        Vector2 direction = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;

        FacePlayer();

        _stateTimer += Time.deltaTime;

        if(_stateTimer >= chargeTime)
        {
            _stateTimer = 0f;

            _attackDirection = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            ChangeState(EnemyState.Attack);
        }
    }
    private void Attack()
    {
        _rb.linearVelocity = _attackDirection * attackSpeed;
        attackColl.enabled = true;

        _stateTimer += Time.deltaTime;

        if(_stateTimer >= attackDuration)
        {
            _stateTimer = 0f;

            _rb.linearVelocity = Vector2.zero;

            attackColl.enabled = false;

            ChangeState(EnemyState.Return);
        }
    }

    private void Return()
    {
        if(playerTransform == null)
        {
            _currentState = EnemyState.Idle;
            return;
        }

        Vector2 fromPlayer = ((Vector2)transform.position - (Vector2)playerTransform.position).normalized;
        Vector2 targetPosition = (Vector2)playerTransform.position + fromPlayer * hoverDistance;

        Vector2 direction = targetPosition - (Vector2)transform.position;
        _rb.linearVelocity = direction * hoverSpeed;

        if(Vector2.Distance(transform.position, targetPosition) < 0.3f)
        {
            _rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.Hover);
        }
    }

    private void FacePlayer()
    {
        if (playerTransform == null) return;

        float direction = playerTransform.position.x - transform.position.x > 0 ? 1 : -1;

        transform.localScale = new Vector2(-direction, 1f);

        //_sr.flipX = direction > 0;
    }

    private void ChangeState(EnemyState newState)
    {
        if (_currentState == newState) return;

        _currentState = newState;
        _stateTimer = 0f;

        switch(newState)
        {
            case EnemyState.Chase:
                if (_animator != null)
                    _animator.SetBool("isFlying", true);
                break;
            case EnemyState.Charge:
                if (_animator != null)
                    _animator.SetTrigger("attackTrigg");
                break;
            case EnemyState.Attack: break;
            case EnemyState.Return: break;
            case EnemyState.Hover: break;
        }
    }

    protected override void CheckContactDamage(GameObject target)
    {
        // no contact damage
    }

    public override void TakeDamage(int amount, Vector2 sourcePosition)
    {
        base.TakeDamage(amount, sourcePosition);

        if (currentHealth <= 0) _currentState = EnemyState.Die;
    }
}
