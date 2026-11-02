using UnityEngine;

public class CoordinatorNode : Node
{
    private NecromancerBoss _boss;
    private bool _submitted;

    public CoordinatorNode(NecromancerBoss boss)
    {
        _boss = boss;
    }

    public override NodeState Evaluate()
    {
        NecromancerCoordinator _coordinator = _boss.Coordinator;

        if (_coordinator == null || _boss.CurrentAttack == null)
            return NodeState.Failure;

        if(!_submitted)
        {
            _coordinator.SubmitSelection(_boss, _boss.CurrentAttack);

            _submitted = true;
        }

        if (_coordinator.CanExecute(_boss))
            return NodeState.Success;

        return NodeState.Running;
    }

    public void ResetSubmission()
    {
        _submitted = false;
    }
}
