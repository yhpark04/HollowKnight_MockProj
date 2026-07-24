using UnityEngine;

public struct HealthUpdateEvent
{
    public int CurrentHealth;
    public int MaxHealth;
    public HealthUpdateEvent(int currentHealth, int maxHealth)
    {
        CurrentHealth = currentHealth;
        MaxHealth = maxHealth;
    }
}

public struct HitEvent
{
    public GameObject Target;
    public int DamageAmount;

    public HitEvent(GameObject target, int damageAmount)
    {
        Target = target;
        DamageAmount = damageAmount;
    }
}