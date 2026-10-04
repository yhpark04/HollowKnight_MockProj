using UnityEngine;

public class CoinDropper : MonoBehaviour
{
    [SerializeField] private Coin coinPrefab;

    public void DropCoins(int amount)
    {
        for(int i = 0; i< amount;i++)
        {
            Coin coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }
    }
}
