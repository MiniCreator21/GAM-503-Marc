using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    enum EnemyState : byte { Idle, Patrolling, Following, Attacking }
    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    [SerializeField] private float eyeHeight = 0.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float detectionAngleHorizontal = 45f;
    [SerializeField] private float detectionAngleVertical = 30f;
    [SerializeField] private int raysHorizontal = 16;
    [SerializeField] private int raysVertical = 16;
    [SerializeField] private float detectionDownwardAngle = 18f;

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
        Ray[] rays = RayCone();
        for (int i = 0; i < rays.Length; i++)
        {
            Debug.DrawRay(rays[i].origin, rays[i].direction * detectionRange, Color.red);
        }
        List<Vector3> trailPointsDetected = new();
        trailDetected = false;
        for (int i = 0; i < rays.Length; i++)
        {
            Vector3 trailPointDetected = CheckRayForTrail(rays[i]);
            if (trailPointDetected != new Vector3(999999f, 999999f, 999999f))
            {
                Debug.Log("Trail detected at: " + trailPointDetected);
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
    }
    private Ray[] RayCone()
    {
        Ray[] rays = new Ray[(int)(raysVertical * raysHorizontal)];

        Quaternion tilt = Quaternion.AngleAxis(detectionDownwardAngle, transform.right);
        Quaternion coneRotation = tilt * transform.rotation;

        int z = 0;
        for (int i = 0; i < raysVertical; i++)
        {
            float vt = raysVertical > 1 ? i / (float)(raysVertical - 1) : 0.5f;
            float pitch = Mathf.Lerp(-detectionAngleVertical / 2f, detectionAngleVertical / 2f, vt);

            for (int j = 0; j < raysHorizontal; j++)
            {
                float ht = raysHorizontal > 1 ? j / (float)(raysHorizontal - 1) : 0.5f;
                float yaw = Mathf.Lerp(-detectionAngleHorizontal / 2f, detectionAngleHorizontal / 2f, ht);

                Vector3 direction = coneRotation * Quaternion.Euler(pitch, yaw, 0) * Vector3.forward;
                
                rays[z] = new Ray(transform.position + Vector3.up * eyeHeight, direction);
                z += 1;
            }
        }
        return rays;
    }
    private Vector3 CheckRayForTrail(Ray ray)
    {
        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange))
        {
            if (hit.collider.CompareTag("PlayerTrail"))
            {
                //Debug.Log("Found PlayerTrail tag at: " + hit.point);
                return hit.point;
            }
        }
        return new(999999f, 999999f, 999999f);
    }
    private void StartTrailFollow(Vector3 pointOnTrail)
    {
        GetNextTrailPoint(pointOnTrail);
        currentState = EnemyState.Following;
    }
    private void GetNextTrailPoint(Vector3 trailPoint)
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
            if (angleToPlayer <= detectionAngleHorizontal / 2f)
            {
                playerDetected = true;
                //Debug.Log("I SEE THE PLAYER!");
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
            Vector3 targetTrailPoint = trailManager.GetPlayerTrailList()[nextTrailPoint];
            Vector3 directionToTarget = targetTrailPoint - transform.position;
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
