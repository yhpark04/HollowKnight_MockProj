using UnityEngine;

public class CoordinatorCompleteNode : Node
{
    private NecromancerBoss _boss;
    private CoordinatorNode _coordinatorNode;

    public CoordinatorCompleteNode(NecromancerBoss boss, CoordinatorNode coordinatorNode)
    {
        _boss = boss;
        _coordinatorNode = coordinatorNode;
    }
    public override NodeState Evaluate()
    {
        NecromancerCoordinator _coordinator = _boss.Coordinator;
        
        if (_coordinator == null)
            return NodeState.Failure;

        _coordinator.NotifyAttackFinished(_boss);
        _coordinatorNode.ResetSubmission();

        return NodeState.Success;
    }
}
