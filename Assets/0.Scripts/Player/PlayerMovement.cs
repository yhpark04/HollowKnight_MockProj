using UnityEngine;

// code by Sasquatch B Studios :] refactored for state pattern

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public PlayerMovementStats MoveStats;
    [SerializeField] private Collider2D _feetColl;
    [SerializeField] private Collider2D _bodyColl;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRend;
    [SerializeField] private MinimapToggle _minimapToggle;
    public Animator Animator => _animator;
    public MinimapToggle MinimapToggle => _minimapToggle;


    [Header("Attack Hitboxes")]
    [SerializeField] private AttackHitbox _sideHitbox;
    [SerializeField] private AttackHitbox _upHitbox;
    [SerializeField] private AttackHitbox _downHitbox;

    private Rigidbody2D _rb;

    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerStates States { get; private set; }
    public PlayerUnlockAbilities Abilities { get; private set; }

    private IInteractable _currentInteractable;

    //움직임 변수
    public float HorizontalVelocity { get; set; }
    public float VerticalVelocity { get; set; }
    public bool CanDash { get; set; } = true;
    private bool _isFacingRight;
    public bool IsFacingRight => _isFacingRight;

    private float _defaultGravityScale;
    private bool _isMovementLocked;

    //충돌 확인 변수
    private RaycastHit2D _groundHit;
    private RaycastHit2D _headHit;
    private RaycastHit2D _wallHit;
    
    public bool IsGrounded { get; private set;  }
    public bool BumpedHead { get; private set; }
    public Vector3 lastSafePosition { get; private set; }

    // 점프 변수
    private float _jumpBufferTime;
    public float JumpBufferTime => _jumpBufferTime;
    private float _coyoteTimer;
    public float CoyoteTimer => _coyoteTimer;


    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        Abilities = GetComponent<PlayerUnlockAbilities>();
        _isFacingRight = true;

        States = new PlayerStates();
        StateMachine = new PlayerStateMachine();

        CheckpointManager.Instance.SetStartingCheckpoint(transform.position, gameObject.scene.name);
        _defaultGravityScale = _rb.gravityScale;
    }
    private void Start()
    {
        StateMachine.Initialize(States.Grounded, this);
        lastSafePosition = Vector3.zero;

    }

    private void Update()
    {
        CountTimers();

        if (_isMovementLocked)
            return;

        // 입력/조건은 update에서, 실제 움직임/물리 행동은 FixedUpdate 구분
        StateMachine.Tick(this);

        if(InputManager.InteractWasPressed)
        {
            _currentInteractable?.Interact();
        }


        if (IsGrounded && Mathf.Abs(_rb.linearVelocity.y) < 0.04f && !IsOnHazard() && HasEnoughGround())
        {
            lastSafePosition = transform.position;
        }

    }

    private void FixedUpdate()
    {
        CollisionChecks();

        if (_isMovementLocked)
            return;

        StateMachine.PhysicsTick(this);
        ApplyVelocityToRigidbody();
        _animator.SetFloat("yVelocity", VerticalVelocity);
    }

    public void LockMovement()
    {
        _isMovementLocked = true;
        _rb.linearVelocity = Vector2.zero;
        _rb.gravityScale = 0f;
    }

    public void UnlockMovement()
    {
        _isMovementLocked = false;
        _rb.gravityScale = _defaultGravityScale;
    }

    private void ApplyVelocityToRigidbody()
    {
        // clamp fall speed
        VerticalVelocity = Mathf.Clamp(VerticalVelocity, -MoveStats.MaxFallSpeed, 50f);

        _rb.linearVelocity = new Vector2(HorizontalVelocity, VerticalVelocity);
    }

    public void MoveToSafeSpot()
    {
        if(_rb != null) _rb.linearVelocity = Vector2.zero;
        transform.position = lastSafePosition;
    }

    #region Interaction
    private void OnTriggerEnter2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();

        if (interactable != null)
        {
            _currentInteractable = interactable;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();

        if(interactable == _currentInteractable)
        {
            _currentInteractable = null;
        }
    }

    #endregion

    #region State Helpers

    public void ApplyMove(float acceleration, float deceleration, Vector2 moveInput, float speedMultiplier = 1f)
    {
        if (Mathf.Abs(moveInput.x) >= MoveStats.MoveThreshold)
        {
            // player 방향 확인
            TurnCheck(moveInput);

            float targetVelocity = 0f;
            targetVelocity = moveInput.x * MoveStats.MaxWalkSpeed * speedMultiplier;

            // 부드러운 전환 (lerp)
            HorizontalVelocity = Mathf.Lerp(HorizontalVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
            //_rb.linearVelocity = new Vector2(_moveVelocity.x, _rb.linearVelocity.y);

            _animator.SetBool("isRunning", true);
        }
        else
        {
            HorizontalVelocity = Mathf.Lerp(HorizontalVelocity, 0f, deceleration * Time.fixedDeltaTime);
            //_rb.linearVelocity = new Vector2(_moveVelocity.x, _rb.linearVelocity.y);

            _animator.SetBool("isRunning", false);
        }
    }

    public void ApplyGravity()
    {
        VerticalVelocity += MoveStats.Gravity * Time.fixedDeltaTime;
    }

    public void InitiateJump()
    {
        _jumpBufferTime = 0f;
        VerticalVelocity = MoveStats.InitialJumpVelocity;
    }

    #endregion

    #region Turning

    private void TurnCheck(Vector2 moveInput)
    {
        if(_isFacingRight && moveInput.x < 0)
        {
            Turn(false); // 왼쪽 보기
        }
        else if(!_isFacingRight && moveInput.x > 0)
        {
            Turn(true); // 오른쪽 보기
        }
    }

    private void Turn(bool turnRight)
    {
        _isFacingRight = turnRight;

        Vector3 scale = transform.localScale;
        scale.x = turnRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    public void FaceDirection(bool faceRight)
    {
        if(faceRight != _isFacingRight)
        {
            Turn(faceRight);
        }
    }

    #endregion

    #region Collision checks

    private void CollisionChecks()
    {
        //IsGrounded();
        Vector2 groundOrigin = new Vector2(_feetColl.bounds.center.x, _feetColl.bounds.min.y);
        Vector2 groundSize = new Vector2(_feetColl.bounds.size.x, MoveStats.GroundDetectionRayLength);

        _groundHit = Physics2D.BoxCast(groundOrigin, groundSize, 0f, Vector2.down, MoveStats.GroundDetectionRayLength, MoveStats.GroundLayer);
        IsGrounded = _groundHit.collider != null;

        if (IsGrounded)
        {
            CanDash = true;
        }
        _animator.SetBool("isGrounded", IsGrounded);

        //BumpedHead();
        Vector2 headOrigin = new Vector2(_feetColl.bounds.center.x, _bodyColl.bounds.max.y);
        Vector2 headSize = new Vector2(_feetColl.bounds.size.x * MoveStats.HeadWidth, MoveStats.HeadDetectionRayLength);

        _headHit = Physics2D.BoxCast(headOrigin, headSize, 0f, Vector2.up, MoveStats.HeadDetectionRayLength, MoveStats.GroundLayer);
        BumpedHead = _headHit.collider != null;

        if (Abilities != null && Abilities.HasWallJump)
        {
            Vector2 wallOrigin = _bodyColl.bounds.center;
            Vector2 wallDir = _isFacingRight ? Vector2.right : Vector2.left;
            _wallHit = Physics2D.BoxCast(wallOrigin, _bodyColl.bounds.size * 0.9f, 0f, wallDir, MoveStats.WallDetectionRayLength, MoveStats.GroundLayer);
        }
    }

    private bool IsOnHazard()
    {
        Vector2 groundOrigin = _feetColl.bounds.center;
        Vector2 groundSize = _feetColl.bounds.size;

        return Physics2D.OverlapBox(groundOrigin, groundSize, 0f, MoveStats.HazardLayer) != null;
    }

    private bool HasEnoughGround()
    {
        Bounds bounds = _feetColl.bounds;

        Vector2 left = new Vector2(bounds.min.x, bounds.min.y);
        Vector2 center = new Vector2(bounds.center.x, bounds.min.y);
        Vector2 right = new Vector2(bounds.max.x, bounds.min.y);

        bool leftGround = Physics2D.Raycast(left, Vector2.down, MoveStats.GroundDetectionRayLength, MoveStats.GroundLayer);
        bool centerGround = Physics2D.Raycast(center, Vector2.down, MoveStats.GroundDetectionRayLength, MoveStats.GroundLayer);
        bool rightGround = Physics2D.Raycast(right, Vector2.down, MoveStats.GroundDetectionRayLength, MoveStats.GroundLayer);
    
        return leftGround && centerGround && rightGround;
    }

    public bool IsTouchingWall() => _wallHit.collider != null;
    public bool IsTouchingWallOnRight() => _isFacingRight;

    public bool CanWallSlide() =>
        Abilities != null && Abilities.HasWallJump && !IsGrounded && IsTouchingWall() && VerticalVelocity <=0f;


    public AttackHitbox GetHitbox(AttackDirection dir)
    {
        switch (dir)
        {
            case AttackDirection.Up:
                return _upHitbox;
            case AttackDirection.Down:
                return _downHitbox;
            default:
                return _sideHitbox;
        }
    }
    #endregion

    #region Timer
    private void CountTimers()
    {
        if (InputManager.JumpWasPressed) _jumpBufferTime = MoveStats.JumpBufferTime;
        _jumpBufferTime -= Time.deltaTime;
        
        if(!IsGrounded)
        {
            _coyoteTimer -= Time.deltaTime;
        }
        else { _coyoteTimer = MoveStats.JumpCoyoteTime; }
    }

    #endregion
}
