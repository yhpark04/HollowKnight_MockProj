using UnityEngine;

public class NecromancerBossEncounter : MonoBehaviour
{
    [SerializeField] private NecromancerBoss BossA;
    [SerializeField] private NecromancerBoss BossB;
    [SerializeField] private ArenaController arena;

    private NecromancerPhase _phase;

    public void StartEncounter()
    {
        _phase = NecromancerPhase.PhaseOne;

        FightEvents.RaiseFightStarted();

        BossA.Activate();
        BossB.gameObject.SetActive(false);
    }

    private void StartPhaseTwo()
    {
        _phase = NecromancerPhase.PhaseTwo;

        BossB.gameObject.SetActive(true);

        FightEvents.RaisePhaseChanged(_phase);

        BossA.Activate();
        BossB.Activate();
    }

    private void EndEncounter()
    {
        _phase = NecromancerPhase.Defeated;

        FightEvents.RaiseFightEnded();
    }

}
