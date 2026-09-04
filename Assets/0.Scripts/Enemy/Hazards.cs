using UnityEngine;

public class Hazards : MonoBehaviour
{
    [SerializeField] private int contactDamage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if(collision.transform.root.TryGetComponent<IDamageable>(out var playerDamageable))
            {
                playerDamageable.TakeDamage(contactDamage, transform.position);
            }
        }
    }
    
}
