using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 1;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            // coin pick up event
            Debug.Log("Coin picked up");

            Destroy(gameObject);
        }
    }
}
