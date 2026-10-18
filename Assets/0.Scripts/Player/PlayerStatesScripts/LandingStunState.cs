using UnityEngine;

public class LandingStunState : IPlayerState
{
    private float _stunTimer;
    private float _stunDuration = 0.6f;
    //private GameObject _landingParticles;
    
    public void Enter(PlayerMovement player)
    {
        _stunTimer = _stunDuration;
        player.HorizontalVelocity = 0f;

        // particle 持失
        // 朝五虞 shake
        // landing animation
    }

    public void Exit(PlayerMovement player)
    {
        
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.HorizontalVelocity = 0f;
        player.VerticalVelocity = 0f;
    }

    public void Tick(PlayerMovement player)
    {
        _stunTimer -= Time.deltaTime;

        if (_stunTimer < 0)
        {
            player.StateMachine.ChangeState(player.States.Grounded, player);
            return;
        }
    }
}
