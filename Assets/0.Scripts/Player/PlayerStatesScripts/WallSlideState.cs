using UnityEngine;

public class WallSlideState : IPlayerState
{
    public void Enter(PlayerMovement player)
    {
        player.VerticalVelocity = 0f;
    }

    public void Exit(PlayerMovement player)
    {
        
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.VerticalVelocity = Mathf.Max(player.VerticalVelocity + player.MoveStats.Gravity * Time.fixedDeltaTime,
            -player.MoveStats.WallSlideSpeed);
        player.HorizontalVelocity = 0f;
    }

    public void Tick(PlayerMovement player)
    {
        if(player.IsGrounded)
        {
            player.StateMachine.ChangeState(player.States.Grounded, player);
            return;
        }
        if(!player.IsTouchingWall())
        {
            player.StateMachine.ChangeState(player.States.Fall, player);
            return;
        }
        if(InputManager.JumpWasPressed)
        {
            player.StateMachine.ChangeState(player.States.WallJump, player);
            return;
        }
        if(player.Abilities.HasDash && InputManager.DashWasPressed)
        {
            player.StateMachine.ChangeState(player.States.Dash, player);
        }
    }

}
