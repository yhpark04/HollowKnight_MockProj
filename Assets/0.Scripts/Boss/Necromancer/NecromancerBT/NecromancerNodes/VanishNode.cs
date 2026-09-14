using UnityEngine;

public class VanishNode : Node
{
    private readonly NecromancerBoss boss;

    private bool _started;
    private float _timer;
    public VanishNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(!_started)
        {
            _started = true;

            _timer = boss.VanishDuration;

            boss.SetVisible(false);

            boss.PrepareAttackPosition();
        }

        _timer -= Time.deltaTime;

        if (_timer > 0f)
            return NodeState.Running;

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
