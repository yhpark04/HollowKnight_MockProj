using UnityEngine;

public class HedgeHogAI : EnemyMovement, ISoulSource
{
    [SerializeField ] private float moveSpeed;
    public GameObject[] wayPoints;

    int nextWaypoint = 1;
    float distToPoint;

    [SerializeField] private int soulAmount = 6;
    public int SoulAmount => soulAmount;

    void Update()
    {
        if (currentHealth <= 0 || wayPoints.Length == 0) return;
        Move();
    }

    void Move()
    {
        distToPoint = Vector2.Distance(transform.position, wayPoints[nextWaypoint].transform.position);

        transform.position = Vector2.MoveTowards(transform.position, wayPoints[nextWaypoint].transform.position, moveSpeed * Time.deltaTime);

        if (distToPoint < 0.2f)
        {
            TakeTurn();
        }
    }

    void TakeTurn()
    {
        Vector3 currRot = transform.eulerAngles;
        currRot.z += wayPoints[nextWaypoint].transform.eulerAngles.z;
        transform.eulerAngles = currRot;

        ChooseNextWaypoint();
    }

    void ChooseNextWaypoint()
    {
        nextWaypoint++;

        if(nextWaypoint == wayPoints.Length)
        {
            nextWaypoint = 0;
        }
    }

}
