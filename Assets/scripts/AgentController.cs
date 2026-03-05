using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }

    [Header("References")]
    [SerializeField] private NavMeshAgent Agent;
    [SerializeField] private Transform Player;
    [SerializeField] private Transform[] PatrolPoints;
    [SerializeField] Ashigaruweapon weapon;
    [SerializeField] Animator animator;
    
    [Header("Sound effects")]
    [SerializeField] private AudioClip attack1Clip;
    

    [Header("Vision Settings")]
    [SerializeField] private float visionRange = 4f;
    [SerializeField] private float visionAngle = 20f;
    [SerializeField] private float loseSightTime = 5f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float eyeHeight = 0.3f;
    [SerializeField] private float playerHeightOffset = 0.5f;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private float attackCooldown = 1.5f;
    
    private float attackTimer;
    private int currentPoint = 0;
    private float loseTimer = 0f;
    private bool canSeePlayer;
    private float distanceToPlayer;
    private State currentState = State.Patrol;
    private Vector3 lastForward;
    

    void Start()
    {
        GoToNextPoint();
        lastForward = Vector3.forward;
        
    }

    void Update()
    {
        attackTimer += Time.deltaTime;
        
        
          UpdateVision();

    switch (currentState)
    {
        case State.Patrol:
            PatrolState();
            break;

        case State.Chase:
            ChaseState();
            break;

        case State.Attack:
            AttackState();
            break;
    }
    UpdateAnimation();
    }

    void Patrol()
    {
        if (!Agent.pathPending && Agent.remainingDistance < 0.5f)
        {
            GoToNextPoint();
        }
    }

    void GoToNextPoint()
    {
        if (PatrolPoints.Length == 0) return;

        Agent.SetDestination(PatrolPoints[currentPoint].position);
        currentPoint = (currentPoint + 1) % PatrolPoints.Length;
    }

    
    
    void UpdateVision()
    {
        Vector3 enemyEyePos = transform.position + Vector3.up * eyeHeight;
        Vector3 playerTargetPos = Player.position + Vector3.up * playerHeightOffset;

        Vector3 dirToPlayer = (playerTargetPos - enemyEyePos);
        distanceToPlayer = dirToPlayer.magnitude;

        float angle = Vector3.Angle(transform.forward, dirToPlayer);

        bool inRange = distanceToPlayer <= visionRange;
        bool inAngle = angle <= visionAngle;

        canSeePlayer = false;

        if (inRange && inAngle)
        {
            if (!Physics.Raycast(enemyEyePos, dirToPlayer.normalized, distanceToPlayer, obstacleMask))
            {
                canSeePlayer = true;
            }
        }
    }

    void PatrolState()
    {
        Patrol();
        Agent.speed = 1f;

        if (canSeePlayer)
        {
            currentState = State.Chase;
        }
    }

    void ChaseState()
    {
        Agent.SetDestination(Player.position);
        Agent.speed = 2.5f;

        if (distanceToPlayer <= attackRange)
        {
            currentState = State.Attack;
            return;
        }

        if (!canSeePlayer)
        {
            loseTimer += Time.deltaTime;

            if (loseTimer >= loseSightTime)
            {
                loseTimer = 0f;
                currentState = State.Patrol;
                GoToNextPoint();
            }
        }
        else
        {
            loseTimer = 0f;
        }
    }
    
    void AttackState()
    {
        Agent.SetDestination(transform.position);
        Agent.speed = 0f;

        transform.LookAt(Player);
        Attack();

        if (distanceToPlayer > attackRange)
        {
            currentState = State.Chase;
        }

    
}
    public void Attack()
    {
        if (attackTimer < attackCooldown) return;
        animator.SetTrigger("Attack");
        AudioManager.Instance.PlaySFX(attack1Clip);
    
        attackTimer = 0f;

        Debug.Log("Enemy Attacked!");
    }
    
    
    
    
    
    void OnDrawGizmos()
    {
        if (Player == null) return;
                
        Vector3 leftBoundary = Quaternion.Euler(0, -visionAngle, 0) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0, visionAngle, 0) * transform.forward;

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary * visionRange);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary * visionRange);

        Vector3 enemyEyePos = transform.position + Vector3.up * eyeHeight;
        Vector3 playerTargetPos = Player.position + Vector3.up * playerHeightOffset;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(enemyEyePos, playerTargetPos);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

   
    public void EnableWeaponDamage()
    {
        weapon.EnableDamage();
    }

    public void DisableWeaponDamage()
    {
        weapon.DisableDamage();
    }

    // Movement animation control based on speed

    private float turnAmount;
    
    void UpdateAnimation()
    {
        float speed = Agent.velocity.magnitude;

        // calculate how dir.angel changed
        float turn = Vector3.SignedAngle(transform.forward, Agent.desiredVelocity, Vector3.up);
        
        animator.SetFloat("Turn", turn);
        animator.SetFloat("Speed", speed);
        
    }

}