using UnityEngine;
using System.Collections.Generic;

public class Selector : Node
{
    private readonly List<Node> children;
    private Node runningChild;
    public Selector(List<Node> children)
    {
        this.children = children;
    }

    public override NodeState Evaluate()
    {
        foreach(Node child in children)
        {
            NodeState state = child.Evaluate();

            if(state == NodeState.Running)
            {
                if(runningChild != null && runningChild != child)
                {
                    runningChild.Abort();
                }

                runningChild = child;

                return NodeState.Running;
            }

            if(state == NodeState.Success)
            {
                if (runningChild != null && runningChild != child)
                {
                    runningChild.Abort();
                }

                runningChild = child;

                return NodeState.Success;
            }
        }

        runningChild?.Abort();
        runningChild = null;

        return NodeState.Failure;
    }

    public override void Abort()
    {
        runningChild?.Abort();
        runningChild = null;
    }
}
