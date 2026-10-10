using UnityEngine;

public class CoinDropper : MonoBehaviour
{
    [SerializeField] private Coin coinPrefab1;
    [SerializeField] private Coin coinPrefab5;
    [SerializeField] private float spawnHeight = 0.5f; // 땅 위로 스폰
    [SerializeField] private float horizontalForce = 2f;
    [SerializeField] private float verticalForce = 4f;

    public void DropCoins(int amount)
    {
        Vector3 spawnPosition = transform.position + Vector3.up * spawnHeight;

        int fiveCoin = amount / 5;
        int oneCoin = amount % 5;

        SpawnCoins(coinPrefab5, fiveCoin, spawnPosition);
        SpawnCoins(coinPrefab1, oneCoin, spawnPosition);

    }

    private void SpawnCoins(Coin prefab, int amount, Vector3 spawnPosition)
    {
        for (int i = 0; i < amount; i++)
        {
            Coin coin = Instantiate(prefab, spawnPosition, Quaternion.identity);

            Rigidbody2D rb = coin.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                float horizontalDirection = Random.Range(-1f, 1f);

                Vector2 impulse = new Vector2(horizontalDirection * horizontalForce, verticalForce);

                rb.AddForce(impulse, ForceMode2D.Impulse);
            }
        }
    }
}
