using UnityEngine;

public class DestroyableEnvironment : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private ParticleSystem damageParticles;
    [SerializeField] private WorldState worldState;
    [SerializeField] private bool persistWhenDestroyed;
    [SerializeField] private string objectID;

    private int currentHealth;
    private ParticleSystem damageParticleInstance;

    void Start()
    {
        currentHealth = maxHealth;

        if(persistWhenDestroyed && worldState != null && worldState.IsCompleted(objectID))
        {
            Destroy(gameObject);
        }
    }
    public void TakeDamage(int amount, Vector2 sourcePosition)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        SpawnDamageParticles();

        if(currentHealth <= 0)
        {
            Disable();
        }
    }

    private void Disable()
    {
        if(persistWhenDestroyed)
        {
            if (worldState == null || string.IsNullOrEmpty(objectID))
                return;

            worldState.MarkComplete(objectID);
        }

        if(GetComponent<Collider2D>() != null)
            GetComponent<Collider2D>().enabled = false;
        
        Destroy(gameObject);
    }

    private void SpawnDamageParticles()
    {
        damageParticleInstance = Instantiate(damageParticles, transform.position, Quaternion.identity);
    }
}
