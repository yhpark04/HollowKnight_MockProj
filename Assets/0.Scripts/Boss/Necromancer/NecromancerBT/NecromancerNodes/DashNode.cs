using UnityEngine;

public class DashNode : Node
{
    private readonly NecromancerBoss boss;

    private enum DashPhase
    {
        Charge,
        Dash,
    }

    private DashPhase phase;

    private float _timer;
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

            phase = DashPhase.Charge;
            _timer = boss.DashChargeTime;

            boss.StartChargeDash();
        }

        switch (phase) { 
            case DashPhase.Charge:
                return UpdateCharge();

            case DashPhase.Dash:
                return UpdateDash();
        }

        return NodeState.Failure;

    }

    private NodeState UpdateCharge()
    {
        _timer -= Time.deltaTime;

        if(_timer > 0f)
        {
            return NodeState.Running;
        }

        phase = DashPhase.Dash;

        boss.StartDash();
        
        return NodeState.Running;
    }

    private NodeState UpdateDash()
    {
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
