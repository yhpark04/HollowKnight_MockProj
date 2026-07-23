using UnityEngine;

public class DashState : IPlayerState
{
    private float _dashTimer;
    private Vector2 _dashDirection;
    public void Enter(PlayerMovement player)
    {
        _dashDirection = InputManager.Movement.sqrMagnitude > 0.01f ? InputManager.Movement.normalized
            : (player.IsFacingRight ? Vector2.right : Vector2.left);

        _dashTimer = player.MoveStats.DashDuration;
        player.CanDash = false;

        player.HorizontalVelocity = _dashDirection.x * player.MoveStats.DashVelocity;
        player.VerticalVelocity = _dashDirection.y * player.MoveStats.DashVelocity;

    }

    public void Exit(PlayerMovement player)
    {
        player.VerticalVelocity = 0f;
    }

    public void PhysicsTick(PlayerMovement player)
    {
        
    }

    public void Tick(PlayerMovement player)
    {
        _dashTimer -= Time.deltaTime;
        if(_dashTimer <=0f)
        {
            player.StateMachine.ChangeState(player.IsGrounded ?
                player.States.Grounded : player.States.Fall, player);
        }
    }
}
