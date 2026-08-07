using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MushroomEnemy : EnemyMovement
{
    enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Die,
    };

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 5f;
    [SerializeField] private float chaseSpeed = 7f;
    [SerializeField] private int startDirection = -1;

    [Header("Timers")]
    [SerializeField] private float idleTime = 2f;
    [SerializeField] private float patrolTime = 4f;

    [Header("Player Detection")]
    [SerializeField] private float detectionDistance = 6f;
    [SerializeField] private Transform playerTransform;

    [Header("Ground/Wall Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float wallCheckDistance = 0.2f;
    [SerializeField] private float ledgeCheckDistance = 0.2f;

    private Collider2D _col;

    private EnemyState _currentState = EnemyState.Idle;
    private int _currentDirection;
    private float _halfWidth;
    
    private float _stateTimer;

    protected override void Start()
    {
        base.Start();

        if(_sr != null) _halfWidth = _sr.bounds.extents.x;
        _currentDirection = startDirection;

        _col = GetComponent<Collider2D>();

        UpdateSpriteDirection();

    }

    private void Update()
    {
        if (_currentState == EnemyState.Die) return;

        if(DetectPlayer())
        {
            _currentState = EnemyState.Chase;
        }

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
        }
    }

    private bool DetectPlayer()
    {
        if (playerTransform == null) return false;

        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if(distance <= detectionDistance)
        {
            // line of sight
            Vector2 dirToPlayer = (playerTransform.position - transform.position).normalized;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dirToPlayer, detectionDistance, LayerMask.GetMask("Ground", "Player"));

            if(hit.collider != null && hit.collider.CompareTag("Player"))
            {
                return true;
            }
        }
        return false;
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

        _stateTimer += Time.deltaTime;
        
        if (_stateTimer >= idleTime)
        {
            _stateTimer = 0;
            _currentState = EnemyState.Patrol;
        }

    }

    private void Patrol()
    {
        _animator.SetBool("isRunning", true);
        

        if(IsHittingWall() || IsLedgeAhead())
        {
            
            _currentDirection *= -1;
            UpdateSpriteDirection();
        }
        
        _rb.linearVelocity = new Vector2(patrolSpeed * _currentDirection, _rb.linearVelocity.y);

        _stateTimer += Time.deltaTime;
        if (_stateTimer >= patrolTime)
        {
            _stateTimer = 0;
            _currentState = EnemyState.Idle;
        }


    }

    private void Chase()
    {
        if(playerTransform == null)
        {
            _currentState = EnemyState.Idle;
            return;
        }

        if (_animator != null) _animator.SetBool("isRunning", true);

        float directionToPlayer = playerTransform.position.x - transform.position.x;
        _currentDirection = directionToPlayer > 0 ? 1 : -1;
        UpdateSpriteDirection();

        _rb.linearVelocity = new Vector2(chaseSpeed * _currentDirection, _rb.linearVelocity.y);

        if (Vector2.Distance(transform.position, playerTransform.position) > detectionDistance * 1.5f)
        {
            _currentState = EnemyState.Idle;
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionDistance);

        Gizmos.color = Color.yellow;
        Vector2 rayOrigin = (Vector2)transform.position + new Vector2(_currentDirection * (_halfWidth + 0.1f), -0.1f);
        Gizmos.DrawRay(rayOrigin, Vector2.down * ledgeCheckDistance);
    }
}
