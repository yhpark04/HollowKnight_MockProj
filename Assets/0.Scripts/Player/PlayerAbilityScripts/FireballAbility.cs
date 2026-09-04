using UnityEngine;

public class FireballAbility : MonoBehaviour
{
    [Header("Fireball")]
    [SerializeField] private Fireball fireballPrefab;
    [SerializeField] private Transform firepoint;

    [Header("Soul")]
    [SerializeField] private int soulCost = 33;

    private PlayerSoul _soul;
    private PlayerMovement _movement;

    private void Awake()
    {
        _soul = GetComponent<PlayerSoul>();
        _movement = GetComponent<PlayerMovement>();
    }

    public bool TryCast()
    {
        if(!_soul.TrySpendSoul(soulCost))
        {
            return false;
        }

        Fireball fireball = Instantiate(fireballPrefab, firepoint.position, firepoint.rotation);
        fireball.SetDirection(_movement.IsFacingRight);

        return true;
    }
}
