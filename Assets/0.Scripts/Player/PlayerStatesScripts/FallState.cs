using UnityEngine;

public class FallState : IPlayerState
{
    private float _fallTimer;
    private const float MinFallDurationForStun = 0.75f;
    public void Enter(PlayerMovement player)
    {
        _fallTimer = 0f;
    }

    public void Exit(PlayerMovement player)
    {
        
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.ApplyMove(player.MoveStats.AirAcceleration, player.MoveStats.AirDeceleration, InputManager.Movement);
        player.ApplyGravity();
    }

    public void Tick(PlayerMovement player)
    {
        if(player.VerticalVelocity < 0f)
        {
            _fallTimer += Time.deltaTime;
        }

        player.Abilities.HandleCast(player, canHeal: false, canFireball: true);

        if (player.IsGrounded && player.VerticalVelocity <= 0f)
        {
            if(_fallTimer > MinFallDurationForStun)
            {
                player.StateMachine.ChangeState(player.States.LandingStun, player);
            }
            else
            {
                player.StateMachine.ChangeState(player.States.Grounded, player);
            }
            return;
        }
        if(InputManager.AttackWasPressed)
        {
            player.StateMachine.ChangeState(player.States.Attack, player);
            return;
        }

        if (player.JumpBufferTime > 0f && player.CoyoteTimer > 0f)
        {
            player.StateMachine.ChangeState(player.States.Jump, player);
            return;
        }
        if(InputManager.DashWasPressed && player.Abilities.HasDash && player.CanDash)
        {
            player.StateMachine.ChangeState(player.States.Dash, player);
            return;
        }
        if(player.CanWallSlide())
        {
            player.StateMachine.ChangeState(player.States.WallSlide, player);
        }
    }

}
