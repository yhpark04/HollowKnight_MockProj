using UnityEngine;

public class PlayerSoul : MonoBehaviour
{
    [SerializeField] private int maxSoul = 100;
    public int MaxSoul => maxSoul;


    [SerializeField] private int currentSoul = 0;
    public int CurrentSoul => currentSoul;


    private void OnEnable()
    {
        EventBus.Subscribe<SoulAddedEvent>(AddSoul);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<SoulAddedEvent>(AddSoul);
    }

    public bool CheckEnoughSoul(int amount)
    {
        return currentSoul >= amount;
    }

    public void AddSoul(SoulAddedEvent e)
    {
        currentSoul = Mathf.Clamp(currentSoul + e.SoulAmount, 0, maxSoul);

        EventBus.Publish(new SoulUpdateEvent(currentSoul, maxSoul));

    }

    public bool TrySpendSoul(int amount)
    {
        if(currentSoul < amount)
        {
            return false;
        }

        currentSoul -= amount;

        EventBus.Publish(new SoulUpdateEvent(currentSoul, maxSoul));

        return true;
    }

    public void SetSoul(int amount)
    {
        currentSoul = Mathf.Max(0, amount);
    }


    public void DebugSoulCheck()
    {
        Debug.Log($"Current Soul: {currentSoul}");
    }
}
