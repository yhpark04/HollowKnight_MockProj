
using UnityEngine;

public class HealState : IPlayerState
{
    private float _timer;

    public void Enter(PlayerMovement player)
    {
        _timer = 0f;

        // start heal animation
    }

    public void Exit(PlayerMovement player)
    {
        // stop heal animation
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.HorizontalVelocity = 0f;
        player.ApplyGravity();
    }

    public void Tick(PlayerMovement player)
    {
        if (!InputManager.CastIsHeld)
        {
            player.StateMachine.ChangeState(player.States.Grounded, player);
        }

        _timer += Time.deltaTime;

        if(_timer >= player.Abilities.Heal.HealTime)
        {
            _timer = 0f;
            
            if(!player.Abilities.Heal.TryHeal())
            {
                player.StateMachine.ChangeState(player.States.Grounded, player);
            }

        }
    }
}
