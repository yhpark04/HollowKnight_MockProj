using UnityEngine;

public class FireballAbility : MonoBehaviour
{
    [Header("Fireball")]
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private Transform firepoint;

    [Header("Soul")]
    [SerializeField] private int soulCost = 33;

    private PlayerSoul _soul;

    private void Awake()
    {
        _soul = GetComponent<PlayerSoul>();
    }

    public bool TryCast()
    {
        if(!_soul.TrySpendSoul(soulCost))
        {
            return false;
        }

        Instantiate(fireballPrefab, firepoint.position, firepoint.rotation);

        return true;
    }
}
