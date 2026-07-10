using UnityEngine;
using UnityEngine.Rendering;

// code by Sasquatch B Studios :]

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public PlayerMovementStats MoveStats;
    [SerializeField] private Collider2D _feetColl;
    [SerializeField] private Collider2D _bodyColl;
    [SerializeField] private Animator _animator;

    private Rigidbody2D _rb;

    //움직임 변수
    public float HorizontalVelocity { get; set; }
    private bool _isFacingRight;

    //충돌 확인 변수
    private RaycastHit2D _groundHit;
    private RaycastHit2D _headHit;
    private bool _isGrounded;
    private bool _bumpedHead;

    // 점프 변수
    public float VerticalVelocity { get; private set; }
    private bool _isJumping;
    private bool _isFastFalling;
    private bool _isFalling;
    [SerializeField]private float _fastFallTime;
    private float _fastFallReleaseSpeed;
    //private int _numberOfJumpsUsed; //(TODO)

    // Dash 변수
    public bool canDash;

    // 최고점(apex) 도달 변수
    private float _apexPoint;
    private float _timePastApexThreshold;
    private bool _isPastApexThreshold;

    // 점프 버퍼 (jump buffer) 변수
    [SerializeField]private float _jumpBufferTime;
    private bool _jumpReleasedDuringBuffer;

    // 점프 코요테 (jump coyote) 변수
    [SerializeField]private float _coyoteTimer;


    private void Awake()
    {
        _isFacingRight = true;
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        CountTimers();
        // 입력/조건은 update에서, 실제 움직임/물리 행동은 FixedUpdate 구분
        JumpChecks();
        LandCheck();
    }

    private void FixedUpdate()
    {
        CollisionChecks();
        Jump();
        Fall();

        // 바닥, 공중에 따른 가속, 감속 적용
        if(_isGrounded)
        {
            Move(MoveStats.GroundAcceleration, MoveStats.GroundDeceleration, InputManager.Movement);
        }
        else
        {
            Move(MoveStats.AirAcceleration, MoveStats.AirDeceleration, InputManager.Movement);
        }
        ApplyVelocity();

        _animator.SetFloat("yVelocity", VerticalVelocity);
    }

    private void ApplyVelocity()
    {
        // clamp fall speed
        VerticalVelocity = Mathf.Clamp(VerticalVelocity, -MoveStats.MaxFallSpeed, 50f);

        _rb.linearVelocity = new Vector2(HorizontalVelocity, VerticalVelocity);
    }

    #region Movement

    private void Move(float acceleration, float deceleration, Vector2 moveInput)
    {
        if(Mathf.Abs(moveInput.x) >= MoveStats.MoveThreshold)
        {
            // player 방향 확인
            TurnCheck(moveInput);

            float targetVelocity = 0f;
            targetVelocity = moveInput.x * MoveStats.MaxWalkSpeed;

            // 부드러운 전환 (lerp)
            HorizontalVelocity = Mathf.Lerp(HorizontalVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
            //_rb.linearVelocity = new Vector2(_moveVelocity.x, _rb.linearVelocity.y);

            _animator.SetBool("isRunning", true);
        }
        else if (Mathf.Abs(moveInput.x) < MoveStats.MoveThreshold)
        {
            HorizontalVelocity = Mathf.Lerp(HorizontalVelocity, 0f, deceleration * Time.fixedDeltaTime);
            //_rb.linearVelocity = new Vector2(_moveVelocity.x, _rb.linearVelocity.y);

            _animator.SetBool("isRunning", false);
        }
    }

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
        if(turnRight)
        {
            _isFacingRight = true;
            transform.Rotate(0f, 180f, 0f);
        }
        else
        {
            _isFacingRight = false;
            transform.Rotate(0f, -180f, 0f);
        }
    }

    #endregion

    #region Jump

    private void JumpChecks()
    {
        // Jump button pressed
        if (InputManager.JumpWasPressed)
        {
            _jumpBufferTime = MoveStats.JumpBufferTime;
            _jumpReleasedDuringBuffer = false;
        }
        // Jump button released
        if(InputManager.JumpWasReleased)
        {
            if( _jumpBufferTime>0)
            {
                _jumpReleasedDuringBuffer = true;
            }
            
            if(_isJumping && VerticalVelocity > 0f) // (공중) 최고점 도달 확인
            {
                if(_isPastApexThreshold)
                {
                    _isPastApexThreshold = false;
                    _isFastFalling = true;
                    _fastFallTime = MoveStats.TimeForUpwardsCancel;
                    VerticalVelocity = 0f; // 바로 방향 전환 가능
                }
                else // 최고점 도달 x
                {
                    _isFastFalling = true;
                    _fastFallTime = VerticalVelocity;
                }
            }
        }
        // initiate jump (jump buffering + coyote time)
        if(_jumpBufferTime > 0f && !_isJumping && (_isGrounded || _coyoteTimer > 0f)) {
            InitiateJump();
            if(_jumpReleasedDuringBuffer) // bunny hop when jump pressed and released during buffer window
            {
                _isFastFalling = true;
                _fastFallReleaseSpeed = VerticalVelocity;
            }
        }
        // When multi jump (TODO)
        // Air jump (after coyote time) (TODO: deduct 2 jumps when double jump is possible)

    }

    private void InitiateJump()
    {
        if(!_isJumping)
        {
            _isJumping = true;
        }
        _jumpBufferTime = 0f;
        VerticalVelocity = MoveStats.InitialJumpVelocity;
    }
    private void Jump()
    {
        // gravity when jumping
        if(_isJumping)
        {
            if(_bumpedHead) // head bump (ouch)
            {
                _isFastFalling = true;
            }
            // gravity on ascending
            if (VerticalVelocity >= 0f)
            {
                // apex controls
                _apexPoint = Mathf.InverseLerp(MoveStats.InitialJumpVelocity, 0f, VerticalVelocity);

                if(_apexPoint > MoveStats.ApexThreshold)
                {
                    if(!_isPastApexThreshold)
                    {
                        _isPastApexThreshold = true;
                        _timePastApexThreshold = 0f;
                    }

                    if(_isPastApexThreshold)
                    {
                        _timePastApexThreshold += Time.fixedDeltaTime;
                        if (_timePastApexThreshold < MoveStats.ApexHangTime)
                        {
                            VerticalVelocity = 0f;
                        }
                        else { VerticalVelocity = -0.01f; }
                    }
                }
                // gravity on ascending but not past apex threshold
                else if(!_isFastFalling)
                {
                    VerticalVelocity += MoveStats.Gravity * Time.fixedDeltaTime;
                    if(_isPastApexThreshold)
                    {
                        _isPastApexThreshold = false;
                    }
                }
            }
            // gravity on descending
            else if(!_isFastFalling)
            {
                VerticalVelocity += MoveStats.Gravity * Time.fixedDeltaTime;
            }

            else if (VerticalVelocity<0f)
            {
                if(!_isFalling)
                {
                    _isFalling = true;
                }
            }
        }

        // jump cut
        if(_isFastFalling)
        {
            if(_fastFallTime >= MoveStats.TimeForUpwardsCancel)
            {
                VerticalVelocity += MoveStats.Gravity * Time.fixedDeltaTime;
            }
            else if (_fastFallTime < MoveStats.TimeForUpwardsCancel)
            {
                VerticalVelocity = Mathf.Lerp(_fastFallReleaseSpeed, 0f, (_fastFallTime / MoveStats.TimeForUpwardsCancel));
            }
            _fastFallTime += Time.fixedDeltaTime;
        }

    }

    #endregion

    #region Land/Fall

    private void LandCheck()
    {
        // Landed (reset flags)
        if ((_isJumping || _isFalling) && _isGrounded && VerticalVelocity <= 0f)
        {
            _isJumping = false;
            _isFalling = false;
            _isFastFalling = false;
            _fastFallTime = 0f;
            _isPastApexThreshold = false;

            VerticalVelocity = Physics2D.gravity.y;
        }
    }

    private void Fall()
    {
        // normal gravity (jump x)
        if (!_isGrounded && !_isJumping)
        {
            if (!_isFalling)
            {
                _isFalling = true;
            }
            VerticalVelocity += MoveStats.Gravity * Time.fixedDeltaTime;
        }
    }

    #endregion

    #region Collision checks

    private void IsGrounded()
    {
        Vector2 boxCastOrigin = new Vector2(_feetColl.bounds.center.x, _feetColl.bounds.min.y);
        Vector2 boxCastSize = new Vector2(_feetColl.bounds.size.x, MoveStats.GroundDetectionRayLength);

        _groundHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, Vector2.down, MoveStats.GroundDetectionRayLength, MoveStats.GroundLayer);
        if(_groundHit.collider != null)
        {
            _isGrounded = true;
            canDash = true;
        }
        else { _isGrounded = false; }

        _animator.SetBool("isGrounded", _isGrounded);
    }

    private void BumpedHead()
    {
        Vector2 boxCastOrigin = new Vector2(_feetColl.bounds.center.x, _bodyColl.bounds.max.y);
        Vector2 boxCastSize = new Vector2(_feetColl.bounds.size.x * MoveStats.HeadWidth, MoveStats.HeadDetectionRayLength);

        _headHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, Vector2.up, MoveStats.HeadDetectionRayLength, MoveStats.GroundLayer);
        if (_headHit.collider != null)
        {
            _bumpedHead = true;
        }
        else { _bumpedHead = false; }
    }

    private void CollisionChecks()
    {
        IsGrounded();
        BumpedHead();
    }

    #endregion

    #region Timer
    private void CountTimers()
    {
        _jumpBufferTime -= Time.deltaTime;
        
        if(!_isGrounded)
        {
            _coyoteTimer -= Time.deltaTime;
        }
        else { _coyoteTimer = MoveStats.JumpCoyoteTime; }
    }

    #endregion
}
