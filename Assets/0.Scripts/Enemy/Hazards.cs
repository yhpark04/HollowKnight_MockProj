using System.Collections;
using UnityEngine;

public class Hazards : MonoBehaviour
{
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float freezeDuration = 0.2f;
    [SerializeField] private float teleportDelay = 0.4f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if(collision.CompareTag("Player"))
        {
            PlayerMovement player = collision.transform.root.GetComponent<PlayerMovement>();
            if(player != null)
            {
                StartCoroutine(HazardSequence(player));
            }
        }
    }

    private IEnumerator HazardSequence(PlayerMovement player)
    {
        if(player.transform.root.TryGetComponent<IDamageable>(out var playerDamageable))
        {
            playerDamageable.TakeDamage(contactDamage, transform.position);
        }

        Time.timeScale = 0.05f;

        yield return new WaitForSecondsRealtime(freezeDuration);

        Time.timeScale = 1f;
        yield return new WaitForSeconds(teleportDelay);

        player.MoveToSafeSpot();
    }
    
}
