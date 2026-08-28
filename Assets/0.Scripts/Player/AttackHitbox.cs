using UnityEngine;
using System;

public enum AttackDirection { Side, Up, Down }

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private LayerMask _hittableLayer;
    private Collider2D _collider;

    public event Action<Collider2D> OnHit;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();

        //_collider.isTrigger = true;
        _collider.enabled = false;
    }

    public void Activate() => _collider.enabled = true;
    public void Deactivate() => _collider.enabled = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & _hittableLayer) == 0) return;

        OnHit?.Invoke(collision);

        collision.GetComponent<IDamageable>()?.TakeDamage(1, transform.position);
    }
}
