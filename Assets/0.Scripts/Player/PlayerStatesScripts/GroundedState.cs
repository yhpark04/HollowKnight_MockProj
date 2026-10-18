using UnityEngine;

public class GroundedState : IPlayerState
{
    public void Enter(PlayerMovement player)
    {

    }

    public void Exit(PlayerMovement player)
    {
        
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.ApplyMove(player.MoveStats.GroundAcceleration, player.MoveStats.GroundDeceleration, InputManager.Movement);
        player.VerticalVelocity = Physics2D.gravity.y * Time.fixedDeltaTime;
    }

    public void Tick(PlayerMovement player)
    {
        player.Abilities.HandleCast(player, canHeal: true, canFireball: true);

        if(InputManager.AttackWasPressed)
        {
            player.StateMachine.ChangeState(player.States.Attack, player);
            return;
        }
        if (InputManager.DashWasPressed && player.Abilities.HasDash && player.CanDash)
        {
            player.StateMachine.ChangeState(player.States.Dash, player);
            return;
        }
        

        if(player.JumpBufferTime>0f)
        {
            player.StateMachine.ChangeState(player.States.Jump, player);
            return;
        }
        if(!player.IsGrounded)
        {
            player.StateMachine.ChangeState(player.States.Fall, player);
            return;
        }

        if(InputManager.MapWasPressed)
        {
            player.StateMachine.ChangeState(player.States.Map, player);
            return;
        }
        
    }

}
