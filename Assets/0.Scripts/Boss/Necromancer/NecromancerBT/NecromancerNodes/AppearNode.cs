using UnityEngine;

public class AppearNode : Node
{
    private readonly NecromancerBoss boss;
    private float _timer;
    private bool _started;
    
    public AppearNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(!_started)
        {
            _started = true;
            boss.SetVisible(false);
            boss.PrepareAttackPosition();
            _timer = boss.VanishDuration;
        }

        _timer -= Time.deltaTime;
        if (_timer > 0f) return NodeState.Running;

        boss.SetVisible(true);
        _started = false;

        return NodeState.Success;
    }

    public override void Abort()
    {
        boss.SetVisible(true);
        _started = false;
    }
}
