using UnityEngine;

public class WallJumpState : IPlayerState
{
    private float _controlLockTimer;
    public void Enter(PlayerMovement player)
    {
        float inputX = InputManager.Movement.x;
        int awayFromWall = player.IsTouchingWallOnRight() ? -1 : 1;
        int jumpDir;

        if (Mathf.Abs(inputX) > player.MoveStats.MoveThreshold)
        {
            jumpDir = inputX > 0 ? 1 : -1;
        }
        else
        {
            jumpDir = awayFromWall;
        }
        player.HorizontalVelocity = jumpDir * player.MoveStats.WallJumpHorizontalVelocity;
        player.VerticalVelocity = player.MoveStats.WallJumpVerticalVelocity;
        _controlLockTimer = player.MoveStats.WallJumpControlLockTime;

        player.FaceDirection(jumpDir > 0);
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
