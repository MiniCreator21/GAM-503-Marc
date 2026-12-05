using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(MeshRenderer))]
public class Enemy : MonoBehaviour
{
    #region State Machine Variables 
    enum EnemyState : byte { Idle, Patrolling, Following, Chasing }
    [Header("State Machine")]
    [SerializeField] private EnemyState currentState = EnemyState.Idle;
    private MeshRenderer mr;
    [SerializeField] private Material enemyNormal;
    [SerializeField] private Material enemyFollow;
    [SerializeField] private Material enemyChase;
    [SerializeField] private MeshRenderer hatMeshRenderer;
    #endregion 

    #region Attack Variables 
    [Header("Attack")]
    [SerializeField] private float attackDamage = 1f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackRangeAddition = 1.5f;
    [SerializeField] private float attackTime = 0.75f;
    [SerializeField] private GameObject attackTrigger;
    private bool attacking = false;
    private bool damagePause = false;
    private bool canAttack = true;
    #endregion

    #region Movement Variables 
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float angularSpeed = 120f;
    [SerializeField] private float acceleration = 8f;
    private Vector3 lastPosition;
    private bool isStuck = false;
    private float stuckTimer;
    #endregion

    #region Sight Variables 
    [Header("Sight")]
    [SerializeField] private float eyeHeight = 0.5f;
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float detectionAngleHorizontal = 45f;
    [SerializeField] private float detectionAngleVertical = 30f;
    [SerializeField] private int raysHorizontal = 16;
    [SerializeField] private int raysVertical = 16;
    [SerializeField] private float detectionDownwardAngle = 18f;
    [SerializeField] private LayerMask detectionLayerMask;
    [SerializeField] private float lineOfSightDistance = 16f;
    private bool trailDetected = false;
    private bool playerDetected = false;
    #endregion

    #region Patrol Variables 
    [Header("Patrol")]
    [SerializeField] private Vector3 patrolPosition = Vector3.zero;
    [SerializeField] private float patrolWidth = 16f;
    [SerializeField] private float patrolHeight = 18;
    [SerializeField] private float patrolTimerMultiplier = 0.4f;
    private float patrolTimer = 0f;
    private float groundHeight;
    private bool patrolStart = false;
    #endregion

    #region Debug Bools 
    [Header("Debug")]
    [SerializeField] private bool debugSightCone;
    [SerializeField] private bool debugChaseView;
    [SerializeField] private bool debugNavMeshDestination;
    #endregion

    #region Dependencies 
    private GameObject player;
    private NavMeshAgent agent;
    private Trail currentTrail;
    private int nextTrailPoint;
    #endregion

