using UnityEngine;

public class DropNode : Node
{
    private readonly NecromancerBoss boss;

    private bool _started;
    private bool _isDropping;
    private float _timer;

    public DropNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(!_started)
        {
            _started = true;
            _timer = boss.DropDelay;

            boss.StartDrop();
        }
        if(!_isDropping)
        {
            _timer -= Time.deltaTime;

            if (_timer > 0f)
                return NodeState.Running;

            _isDropping = true;
            boss.ExecuteDrop();
        }

        if (!boss.IsGrounded())
            return NodeState.Running;

        boss.FinishDrop();

        _started = false;
        _isDropping = false;

        return NodeState.Success;
    }

    public override void Abort()
    {
        boss.FinishDrop();

        _started = false;
        _isDropping = false;
    }
}
