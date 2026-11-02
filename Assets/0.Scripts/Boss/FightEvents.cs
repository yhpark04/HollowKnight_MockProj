using System;

public static class FightEvents
{
    public static event Action OnFightStarted;
    public static event Action<NecromancerPhase> OnPhaseChanged;
    public static event Action<NecromancerBoss> OnBossDefeated;
    public static event Action OnFightEnded;

    public static void RaiseFightStarted() => OnFightStarted?.Invoke();
    public static void RaisePhaseChanged(NecromancerPhase phase) => OnPhaseChanged?.Invoke(phase);
    public static void RaiseBossDefeated(NecromancerBoss boss) => OnBossDefeated?.Invoke(boss);
    public static void RaiseFightEnded() => OnFightEnded?.Invoke();
}
