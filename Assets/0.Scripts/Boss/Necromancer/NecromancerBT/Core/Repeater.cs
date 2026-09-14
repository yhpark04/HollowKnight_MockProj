using UnityEngine;

public class Repeater : Node
{
    private readonly Node child;
    public Repeater(Node child)
    {
        this.child = child;
    }

    public override NodeState Evaluate()
    {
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
