using UnityEngine;

public class RoomChangeTrigger : MonoBehaviour
{
    [SerializeField] private string targetScene;
    [SerializeField] private string spawnID;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        RoomTransitionManager manager = collision.GetComponentInParent<RoomTransitionManager>();
        if(manager != null)
        {
            manager.EnterRoom(targetScene, spawnID);
        }
    }
}
