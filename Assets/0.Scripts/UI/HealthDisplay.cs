using UnityEngine;
using UnityEngine.UI;

public class HealthDisplay : MonoBehaviour
{
    public int health;
    public int maxHealth;

    public Sprite emptyHeart;
    public Sprite fullHeart;
    public Image[] hearts;

    public PlayerHealth playerHealth;

    private void Update()
    {
        health = playerHealth.CurrentHealth;
        maxHealth = playerHealth.MaxHealth;

        for(int i = 0; i < hearts.Length;i++)
        {
            if (i < health)
            {
                hearts[i].sprite = fullHeart;
            }
            else hearts[i].sprite = emptyHeart;

            if (i < maxHealth)
            {
                hearts[i].enabled = true;
            }
            else hearts[i].enabled = false;
        }
    }

}
