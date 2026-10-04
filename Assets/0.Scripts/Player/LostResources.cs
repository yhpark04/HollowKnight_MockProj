using UnityEngine;

public class LostResources
{
    public int Coin { get; }
    public int Soul { get; }

    public Vector3 DeathPosition { get; }

    public LostResources(int coin, int soul, Vector3 deathPosition)
    {
        Coin = coin;
        Soul = soul;
        DeathPosition = deathPosition;
    }
}
