using System;
using UnityEngine;

public class Repeater : Node
{
    private readonly Node child;
    private readonly Func<bool> shouldRepeat;
    public Repeater(Node child, Func<bool> shouldRepeat)
    {
        this.child = child;
        this.shouldRepeat = shouldRepeat;
    }

    public override NodeState Evaluate()
    {
        if(!shouldRepeat())
        {
            Debug.Log("[Repeater] Phase Changed. Aborting Child");
            child.Abort();
            return NodeState.Failure;
        }

        NodeState state = child.Evaluate();

        if(state == NodeState.Running)
        {
            return NodeState.Running;
        }

        // child finished -> next frame, child starts again
        return NodeState.Running;
    }

    public override void Abort()
    {
        child.Abort();
    }
}
