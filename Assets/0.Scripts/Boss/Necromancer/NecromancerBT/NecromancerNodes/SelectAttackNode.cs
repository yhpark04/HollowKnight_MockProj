using UnityEngine;

public class SelectAttackNode : Node
{
    private readonly NecromancerBoss boss;

    public SelectAttackNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        NecromancerAttackType attackType = (NecromancerAttackType)Random.Range(0, 3);

        bool startFromLeft = Random.value > 0.5f;
        bool highPositon = Random.value > 0.5f;

        boss.CurrentAttack = new NecromancerAttackSelector(attackType, startFromLeft, highPositon);
        
        return NodeState.Success;
    }
}
