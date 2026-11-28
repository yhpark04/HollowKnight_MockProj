using System;
using UnityEngine;

public class Bench : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform _respawnPoint;

    public void Interact()
    {
        CheckpointManager.Instance.SetCheckpoint(_respawnPoint, gameObject.scene.name);
        // player health is maxed in PlayerInteraction
    }
}
