using UnityEngine;

public class PlayerSoul : MonoBehaviour
{
    [SerializeField] private int maxSoul = 100;
    public int MaxSoul => maxSoul;
    [SerializeField] private int currentSoul = 0;
    public int CurrentSoul => currentSoul;

    public bool CheckEnoughSoul(int amount)
    {
        return currentSoul >= amount;
    }

    public void AddSoul(int amount)
    {
        currentSoul = Mathf.Clamp(currentSoul + amount, 0, maxSoul);

        EventBus.Publish(new SoulChangedEvent(currentSoul, maxSoul));

    }

    public bool TrySpendSoul(int amount)
    {
        if(currentSoul < amount)
        {
            return false;
        }

        currentSoul -= amount;
        EventBus.Publish(new SoulChangedEvent(currentSoul, maxSoul));
        
        return true;
    }


    public void DebugSoulCheck()
    {
        Debug.Log($"Current Soul: {currentSoul}");
    }
}
