using UnityEngine;

public class StartFightInteraction : MonoBehaviour
{
    [SerializeField] private NecromancerBossEncounter encounter;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Debug.Log("player detected");
            encounter.StartEncounter();
        }
    }
}