    #region Awake
    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        agent = GetComponent<NavMeshAgent>();
        lastPosition = transform.position;
        mr = GetComponent<MeshRenderer>();
    }
    #endregion

    #region Start 
    void Start()
    {
        InitialiseNavMeshAgent();
        if (patrolPosition == Vector3.zero) SetPatrolPosition();
        groundHeight = transform.position.y;
        patrolPosition.y = groundHeight;
        InitialiseAttackTrigger();
        StartPatrol();
    }

    private void InitialiseNavMeshAgent()
    {
        agent.speed = moveSpeed;
        agent.angularSpeed = angularSpeed;
        agent.acceleration = acceleration;
    }
    private void InitialiseAttackTrigger()
    {
        attackTrigger.transform.localScale = new Vector3(attackRange * 2, attackTrigger.transform.localScale.y, attackRange * 2);
        attackTrigger.SetActive(false);
        attacking = false;
        damagePause = false;
    }
    #endregion

    #region Update 
    void Update()
    {
        HandleEnemyState();
        CheckForStuck();
        if (debugNavMeshDestination) NavMeshDestinationDebug();
    }

    private void NavMeshDestinationDebug()
    {
        Debug.DrawRay(transform.position, agent.destination - transform.position, Color.blue, 0.01f);
    }
    #endregion

    #region Stuck Checks
    private void CheckForStuck()
    {
        if (transform.position == lastPosition)
        {
            if (!isStuck)
            {
                isStuck = true;
                StuckTimer();
            }
            stuckTimer -= Time.deltaTime;
            if (stuckTimer <= 0f)
            {
                int random = Random.Range(1,3);
                switch (random)
                {
                    case 1:
                        StartPatrol();
                        break;
                    case 2:
                        SetPatrolPosition();
                        StartPatrol();
                        break;
                    case 3:
                        if (currentState == EnemyState.Following)
                        {
                            if (nextTrailPoint < currentTrail.GetTrailList().Count) nextTrailPoint += 1;
                        }
                        else StartPatrol();
                        break;
                }
            }
        }
        else
        {
            if (isStuck) isStuck = false;
            if (stuckTimer != 1f) stuckTimer = 1f;
        }
        lastPosition = transform.position;
    }
    private void StuckTimer()
    {
        stuckTimer = 1f;
    }
    #endregion

    #region State Machine 
    private void HandleEnemyState()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                CheckForPlayer();
                break;
            case EnemyState.Patrolling:
                if (!CheckForPlayer()){ Patrol(); CheckForPlayerTrail(); }
                break;
            case EnemyState.Following:
                if (!CheckForPlayer()){ CheckForPlayerTrail(); if (!FollowTrail()) StartPatrol(); }
                break;
            case EnemyState.Chasing:
                if (!ChasePlayer()) 
                {
                    CheckForPlayer();
                    if (MoveToLastPosition()) StartPatrol();
                }
                break;
        }
    }
    private void SetMaterial(Material material)
    {
        mr.material = material;
        hatMeshRenderer.material = material;
    }
    #endregion

    #region Patrol 
    private void StartPatrol()
    {
        currentState = EnemyState.Patrolling; 
        SetMaterial(enemyNormal);
        patrolStart = true;
    }
    private void Patrol()
    {
        if (patrolStart) { if (patrolPosition == Vector3.zero) patrolPosition = transform.position; patrolStart = false; patrolTimer = 0f; };
        patrolTimer += Time.deltaTime * patrolTimerMultiplier;
        patrolTimer %= 360;
        float x = Mathf.Sin(patrolTimer) * patrolWidth;
        float z = Mathf.Sin(patrolTimer * 2) * patrolHeight;
        agent.SetDestination(new Vector3(patrolPosition.x + x, groundHeight, patrolPosition.z + z));
    }
    private void SetPatrolPosition()
    {
        patrolPosition = transform.position;
    }
    private void ResetPatrolPosition()
    {
        patrolPosition = Vector3.zero;
    }
    #endregion

    #region Follow 
    private void StartTrailFollow(Vector3 pointOnTrail)
    {
        GetNextTrailPoint(pointOnTrail);
        //Debug.Log("Following " + currentTrail + ", trail point: " + nextTrailPoint);
        currentState = EnemyState.Following;
        SetMaterial(enemyFollow);
    }
    private bool FollowTrail()
    {
        if (nextTrailPoint < currentTrail.GetTrailList().Count)
        {
            Vector3 targetTrailPoint = currentTrail.GetTrailList()[nextTrailPoint];
            Vector3 vectorToTarget = targetTrailPoint - transform.position;
            float distanceToTarget = vectorToTarget.magnitude;
            if (distanceToTarget > 0.85f) {
                if(agent.destination != targetTrailPoint) 
                {
                    agent.SetDestination(targetTrailPoint); 
                    //Debug.Log("Setting destination to: " + targetTrailPoint);
                }
            }
            else
            {
                nextTrailPoint++; 
                //Debug.Log("Reached trail point, moving to next one: " + nextTrailPoint);
                //Debug.Log("Following " + currentTrail + ", trail point: " + nextTrailPoint);
            }
            return true;
        }
        else return false;
    }

    private void GetNextTrailPoint(Vector3 trailPoint)
    {
        nextTrailPoint = currentTrail.GetTrailPointIndex(trailPoint) + 1;
    }
    #endregion

    #region Chase 
    private bool MoveToLastPosition()
    {
        if (agent.remainingDistance < 0.5f) return true;
        else return false;
    }
    private bool ChasePlayer()
    {
        if (!player) return false;
        Ray lineOfSightToPlayer = new(transform.position + Vector3.up * eyeHeight, (player.transform.position - transform.position).normalized);
        if (debugChaseView) Debug.DrawRay(transform.position + Vector3.up * eyeHeight, (player.transform.position - transform.position).normalized * lineOfSightDistance, Color.green, 0.01f);
        if (Physics.Raycast(lineOfSightToPlayer, out RaycastHit hit, lineOfSightDistance, detectionLayerMask))
        {
            if ((hit.point - transform.position).magnitude > lineOfSightDistance) return false;
            if (hit.collider.CompareTag("Player"))
            {
                agent.SetDestination(player.transform.position);
                if ((hit.point - transform.position).magnitude < attackRange + attackRangeAddition)
                {
                    if (!attacking) Attack();
                }
                return true;
            }
            else return false;
        }
        return false;
    }
    #endregion

    #region Attack 
    private void Attack()
    {
        if (canAttack) StartCoroutine(AttackTime());
    }
    private IEnumerator AttackTime()
    {
        damagePause = false;
        attacking = true;
        attackTrigger.SetActive(true);
        yield return new WaitForSeconds(attackTime);
        attackTrigger.SetActive(false);
        attacking = false;
    }
    public void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!damagePause)
            {
                collision.GetComponent<PlayerHealth>().Damage(attackDamage);
                damagePause = true;
            }
        }
    }
    #endregion

    #region Raycast Checks 
    private bool CheckForPlayerTrail()
    {
        Ray[] rays = RayCone();
        List<Trail> trailsDetected = new();
        List<Vector3> trailPointsDetected = new();
        trailDetected = false;
        for (int i = 0; i < rays.Length; i++)
        {
            Vector3 trailPointDetected = CheckRayHitPoint(rays[i], "PlayerTrail");
            Trail detectedTrail = CheckRayTrail(rays[i], "PlayerTrail");
            if (trailPointDetected != new Vector3(999999f, 999999f, 999999f))
            {
                //Debug.Log("Trail detected at: " + trailPointDetected);
                trailPointsDetected.Add(trailPointDetected);
                trailsDetected.Add(detectedTrail);
                trailDetected = true;
            }
        }
        if (trailDetected)
        {
            int freshestTrail = 0;
            for (int i = 0; i < trailsDetected.Count; i++)
            {
                int trailNumber = GetTrailNumber(trailsDetected[i]);
                if (trailNumber > freshestTrail) freshestTrail = trailNumber;
            }
            //Debug.Log("Freshers trail is " + freshestTrail);
            if (freshestTrail < GetTrailNumber(currentTrail)) return false;
            Vector3 closestTrailPoint = new(999999f, 999999f, 999999f);
            int trailPointChosenIndex = -1;
            for (int i = 0; i < trailPointsDetected.Count; i++)
            {
                if (GetTrailNumber(trailsDetected[i]) == freshestTrail)
                {
                    if (Vector3.Distance(trailPointsDetected[i], transform.position) < Vector3.Distance(closestTrailPoint, transform.position))
                    {
                        closestTrailPoint = trailPointsDetected[i];
                        trailPointChosenIndex = i;
                    }
                }
            }
            if (trailPointChosenIndex != -1)
            {
                currentTrail = trailsDetected[trailPointChosenIndex];
                StartTrailFollow(closestTrailPoint);
            }
        }
        return trailDetected;
    }
    private bool CheckForPlayer()
    {
        Ray[] rays = RayCone();
        playerDetected = false;
        for (int i = 0; i < rays.Length; i++)
        {
            Vector3 playerDetectedPoint = CheckRayHitPoint(rays[i], "Player");
            if (playerDetectedPoint != new Vector3(999999f, 999999f, 999999f))
            {
                //Debug.Log("Player detected at: " + playerDetectedPoint);
                playerDetected = true;
                currentState = EnemyState.Chasing;
                SetMaterial(enemyChase);
            }
        }
        return playerDetected;
    }
    private int GetTrailNumber(Trail trail)
    {
        if (trail == null) return 0;
        return int.Parse(Regex.Match(trail.name, @"\d+").Value);
    }
    private Trail CheckRayTrail(Ray ray, string tagToCheck)
    {
        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, detectionLayerMask))
        {
            if ((hit.point - transform.position).magnitude > lineOfSightDistance) return null;
            if (hit.collider.CompareTag(tagToCheck))
            {
                if (hit.collider.name.Any(char.IsDigit))
                {
                    return hit.collider.GetComponent<Trail>();
                }
            }
        }
        return null;
    }
    private Vector3 CheckRayHitPoint(Ray ray, string tagToCheck)
    {
        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, detectionLayerMask))
        {
            if ((hit.point - transform.position).magnitude > lineOfSightDistance) return new(999999f, 999999f, 999999f);
            if (hit.collider.CompareTag(tagToCheck))
            {
                //Debug.Log("Found PlayerTrail at: " + hit.point);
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
        if (!debugSightCone) return rays;
        for (int i = 0; i < rays.Length; i++)
        {
            Debug.DrawRay(rays[i].origin, rays[i].direction * detectionRange, Color.red, 0.01f);
        }
        return rays;
    }
    #endregion
}
