using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    private Transform _currentCheckpoint;
    public Vector3 RespawnPosition => _currentCheckpoint.position;

    private void Awake()
    {
        Instance = this;
    }
    public void SetCheckpoint(Transform checkpoint)
    {
        _currentCheckpoint = checkpoint;
        Debug.Log("Checkpoint set!");
    }
}
