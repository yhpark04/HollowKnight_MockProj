using UnityEngine;

public class JumpState : IPlayerState
{
    private float _apexPoint;
    private float _timePastApexThreshold;
    private bool _isPastApexThreshold;
    public void Enter(PlayerMovement player)
    {
        player.InitiateJump();
        _isPastApexThreshold = false;
        _timePastApexThreshold = 0f;
    }

    public void Exit(PlayerMovement player)
    {
        
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.ApplyMove(player.MoveStats.AirAcceleration, player.MoveStats.AirDeceleration, InputManager.Movement);

        _apexPoint = Mathf.InverseLerp(player.MoveStats.InitialJumpVelocity, 0f, player.VerticalVelocity);

        if(_apexPoint > player.MoveStats.ApexThreshold)
        {
            if(!_isPastApexThreshold)
            {
                _isPastApexThreshold = true;
                _timePastApexThreshold = 0f;
            }

            _timePastApexThreshold += Time.fixedDeltaTime;
            player.VerticalVelocity = _timePastApexThreshold < player.MoveStats.ApexHangTime ? 0f : -0.01f;
        }
        else
        {
            player.ApplyGravity();
        }
    }

    public void Tick(PlayerMovement player)
    {
        player.Abilities.HandleCast(player, canHeal: false, canFireball: true);

        // jump cut
        if (InputManager.JumpWasReleased && player.VerticalVelocity > 0f)
        {
            player.VerticalVelocity *= player.MoveStats.JumpCutMultiplier;
        }

        if(player.BumpedHead)
        {
            player.VerticalVelocity = 0f;
        }
        if(player.CanWallSlide())
        {
            player.StateMachine.ChangeState(player.States.WallSlide, player);
            return;
        }

        if(player.VerticalVelocity <= 0f)
        {
            player.StateMachine.ChangeState(player.States.Fall, player);
            return;
        }

        if (player.Abilities.HasDash && InputManager.DashWasPressed)
        {
            player.StateMachine.ChangeState(player.States.Dash, player);
            return;
        }

        if(InputManager.AttackWasPressed)
        {
            player.StateMachine.ChangeState(player.States.Attack, player);
            return;
        }
        
    }

}
