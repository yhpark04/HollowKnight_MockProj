using UnityEngine;
using UnityEngine.UI;

public class HealthDisplay : MonoBehaviour
{
    private int _currentHealth;
    private int _maxHealth;

    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Image[] hearts;

    //[SerializeField] private PlayerHealth playerHealth;

    private void OnEnable()
    {
        EventBus.Subscribe<HealthUpdateEvent>(OnPlayerHealthUpdate);
    }
    private void OnDisable()
    {
        EventBus.UnSubscribe<HealthUpdateEvent>(OnPlayerHealthUpdate);
    }
    private void OnPlayerHealthUpdate(HealthUpdateEvent e)
    {
        
        _currentHealth = e.CurrentHealth;
        _maxHealth = e.MaxHealth;

        for(int i = 0; i < hearts.Length;i++)
        {
            if (i < _currentHealth)
            {
                hearts[i].sprite = fullHeart;
            }
            else hearts[i].sprite = emptyHeart;

            if (i < _maxHealth)
            {
                hearts[i].enabled = true;
            }
            else hearts[i].enabled = false;
        }
    }

}
