using UnityEngine;

public class ExecuteAttackNode : Node
{
    private readonly NecromancerBoss boss;

    private Node currentAttack;

    public ExecuteAttackNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(currentAttack == null)
        {
            currentAttack = CreateAttack(boss.CurrentAttack.AttackType);
        }

        NodeState state = currentAttack.Evaluate();

        if (state == NodeState.Running)
            return NodeState.Running;

        currentAttack = null;
        return state;
    }

    private Node CreateAttack(NecromancerAttackType attack)
    {
        return attack switch
        {
            NecromancerAttackType.Dash => new DashNode(boss),
            NecromancerAttackType.Drop => new DropNode(boss),
            NecromancerAttackType.Boomerang => new BoomerangNode(boss),
            
            _ => null
        };
    }

    public override void Abort()
    {
        currentAttack?.Abort();
        currentAttack = null;
    }
}
