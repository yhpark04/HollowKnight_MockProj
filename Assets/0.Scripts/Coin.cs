using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 1;
    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        if(collision.CompareTag("Player"))
        {
            if(collision.transform.root.TryGetComponent<PlayerMoney>(out var playerMoney))
            {
                isCollected = true;

                playerMoney.AddCoin(value);

                if (TryGetComponent<Collider2D>(out var col)) col.enabled = false;
                if (TryGetComponent<SpriteRenderer>(out var ren)) ren.enabled = false;
            }

            Destroy(gameObject);
        }
    }
}
