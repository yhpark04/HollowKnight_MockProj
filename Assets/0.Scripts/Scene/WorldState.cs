using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WorldState", menuName = "Game/World State")]
public class WorldState : ScriptableObject
{
    private HashSet<string> completedObjects = new();

    public bool IsCompleted(string id)
    {
        return completedObjects.Contains(id);
    }

    public void MarkComplete(string id)
    {
        completedObjects.Add(id);
    }

    public void ResetWorldState()
    {
        completedObjects.Clear();
    }
}
