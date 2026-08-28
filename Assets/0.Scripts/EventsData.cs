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

//public struct HitEvent
//{
//    public GameObject Target;
//    public int DamageAmount;

//    public HitEvent(GameObject target, int damageAmount)
//    {
//        Target = target;
//        DamageAmount = damageAmount;
//    }
//}

public struct SoulChangedEvent
{
    public int CurrentSoul;
    public int MaxSoul;
    public SoulChangedEvent(int currentSoul, int maxSoul)
    {
        CurrentSoul = currentSoul;
        MaxSoul = maxSoul;
    }
}