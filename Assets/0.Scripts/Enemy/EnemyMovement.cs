using UnityEngine;

public class EnemyMovement : MonoBehaviour, IDamageable
{
    [Header("References")]
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private SpriteRenderer _sr;
    [SerializeField] private Animator _animator;

    [SerializeField] private int currentHealth;
    [SerializeField] private int maxHealth = 5;

    [SerializeField] private float speed = 5f;
    [SerializeField] private int startDirection = -1;
    private int _currentDirection = 1;
    private float _halfWidth;
    private Vector2 movement;

    [SerializeField] private float idleDelayTime = 2f;
    [SerializeField] private float timeBetweenIdle = 5f;
    private float _idleTimer;
    private float _idleBetweenTimer;

    enum EnemyState
    {
        Idle,
        Move,
        Attack,
        Die,
    };

    private EnemyState _currentState = EnemyState.Idle;

    private void Start()
    {
        _halfWidth = _sr.bounds.extents.x;
        _currentDirection = startDirection;

        _sr.flipX = startDirection == 1 ? true : false;
        
        currentHealth = maxHealth;
        
    }

    private void Update()
    {
        switch(_currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Move:
                Move();
                break;
            case EnemyState.Attack:
                Attack();
                break;
            case EnemyState.Die:
                Die();
                break;
        }
    }

    private void SetDirection()
    {
        if (Physics2D.Raycast(transform.position, Vector2.right, _halfWidth + 0.1f, LayerMask.GetMask("Ground")) &&
            _rb.linearVelocity.x > 0)
        {
            _currentDirection *= -1;
            _sr.flipX = false;
        }
        else if(Physics2D.Raycast(transform.position, Vector2.left, _halfWidth + 0.1f, LayerMask.GetMask("Ground")) &&
            _rb.linearVelocity.x < 0)
        {
            _currentDirection *= -1;
            _sr.flipX = true;
        }

    }

    private void Idle()
    {
        _idleTimer += Time.deltaTime;
        _animator.SetBool("isRunning", false);
        
        if (_idleTimer > idleDelayTime)
        {
            _currentState = EnemyState.Move;
            _idleTimer = 0;
        }

        
    }
    private void Move()
    {
        _animator.SetBool("isRunning", true);
        movement.x = speed * _currentDirection;
        movement.y = _rb.linearVelocity.y;
        _rb.linearVelocity = movement;

        SetDirection();

        _idleBetweenTimer += Time.deltaTime;
        

        if(_idleBetweenTimer > timeBetweenIdle)
        {
            _currentState = EnemyState.Idle;
            _idleBetweenTimer = 0;
        }

        
    }
    private void Attack()
    {

    }
    public void TakeDamage(int amount, Vector2 sourcePosition)
    {
        currentHealth -= amount;
        Debug.Log($"Enemy Current Health is {currentHealth}");

        if (currentHealth <= 0)
        {
            _currentState = EnemyState.Die;
        }
    }
    private void Die()
    {
        _animator.SetTrigger("deadTrigg");
        Destroy(gameObject, 2f);
    }

}
