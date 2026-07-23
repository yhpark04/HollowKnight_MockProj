public interface IPlayerState
{
    void Enter(PlayerMovement player);
    void Tick(PlayerMovement player); // Update에서
    void PhysicsTick(PlayerMovement player); // FixedUpdate에서
    void Exit(PlayerMovement player);

}
