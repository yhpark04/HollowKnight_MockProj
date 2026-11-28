
public class CoordinatorNode : Node
{
    private NecromancerBoss _boss;
    private bool _submitted;
    private int _myRound = -1;

    public CoordinatorNode(NecromancerBoss boss)
    {
        _boss = boss;
    }

    public override NodeState Evaluate()
    {
        var _coordinator = _boss.Coordinator;

        if (_coordinator == null || _boss.CurrentAttack == null)
            return NodeState.Failure;

        if (_myRound < 0) 
            _myRound = _coordinator.RoundId;

        if(_coordinator.RoundId != _myRound)
        {
            Reset();
            return NodeState.Failure;
        }

        if(!_submitted)
        {
            _coordinator.SubmitSelection(_boss, _boss.CurrentAttack);

            _submitted = true;
        }

        if (_coordinator.CanExecute(_boss))
        {
            Reset();
            return NodeState.Success;
        }

        return NodeState.Running;
    }

    public void Reset()
    {
        _myRound = -1;
        _submitted = false;
    }

    public void ResetSubmission()
    {
        _submitted = false;
    }
    public override void Abort()
    {
        Reset();
    }
}
