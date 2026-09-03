using UnityEngine;

public class HealAbility : MonoBehaviour
{
    [SerializeField] private int soulCost = 33;
    public float HealTime = 2f;
    [SerializeField] private int healAmount = 1;

    private PlayerSoul _soul;
    private PlayerHealth _health;

    private void Awake()
    {
        _soul = GetComponent<PlayerSoul>();
        _health = GetComponent<PlayerHealth>();
    }

    public void StartHealing(PlayerMovement player)
    {
        player.StateMachine.ChangeState(player.States.Heal, player);
    }

    public bool TryHeal()
    {
        if(!_soul.TrySpendSoul(soulCost))
        {
            return false;
        }

        _health.Heal(healAmount);

        return true;
    }
}
