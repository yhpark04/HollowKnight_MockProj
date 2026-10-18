public class PlayerStates
{
    public GroundedState Grounded { get; } = new GroundedState();
    public JumpState Jump { get; } = new JumpState();
    public FallState Fall { get; } = new FallState();
    public DashState Dash { get; } = new DashState();
    public WallSlideState WallSlide { get; } = new WallSlideState();
    public WallJumpState WallJump { get; } = new WallJumpState();
    public AttackState Attack { get; } = new AttackState();
    public HurtState Hurt { get; } = new HurtState();
    public HealState Heal { get; } = new HealState();

    public MapState Map { get; } = new MapState();
    public LandingStunState LandingStun { get; } = new LandingStunState();
}
