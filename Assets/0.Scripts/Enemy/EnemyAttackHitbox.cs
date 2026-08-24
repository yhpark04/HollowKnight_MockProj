using UnityEngine;
using UnityEngine.Rendering;

public class EnemyAttackHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if(other.transform.root.TryGetComponent<IDamageable>(out var playerDamageable))
        {
            playerDamageable.TakeDamage(damage, transform.position);
        }
    }
}
