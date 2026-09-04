using UnityEngine;

public class NecromancerDashState : IBossState
{
    private NecromancerBoss boss;
    private float _timer;
    public void Enter(NecromancerBoss boss)
    {
        this.boss = boss;
        //_timer = 
    }

    public void Exit()
    {
        throw new System.NotImplementedException();
    }

    public void Tick()
    {
        throw new System.NotImplementedException();
    }
}
