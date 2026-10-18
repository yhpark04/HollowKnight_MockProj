using UnityEngine;

public class MapState : IPlayerState
{
    [Range(0.1f, 1f)] public float _movementSpeedMultiplier = 0.3f;

    public void Enter(PlayerMovement player)
    {
        player.MinimapToggle?.Show();
    }
    public void Tick(PlayerMovement player)
    {
        if(!InputManager.MapIsHeld || !player.IsGrounded)
        {
            player.StateMachine.ChangeState(player.States.Grounded, player);
            return;
        }

    }
    public void PhysicsTick(PlayerMovement player)
    {
        Vector2 moveInput = InputManager.Movement;
        player.ApplyMove(player.MoveStats.GroundAcceleration, player.MoveStats.GroundDeceleration, moveInput, _movementSpeedMultiplier);

        player.VerticalVelocity = Physics2D.gravity.y * Time.fixedDeltaTime;
    }

    public void Exit(PlayerMovement player)
    {
        player.MinimapToggle?.Hide();
    }



}
