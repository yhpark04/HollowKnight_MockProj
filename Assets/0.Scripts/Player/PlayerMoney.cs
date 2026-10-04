using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    [SerializeField] private int coin;

    public int CurrentCoins => coin;

    public void AddCoin(int amount)
    {
        coin += amount;
    }

    public void RemoveCoin(int amount)
    {
        coin = Mathf.Max(0, coin - amount);
    }

    public void SetCoin(int amount)
    {
        coin = Mathf.Max(0, amount);
    }
}
