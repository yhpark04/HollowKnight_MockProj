using UnityEngine;

public class HurtState : IPlayerState
{
    private float _timer;
    public Vector2 KnockbackVelocity;
    public void Enter(PlayerMovement player)
    {
        _timer = player.MoveStats.HurtStunDuration;
        player.HorizontalVelocity = KnockbackVelocity.x;
        player.VerticalVelocity = KnockbackVelocity.y;

    }

    public void Exit(PlayerMovement player)
    {
        
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.ApplyGravity();
    }

    public void Tick(PlayerMovement player)
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0)
        {
            player.StateMachine.ChangeState(player.IsGrounded ?
                player.States.Grounded : player.States.Fall, player);
        }
    }

}
