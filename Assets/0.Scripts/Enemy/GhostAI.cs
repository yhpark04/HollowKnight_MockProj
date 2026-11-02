using UnityEngine;

public class GhostAI : EnemyMovement
{
    enum EnemyState { 
        Idle,
        Chase,
        Attack,
        Shoot,
        Die,
    };

    [Header("Player Detection")]
    [SerializeField] private float detectionDistance = 8f;
    private Transform playerTransform;

    //[Header("Spawn Behavior")]


    [Header("Attack Movement")]
    [SerializeField] private float shootCooldown = 8f;
    [SerializeField] private float attackDuration = 0.4f;

    protected override void Start()
    {
        base.Start();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        //attackColl.enabled = false;
    }
    private void Update()
    {
        
    }
}
