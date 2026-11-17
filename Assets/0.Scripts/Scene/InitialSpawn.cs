using UnityEngine;

public class InitialSpawn : MonoBehaviour
{
    [SerializeField] private Transform _respawnPoint;

    private bool _checkpointSet = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_checkpointSet) return;

        _checkpointSet = true;
        CheckpointManager.Instance.SetCheckpoint(_respawnPoint, gameObject.scene.name);
        //Debug.Log("Initial spawn point set");
    }
}
