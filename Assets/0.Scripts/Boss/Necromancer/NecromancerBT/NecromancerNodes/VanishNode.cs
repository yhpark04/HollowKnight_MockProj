using UnityEngine;

public class VanishNode : Node
{
    private readonly NecromancerBoss boss;

    private enum VanishPhase
    {
        Vanish,
        Appear,
    }
    private VanishPhase phase;

    private float _timer;
    private bool _started;

    public VanishNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }

    public override NodeState Evaluate()
    {
        if(!_started)
        {
            _started = true;

            phase = VanishPhase.Vanish;
            _timer = boss.PrepareVanishDuration;

            boss.PrepareVanish();
            
        }

        switch (phase)
        {
            case VanishPhase.Vanish:
                return UpdateVanish();
            case VanishPhase.Appear:
                return UpdateAppear();
        }

        return NodeState.Failure;

        
    }

    private NodeState UpdateVanish()
    {
        _timer -= Time.deltaTime;

        if(_timer > 0f)
        {
            return NodeState.Running;
        }
        boss.SetVisible(false);
        boss.PrepareAttackPosition();
        _timer = boss.VanishDuration;

        phase = VanishPhase.Appear;

        return NodeState.Running;
    }

    private NodeState UpdateAppear()
    {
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
