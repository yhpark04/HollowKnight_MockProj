using UnityEngine;

public class DashNode : Node
{
    private readonly NecromancerBoss boss;

    private bool _started;

    public DashNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(!_started)
        {
            _started = true;

            boss.StartDash();
        }

        if (!boss.HasReachedDashTarget())
            return NodeState.Running;

        boss.FinishDash();

        _started = false;

        return NodeState.Success;
    }
    public override void Abort()
    {
        boss.StopMovement();
        _started = false;
    }

    
}
