using System;
using UnityEngine;

public class HedgeHogAI : EnemyMovement
{
    // 만약에 waypoint 가 2개이면 flip 해서 이동하자

    [SerializeField] private float moveSpeed;
    [SerializeField] private int currentDirection = 1; // facing right
    public GameObject[] wayPoints;

    int nextWaypoint = 1;
    float distToPoint;


    void Update()
    {
        if (currentHealth <= 0 || wayPoints.Length == 0) return;
        if (wayPoints.Length == 2)
        {
            MoveBackandForth();
        }
        else
        {
            Move();
        }
        
    }

    void MoveBackandForth()
    {
        distToPoint = Vector2.Distance(transform.position, wayPoints[nextWaypoint].transform.position);

        transform.position = Vector2.MoveTowards(transform.position, wayPoints[nextWaypoint].transform.position, moveSpeed * Time.deltaTime);
        if (distToPoint < 0.2f)
        {
            Flip();
        }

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

    void Flip()
    {
        if(currentDirection == 1)
        {
            _sr.flipX = true;
            currentDirection = -1;
        }
        else
        {
            _sr.flipX = false;
            currentDirection = 1;
        }

        ChooseNextWaypoint();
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
