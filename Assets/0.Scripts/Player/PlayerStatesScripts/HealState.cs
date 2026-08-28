using UnityEngine;

public class HealState : IPlayerState
{
    private float _healTimer;

    public void Enter(PlayerMovement player)
    {
        
    }

    public void Exit(PlayerMovement player)
    {
        
    }

    public void PhysicsTick(PlayerMovement player)
    {
        
    }

    public void Tick(PlayerMovement player)
    {
        if (InputManager.CastIsHeld)
        {

        }
    }
}
