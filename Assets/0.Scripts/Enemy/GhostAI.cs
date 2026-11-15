using UnityEngine;

public class GhostAI : EnemyMovement
{
    //enum EnemyState { 
    //    Idle,
    //    Chase,
    //    Attack,
    //    Shoot,
    //    Die,
    //};

    [SerializeField] private float amp = 0.3f;
    [SerializeField] private float freq;
    Vector2 initPos;

    private int _remainingSoul;
    private int _hitsRemaining;


    [Header("Player Detection")]
    [SerializeField] private float detectionDistance = 8f;
    private Transform playerTransform;

    //[Header("Spawn Behavior")]


    [Header("Attack Movement")]
    [SerializeField] private float shootCooldown = 8f;
    [SerializeField] private float attackDuration = 0.4f;

    public void Initialize(int coins, int soul, int health)
    {
        coinAmount = coins;
        maxHealth = health;
        currentHealth = maxHealth;

        _remainingSoul = soul;
        _hitsRemaining = health;
    }

    protected override void Start()
    {
        base.Start();

        initPos = transform.position;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        //attackColl.enabled = false;
    }
    private void Update()
    {
        transform.position = new Vector3(initPos.x, initPos.y + amp * Mathf.Sin(Time.time * freq), 0);
    }

    protected override void GiveSoul()
    {
        if(_hitsRemaining <= 0)
        {
            return;
        }

        int soulToGive = Mathf.CeilToInt((float)_remainingSoul / _hitsRemaining);
        
        _remainingSoul -= soulToGive;
        _hitsRemaining--;

        EventBus.Publish(new SoulAddedEvent(soulToGive));
    }

    //protected override void Die()
    //{
    //    if (_rb != null)
    //        _rb.linearVelocity = Vector2.zero;
    //    if (_animator != null)
    //        _animator.SetTrigger("deadTrigg");

    //    GetComponent<Collider2D>().enabled = false;
    //    DeathManager.Instance.RecoverLostResources();

    //    Destroy(gameObject, 1f);
    //}

    
}
