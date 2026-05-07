using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mush : MonoBehaviour
{
    [Header("Patrol")]
    public Transform pointA;
    public Transform pointB;
    public float patrolSpeed = 2f;

    [Header("Player")]
    public Transform player;
    public float chaseSpeed = 4f;
    public float detectDistance = 5f;
    public float stopDistance = 1f;

    private Transform target;
    private bool isChasing;

    void Start()
    {
        target = pointB;
    }

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        isChasing = distance < detectDistance;

        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            patrolSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            target = target == pointA ? pointB : pointA;
        }
    }

    void ChasePlayer()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        // berhenti kalau sudah dekat player
        if (distance > stopDistance)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                chaseSpeed * Time.deltaTime
            );
        }
    }
}