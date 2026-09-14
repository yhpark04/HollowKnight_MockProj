using UnityEngine;

public class IsDefeatedNode : Node
{
    private readonly NecromancerBoss boss;

    public IsDefeatedNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        return boss.IsDefeated ? NodeState.Success : NodeState.Failure;
    }

    
}
