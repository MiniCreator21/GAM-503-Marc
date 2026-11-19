using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    enum EnemyState : byte { Idle, Patrolling, Following, Chasing }
    [SerializeField] private EnemyState currentState = EnemyState.Patrolling;

    [SerializeField] private float eyeHeight = 0.5f;
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float detectionAngleHorizontal = 45f;
    [SerializeField] private float detectionAngleVertical = 30f;
    [SerializeField] private int raysHorizontal = 16;
    [SerializeField] private int raysVertical = 16;
    [SerializeField] private float detectionDownwardAngle = 18f;
    [SerializeField] private LayerMask detectionLayerMask;
    [SerializeField] private float lineOfSightDistance = 16f;

    private NavMeshAgent agent;

    private bool trailDetected = false;
    private bool playerDetected = false;
    private bool hasReactedToPlayer = false;
    private int nextTrailPoint;

    public GameObject player;
    private TrailManager trailManager;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        trailManager = GameObject.FindGameObjectWithTag("TrailManager").GetComponent<TrailManager>();
        agent = GetComponent<NavMeshAgent>();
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
                if (CheckForPlayer()) currentState = EnemyState.Chasing;
                break;
            case EnemyState.Patrolling:
                if (CheckForPlayer()) currentState = EnemyState.Chasing;
                else CheckForPlayerTrail();
                break;
            case EnemyState.Following:
                if (CheckForPlayer()) currentState = EnemyState.Chasing;
                else if (!FollowTrail()) currentState = EnemyState.Patrolling;
                break;
            case EnemyState.Chasing:
                if (!ChasePlayer()) currentState = EnemyState.Patrolling;
                break;
        }
    }
    private bool ChasePlayer()
    {
        Ray lineOfSightToPlayer = new(transform.position + Vector3.up * eyeHeight, (player.transform.position - transform.position).normalized);
        Debug.DrawRay(transform.position + Vector3.up * eyeHeight, (player.transform.position - transform.position).normalized * lineOfSightDistance, Color.green, 0.01f);
        if (Physics.Raycast(lineOfSightToPlayer, out RaycastHit hit, lineOfSightDistance, detectionLayerMask))
        {
            if ((hit.point - transform.position).magnitude > lineOfSightDistance) return false;
            if (hit.collider.CompareTag("Player"))
            {
                agent.SetDestination(player.transform.position);
                return true;
            }
            else return false;
        }
        return false;
    }
    private bool FollowTrail()
    {
        if (nextTrailPoint < trailManager.GetPlayerTrailList().Count)
        {
            Vector3 targetTrailPoint = trailManager.GetPlayerTrailList()[nextTrailPoint];
            Vector3 vectorToTarget = targetTrailPoint - transform.position;
            float distanceToTarget = vectorToTarget.magnitude;
            if (distanceToTarget > 0.5f) {
                if(agent.destination != targetTrailPoint) 
                {
                    agent.SetDestination(targetTrailPoint); //Debug.Log("Setting destination to: " + targetTrailPoint);
                }
            }
            else
            {
                nextTrailPoint++; 
                //Debug.Log("Reached trail point, moving to next one: " + nextTrailPoint);
            }
            return true;
        }
        else return false;
    }
    private void GetNextTrailPoint(Vector3 trailPoint)
    {
        nextTrailPoint = trailManager.GetTrailPointIndex(trailPoint) + 1;
    }
    private void StartTrailFollow(Vector3 pointOnTrail)
    {
        GetNextTrailPoint(pointOnTrail);
        currentState = EnemyState.Following;
    }
    private bool CheckForPlayerTrail()
    {
        Ray[] rays = RayCone();
        List<Vector3> trailPointsDetected = new();
        trailDetected = false;
        for (int i = 0; i < rays.Length; i++)
        {
            Vector3 trailPointDetected = CheckRay(rays[i], "PlayerTrail");
            if (trailPointDetected != new Vector3(999999f, 999999f, 999999f))
            {
                //Debug.Log("Trail detected at: " + trailPointDetected);
                trailPointsDetected.Add(trailPointDetected);
                trailDetected = true;
            }
        }
        if (trailDetected)
        {
            Vector3 closestTrailPoint = new(999999f, 999999f, 999999f);
            for (int i = 0; i < trailPointsDetected.Count; i++)
            {
                if (Vector3.Distance(trailPointsDetected[i], transform.position) < Vector3.Distance(closestTrailPoint, transform.position))
                {
                    closestTrailPoint = trailPointsDetected[i];
                }
            }
            StartTrailFollow(closestTrailPoint);
        }
        return trailDetected;
    }
    private bool CheckForPlayer()
    {
        Ray[] rays = RayCone();
        playerDetected = false;
        for (int i = 0; i < rays.Length; i++)
        {
            Vector3 playerDetectedPoint = CheckRay(rays[i], "Player");
            if (playerDetectedPoint != new Vector3(999999f, 999999f, 999999f))
            {
                //Debug.Log("Player detected at: " + playerDetectedPoint);
                playerDetected = true;
                if (!hasReactedToPlayer)
                {
                    hasReactedToPlayer = true;
                    //react to player innit 
                }
            }
        }
        return playerDetected;
    }
    private Vector3 CheckRay(Ray ray, string tagToCheck)
    {
        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, detectionLayerMask))
        {
            if ((hit.point - transform.position).magnitude > lineOfSightDistance) return new(999999f, 999999f, 999999f);
            if (hit.collider.CompareTag(tagToCheck))
            {
                //Debug.Log("Found PlayerTrail tag at: " + hit.point);
                return hit.point;
            }
        }
        return new(999999f, 999999f, 999999f);
    }
    private Ray[] RayCone()
    {
        Ray[] rays = new Ray[(int)(raysVertical * raysHorizontal)];

        Quaternion tilt = Quaternion.AngleAxis(detectionDownwardAngle, transform.right);
        Quaternion coneRotation = tilt * transform.rotation;

        int z = 0;
        for (int i = 0; i < raysVertical; i++)
        {
            float vertical = raysVertical > 1 ? i / (float)(raysVertical - 1) : 0.5f;
            float pitch = Mathf.Lerp(-detectionAngleVertical / 2f, detectionAngleVertical / 2f, vertical);

            for (int j = 0; j < raysHorizontal; j++)
            {
                float horizontal = raysHorizontal > 1 ? j / (float)(raysHorizontal - 1) : 0.5f;
                float yaw = Mathf.Lerp(-detectionAngleHorizontal / 2f, detectionAngleHorizontal / 2f, horizontal);

                Vector3 direction = coneRotation * Quaternion.Euler(pitch, yaw, 0) * Vector3.forward;
                
                rays[z] = new Ray(transform.position + Vector3.up * eyeHeight, direction * detectionRange);
                z += 1;
            }
        }
        for (int i = 0; i < rays.Length; i++)
        {
            Debug.DrawRay(rays[i].origin, rays[i].direction * detectionRange, Color.red, 0.01f);
        }
        return rays;
    }
}
