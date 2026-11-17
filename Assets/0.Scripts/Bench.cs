using UnityEngine;

public class Bench : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform _respawnPoint;

    //public Transform RespawnPoint => _respawnPoint;

    public void Interact()
    {
        CheckpointManager.Instance.SetCheckpoint(_respawnPoint, gameObject.scene.name);
    }
}
