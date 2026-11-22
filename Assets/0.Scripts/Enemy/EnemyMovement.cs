using UnityEngine;

public class EnemyMovement : MonoBehaviour, IDamageable, ISoulSource, ICoinSource
{
    [Header("Base Settings")]
    [SerializeField] protected int maxHealth = 5;
    [SerializeField] protected int contactDamage = 1;
    [SerializeField] protected LayerMask playerLayer;

    [SerializeField] protected ParticleSystem damageParticles;
    [SerializeField] protected CoinDropper coinDropper;

    protected int currentHealth;
    protected ParticleSystem damageParticlesInstance;

    protected Rigidbody2D _rb;
    protected SpriteRenderer _sr;
    protected Animator _animator;


    [SerializeField] protected int soulAmount = 11;
    [SerializeField] protected int coinAmount = 10;
    public int SoulAmount => soulAmount;

    public int CoinAmount => coinAmount;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _sr = GetComponentInChildren<SpriteRenderer>();
        _animator = GetComponentInChildren<Animator>();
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

        if(damageParticles != null)
            SpawnDamageParticles(sourcePosition);

        GiveSoul();

        if(currentHealth <= 0 ) {
            // 적 죽음 이벤트를 추가해서 적 끼리도 이벤트를 받을때 currentState를 바꾸는 형식으로,
            // override 에서 매번 바꿀 필요 없어짐 (TODO)
            Die();
        }
    }

    protected virtual void Die()
    {
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
        if (_animator != null) _animator.SetTrigger("deadTrigg");

        if(coinDropper != null)
            coinDropper.DropCoins(coinAmount);

        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 1f);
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

    protected void SpawnDamageParticles(Vector2 attackDirection)
    {
        Quaternion spawnRotation = Quaternion.FromToRotation(Vector2.right, attackDirection);
        damageParticlesInstance = Instantiate(damageParticles, transform.position, spawnRotation);
    }

    //public void SetRewards(int coins, int totalSoul, int health)
    //{
    //    coinAmount = coins;
    //    maxHealth = health;
    //    currentHealth = maxHealth;

    //    soulAmount = Mathf.CeilToInt((float)totalSoul / maxHealth);
    //}
    protected virtual void GiveSoul()
    {
        EventBus.Publish(new SoulAddedEvent(soulAmount));
    }
}
