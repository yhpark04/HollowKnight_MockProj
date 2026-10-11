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


public struct SoulAddedEvent
{
    public int SoulAmount;
    public SoulAddedEvent(int amount)
    {
        SoulAmount = amount;
    }
}

public struct SoulUpdateEvent
{
    public int CurrentSoul;
    public int MaxSoul;
    public SoulUpdateEvent(int currentSoul, int maxSoul)
    {
        CurrentSoul = currentSoul;
        MaxSoul = maxSoul;
    }
}

public struct CoinUpdateEvent
{
    public int CurrentCoin;
    public CoinUpdateEvent(int currentCoin)
    {
        CurrentCoin = currentCoin;
    }
}

