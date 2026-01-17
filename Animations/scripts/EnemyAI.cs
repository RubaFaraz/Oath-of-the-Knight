using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private enum AIState
    {
        Patrol,
        Chase
    }

    [Header("References")]
    public Transform player;          // Drag Player here
    public Animator animator;         // Drag Animator here

    [Header("Patrol Settings")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2f;
    public float waitTimeAtPoint = 1f;

    [Header("Detection Settings")]
    public float detectionRadius = 8f;
    public float loseRadius = 12f;
    public float chaseSpeed = 3.5f;

    [Header("⚔ Attack Settings")]
    public float attackDistance = 1.8f;
    public float attackCooldown = 2f;

    private NavMeshAgent agent;
    private AIState currentState;
    private int patrolIndex;
    private float waitTimer;
    private float lastAttackTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        currentState = AIState.Patrol;
        patrolIndex = 0;

        agent.speed = patrolSpeed;
        agent.stoppingDistance = 0f;
        agent.autoBraking = true;

        GoToNextPatrolPoint();
    }

    void Update()
    {
        if (!player || patrolPoints.Length == 0) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (currentState == AIState.Patrol)
            Patrol(distance);
        else
            Chase(distance);

        UpdateAnimation();
    }

    // ================= PATROL =================
    void Patrol(float distance)
    {
        if (distance <= detectionRadius)
        {
            SwitchToChase();
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTimeAtPoint)
            {
                waitTimer = 0f;
                GoToNextPatrolPoint();
            }
        }
    }

    // ================= CHASE + ATTACK =================
    void Chase(float distance)
    {
        agent.speed = chaseSpeed;
        agent.stoppingDistance = attackDistance;

        if (distance > attackDistance)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            agent.ResetPath();
            FacePlayer();
            Attack();
        }

        if (distance >= loseRadius)
        {
            SwitchToPatrol();
        }
    }

    // ================= ATTACK =================
   public EnemyAttackDamage attackDamage;

void Attack()
{
    if (Time.time >= lastAttackTime + attackCooldown)
    {
        lastAttackTime = Time.time;
        animator.SetTrigger("Attack");
        attackDamage.StartAttack();
    }
}


    // ================= STATE SWITCH =================
    void SwitchToChase()
    {
        currentState = AIState.Chase;
        waitTimer = 0f;
    }

    void SwitchToPatrol()
    {
        currentState = AIState.Patrol;
        agent.speed = patrolSpeed;
        agent.stoppingDistance = 0f;
        waitTimer = 0f;
        GoToNextPatrolPoint();
    }

    // ================= PATROL POINT =================
    void GoToNextPatrolPoint()
    {
        agent.SetDestination(patrolPoints[patrolIndex].position);
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    // ================= ROTATION =================
    void FacePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                Time.deltaTime * 8f
            );
        }
    }

    // ================= ANIMATION =================
    void UpdateAnimation()
    {
        if (!animator) return;
        animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    // ================= GIZMOS =================
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, loseRadius);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }
}
