using UnityEngine;

public class LostResources
{
    public int Coin;
    public int Soul;
    public Vector3 DeathPosition;
    public string DeathScene;
    public bool HasLostResources => Coin >= 0 || Soul >= 0;
}

