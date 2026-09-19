using UnityEngine;

public class BoomerangNode : Node
{
    public readonly NecromancerBoss boss;

    private bool _thrown;

    public BoomerangNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(!_thrown)
        {
            _thrown = true;

            boss.ThrowBoomerang();
        }

        if (boss.IsBoomerangActive)
            return NodeState.Running;

        _thrown = false;
        boss.OnBoomerangFinished();

        return NodeState.Success;
    }

    public override void Abort()
    {
        _thrown = false;
    }
}
