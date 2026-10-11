using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    [SerializeField] private int coin;

    public int CurrentCoins => coin;

    private void Start()
    {
        EventBus.Publish(new CoinUpdateEvent(coin));
    }
    public void AddCoin(int amount)
    {
        coin += amount;

        EventBus.Publish(new CoinUpdateEvent(coin));
    }

    public void RemoveCoin(int amount)
    {
        coin = Mathf.Max(0, coin - amount);

        EventBus.Publish(new CoinUpdateEvent(coin));
    }

    public void SetCoin(int amount)
    {
        coin = Mathf.Max(0, amount);

        EventBus.Publish(new CoinUpdateEvent(coin));
    }
}
