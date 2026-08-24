using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour, IDamageable
{
    [Header("Base Settings")]
    [SerializeField] protected int maxHealth = 5;
    [SerializeField] protected int contactDamage = 1;
    [SerializeField] protected LayerMask playerLayer;

    protected int currentHealth;

    protected Rigidbody2D _rb;
    protected SpriteRenderer _sr;
    protected Animator _animator;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }
    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }
    
    public virtual void TakeDamage(int amount, Vector2 sourcePosition)
    {
        if (_animator != null && currentHealth > 1) _animator.SetTrigger("hurtTrigg");

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        if(currentHealth <= 0 ) {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
        if (_animator != null) _animator.SetTrigger("deadTrigg");
        
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 1.5f);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {

        CheckContactDamage(collision.gameObject);
    }

    protected virtual void CheckContactDamage(GameObject target)
    {
        //Debug.Log(target.transform.root);

        if(((1<<target.layer) & playerLayer) != 0 || target.CompareTag("Player")) {
            if(target.transform.root.TryGetComponent<IDamageable>(out var playerDamageable))
            {
                playerDamageable.TakeDamage(contactDamage, transform.position);
            }
        }
    }

}
