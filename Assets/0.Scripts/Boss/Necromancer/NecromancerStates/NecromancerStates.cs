using UnityEngine;

public class NecromancerStates
{
    public NecromancerIdleState Idle { get; } = new NecromancerIdleState();
    public NecromancerDashState Dash { get; } = new NecromancerDashState();
    public NecromancerDropState Drop { get; } = new NecromancerDropState();
    public NecromancerBoomerangState Boomerang { get; } = new NecromancerBoomerangState();
    public NecromancerVanishState Vanish { get; } = new NecromancerVanishState();
    //public NecromancerHurtState Hurt { get; } = new NecromancerHurtState();
    //public NecromancerDefeatState Defeat { get; } = new NecromancerDefeatState();
}
