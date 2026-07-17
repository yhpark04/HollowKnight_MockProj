using UnityEngine;

public class WallJumpState : IPlayerState
{
    private float _controlLockTimer;
    public void Enter(PlayerMovement player)
    {
        int wallDir = player.IsTouchingWallOnRight() ? -1 : 1;
        player.HorizontalVelocity = wallDir * player.MoveStats.WallJumpHorizontalVelocity;
        player.VerticalVelocity = player.MoveStats.WallJumpVerticalVelocity;
        _controlLockTimer = player.MoveStats.WallJumpControlLockTime;
    }

    public void Exit(PlayerMovement player)
    {
        
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.ApplyGravity();
        if(_controlLockTimer <= 0f)
        {
            player.ApplyMove(player.MoveStats.AirAcceleration, player.MoveStats.AirDeceleration, InputManager.Movement);
        }
    }

    public void Tick(PlayerMovement player)
    {
        _controlLockTimer -= Time.deltaTime;
        if(player.VerticalVelocity <=0f)
        {
            player.StateMachine.ChangeState(player.States.Fall, player);
        }
    }

}
