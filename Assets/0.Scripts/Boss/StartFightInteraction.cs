using UnityEngine;

public class StartFightInteraction : MonoBehaviour
{
    [SerializeField] private NecromancerBossEncounter encounter;
    private bool fightStarted = false;

    private void Start()
    {
        if(encounter.IsCompleted)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (fightStarted) return;

        if(collision.CompareTag("Player"))
        {
            fightStarted = true;
            encounter.StartEncounter();
            Destroy(gameObject);
        }
    }
}
