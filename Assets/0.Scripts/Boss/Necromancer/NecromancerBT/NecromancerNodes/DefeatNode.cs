using UnityEngine;

public class DefeatNode : Node
{
    private readonly NecromancerBoss boss;
    private bool _started;
    private float _timer;
    public DefeatNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(!_started)
        {
            _started = true;
            _timer = boss.DefeatDuration;

            boss.StartDefeat();
        }

        _timer -= Time.deltaTime;

        if (_timer > 0f) // 애니메이션 이벤트로 처리 가능
            return NodeState.Running;

        boss.FinishDefeat();

        return NodeState.Success;
    }
}
