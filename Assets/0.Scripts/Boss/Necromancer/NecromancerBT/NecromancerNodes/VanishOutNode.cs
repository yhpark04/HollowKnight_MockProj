using UnityEngine;

public class VanishOutNode : Node
{
    private readonly NecromancerBoss boss;
    private float _timer;
    private bool _started;

    public VanishOutNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(!_started)
        {
            _started = true;
            _timer = boss.PrepareVanishDuration;
            boss.PrepareVanish();
        }

        _timer -= Time.deltaTime;
        if (_timer > 0f) return NodeState.Running;

        boss.SetVisible(false);
        _started = false;

        return NodeState.Success;
    }

    public override void Abort()
    {
        boss.SetVisible(true);
        _started = false;
    }

}
