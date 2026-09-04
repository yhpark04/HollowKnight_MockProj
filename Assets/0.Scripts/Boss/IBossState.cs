using UnityEngine;

public interface IBossState
{
    void Enter(NecromancerBoss boss);
    void Exit();
    void Tick();
}
