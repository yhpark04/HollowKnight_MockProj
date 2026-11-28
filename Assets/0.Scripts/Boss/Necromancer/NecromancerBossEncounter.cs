using UnityEngine;

public class NecromancerBossEncounter : MonoBehaviour
{
    [SerializeField] private NecromancerCoordinator _coordinator;

    [Header("Bosses")]
    [SerializeField] private NecromancerBoss BossA;
    [SerializeField] private NecromancerBoss BossB;

    [Header("Arena")]
    [SerializeField] private ArenaController arena;
    [SerializeField] private StartFightInteraction _startInteraction;
    [SerializeField] private WorldState _worldState;
    [SerializeField] private string _encounterID = "Cave_Necromancer";
    public bool IsCompleted => _worldState.IsCompleted(_encounterID);

    private NecromancerPhase _phase;

    private void OnEnable()
    {
        FightEvents.OnBossDefeated += HandleBossDefeated;
    }
    private void OnDisable()
    {
        FightEvents.OnBossDefeated -= HandleBossDefeated;
    }

    private void Start()
    {
        if(IsCompleted)
        {
            BossA.gameObject.SetActive(false);
            BossB.gameObject.SetActive(false);
        }
        else
        {
            BossA.gameObject.SetActive(true);
            BossB.gameObject.SetActive(true);
        }
    }

    public void StartEncounter()
    {
        _phase = NecromancerPhase.PhaseOne;

        FightEvents.RaiseFightStarted();
        FightEvents.RaisePhaseChanged(_phase);

        BossA.Activate();
        BossB.gameObject.SetActive(false);
    }

    private void HandleBossDefeated(NecromancerBoss boss)
    {
        if(_phase == NecromancerPhase.PhaseOne)
        {
            StartPhaseTwo();
        }
        else if(_phase == NecromancerPhase.PhaseTwo)
        {
            CheckPhaseTwoCompletion();
        }
    }

    public void StartPhaseTwo()
    {
        _phase = NecromancerPhase.PhaseTwo;

        BossA.gameObject.SetActive(true);
        BossB.gameObject.SetActive(true);

        BossA.EnterPhase2();
        BossB.EnterPhase2();

        _coordinator.ResetCoordinator();

        FightEvents.RaisePhaseChanged(_phase);

        BossA.ResetState();
        BossB.ResetState();
    }

    private void CheckPhaseTwoCompletion()
    {
        if(BossA.IsDefeated && BossB.IsDefeated)
        {
            EndEncounter();
        }
    }

    //private void ResetEncounter()
    //{
    //    if (IsCompleted) return;
    //    _phase = NecromancerPhase.PhaseOne;
    //    _coordinator.ResetCoordinator();
    //    BossA.gameObject.SetActive(true);
    //    BossB.gameObject.SetActive(true);

    //    BossA.ResetForEncounter();
    //    BossB.ResetForEnctoun
    //}
    private void EndEncounter()
    {
        _phase = NecromancerPhase.Defeated;

        _worldState.MarkComplete(_encounterID);

        FightEvents.RaisePhaseChanged(_phase);
        FightEvents.RaiseFightEnded();

    }


}
