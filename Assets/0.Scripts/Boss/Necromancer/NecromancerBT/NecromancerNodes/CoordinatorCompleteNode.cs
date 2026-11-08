
public class CoordinatorCompleteNode : Node
{
    private NecromancerBoss _boss;
    private CoordinatorNode _coordinatorNode;
    private bool _notified;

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

        if(!_notified)
        {
            _coordinator.NotifyAttackFinished(_boss);
            _notified = true;
        }

        if (!_coordinator.IsRoundComplete)
            return NodeState.Running;

        _notified = false;
        _coordinatorNode.ResetSubmission();

        return NodeState.Success;
    }

    public override void Abort()
    {
        _notified = false;
    }
}
