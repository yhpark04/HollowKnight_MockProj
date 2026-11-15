using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    //private Transform _currentCheckpoint;
    public Vector3 RespawnPosition { get; private set; }
    public string RespawnScene { get; private set; }

    private bool _hasCheckpoint;
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void SetCheckpoint(Transform checkpoint, string sceneName)
    {
        //_currentCheckpoint = checkpoint;
        RespawnPosition = checkpoint.position;
        RespawnScene = sceneName;
        _hasCheckpoint = true;

        Debug.Log("Checkpoint set!");
    }

    public void SetStartingCheckpoint(Vector3 position, string sceneName)
    {
        if (_hasCheckpoint) return;

        RespawnPosition = position;
        RespawnScene = sceneName;
        _hasCheckpoint = true;
    }
}
