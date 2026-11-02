using UnityEngine;

public class IsPhase2Node : Node
{
    private NecromancerBoss _boss;

    public IsPhase2Node(NecromancerBoss boss)
    {
        _boss = boss;
    }
    public override NodeState Evaluate()
    {
        return _boss.CurrentPhase == NecromancerPhase.PhaseTwo ? NodeState.Success : NodeState.Failure;
    }
}
