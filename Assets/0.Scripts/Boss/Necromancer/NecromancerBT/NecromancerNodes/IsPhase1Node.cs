public class IsPhase1Node : Node
{
    private NecromancerBoss _boss;
    public IsPhase1Node(NecromancerBoss boss)
    {
        _boss = boss;
    }

    public override NodeState Evaluate()
    {
        return _boss.CurrentPhase == NecromancerPhase.PhaseOne? NodeState.Success:NodeState.Failure;
    }
}
