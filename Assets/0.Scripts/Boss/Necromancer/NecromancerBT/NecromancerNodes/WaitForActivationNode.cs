using UnityEngine;

public class WaitForActivationNode : Node
{
    private readonly NecromancerBoss boss;
    private bool startedIdle;

    public WaitForActivationNode(NecromancerBoss boss)
    {
        this.boss = boss;
    }
    public override NodeState Evaluate()
    {
        if(!startedIdle)
        {
            startedIdle = true;

            boss.Animator.Play("idle");
        }

        if (!boss.IsActive)
            return NodeState.Running;

        startedIdle = false;

        return NodeState.Success;
    }
}
