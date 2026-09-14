using UnityEngine;
using System.Collections.Generic;

public class Sequence : Node
{
    private readonly List<Node> children;
    private int currentChild;

    public Sequence(List<Node> children)
    {
        this.children = children;
    }
    public override NodeState Evaluate()
    {
        while(currentChild < children.Count)
        {
            NodeState state = children[currentChild].Evaluate();

            if(state == NodeState.Running)
            {
                return NodeState.Running;
            }
            if(state == NodeState.Failure)
            {
                Reset();
                return NodeState.Failure;
            }
            currentChild++;
        }
        Reset();
        return NodeState.Success;
    }

    public override void Abort()
    {
        if (currentChild < children.Count)
        {
            children[currentChild].Abort();
        }

        Reset();
    }
    private void Reset()
    {
        currentChild = 0;
    }
}
