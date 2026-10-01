using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    enum EnemyState : byte { Idle, Patrolling, Following, Attacking }
    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float detectionAngle = 45f;
    [SerializeField] private float detectionConeDensity = 1f;
    private bool trailDetected = false;
    private bool playerDetected = false;
    private bool hasReactedToPlayer = false;

    private List<Transform> trailPointsDetected = new();
    private int nextTrailPoint;

    public GameObject player;
    private TrailManager trailManager;
    private List<Transform> trailToFollow;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        trailManager = GameObject.FindGameObjectWithTag("TrailManager").GetComponent<TrailManager>();
    }

    void Update()
    {
        HandleEnemyState();
    }

    private void HandleEnemyState()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                CheckForPlayerTrail();
                break;
            case EnemyState.Patrolling:
                CheckForPlayerTrail();
                break;
            case EnemyState.Following:
                FollowTrail();
                break;
            case EnemyState.Attacking:
                
                break;
        }
    }

    private void CheckForPlayerTrail()
    {
        CheckForPlayer();
        Ray[] rays = new Ray[(int)(detectionAngle * detectionConeDensity)];
        for (int i = 0; i < rays.Length; i++)
        {
            float angle = -detectionAngle / 2f + (i * (detectionAngle / (rays.Length - 1)));
            Vector3 direction = Quaternion.Euler(0, angle, 0) * transform.forward;
            rays[i] = new Ray(transform.position, direction);
        }
        for (int i = 0; i < rays.Length; i++)
        {
            Debug.DrawRay(rays[i].origin, rays[i].direction * detectionRange, Color.red);
        }
        trailPointsDetected = new List<Transform>();
        for (int i = 0; i < rays.Length; i++)
        {
            Transform trailPointDetected = CheckRayForTrail(rays[i]);
            if (trailPointDetected != null)
            {
                trailPointsDetected.Add(trailPointDetected);
            }
        }
        if (trailDetected)
        {
            StartTrailFollow();
        }
    }
    private Transform CheckRayForTrail(Ray ray)
    {
        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange))
        {
            if (hit.collider.CompareTag("PlayerTrail"))
            {
                trailDetected = true;
                return hit.collider.transform;
            }
        }
        trailDetected = false;
        return null;
    }
    private void StartTrailFollow()
    {
        Transform closestTrailPoint = trailPointsDetected[0];
        for (int i = 0; i < trailPointsDetected.Count; i++)
        {
            if (Vector3.Distance(transform.position, trailPointsDetected[i].position) < Vector3.Distance(transform.position, closestTrailPoint.position))
            {
                closestTrailPoint = trailPointsDetected[i];
            }
        }
        GetNextTrailPoint(closestTrailPoint);
        currentState = EnemyState.Following;
    }
    private void GetNextTrailPoint(Transform trailPoint)
    {
        nextTrailPoint = trailManager.GetTrailPointIndex(trailPoint) + 1;
    }

    private void CheckForPlayer()
    {
        Vector3 directionToPlayer = player.transform.position - transform.position;
        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer <= detectionRange)
        {
            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);
            if (angleToPlayer <= detectionAngle / 2f)
            {
                playerDetected = true;
                Debug.Log("player detected");
                if (!hasReactedToPlayer)
                {
                    hasReactedToPlayer = true;
                    //react to player innit 
                }
            }
            else
            {
                playerDetected = false;
            }
        }
        else
        {
            playerDetected = false;
        }
    }
    
    private void FollowTrail()
    {
        if (nextTrailPoint < trailManager.GetPlayerTrailList().Count)
        {
            Transform targetTrailPoint = trailManager.GetPlayerTrailList()[nextTrailPoint];
            Vector3 directionToTarget = targetTrailPoint.position - transform.position;
            float distanceToTarget = directionToTarget.magnitude;

            if (distanceToTarget > 0.1f)
            {
                transform.position += directionToTarget.normalized * Time.deltaTime * 2f;
                transform.rotation = Quaternion.LookRotation(directionToTarget);
            }
            else
            {
                nextTrailPoint++; 
            }
        }
    }
}
