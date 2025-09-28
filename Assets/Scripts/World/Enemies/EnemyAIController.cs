using UnityEngine;
using Mirror;
using UnityEngine.AI;
using System.Collections;
using JetBrains.Annotations;

[RequireComponent(typeof(NavMeshAgent), typeof(Enemy), typeof(EnemyVision))]
public class EnemyAIController : NetworkBehaviour
{

    private EnemyVision enemyVision;
    private NavMeshAgent navMeshAgent;
    public Enemy enemy;

    public Vector3 spawnpoint;
    [SerializeField][SyncVar] private Vector3 currentDestination;

    [Header("Roam Settings")]

    [Tooltip("Enable roaming when no target is found")]
    [SerializeField][SyncVar] private bool roamingEnabled = true;

    [Tooltip("Actively Roaming")]
    [SyncVar] public bool roaming = false;

    [Tooltip("First position to limit roam")]
    [SyncVar] public Vector3 maxRoamPointA;

    [Tooltip("Second position to limit roam")]
    [SyncVar] public Vector3 maxRoamPointB;

    [Tooltip("Time to wait before roaming again after reaching a destination or finding a target")]
    [SyncVar] private float roamWaitTime = 2f;

    EnemyAnimationController enemyAnimationController;

    public bool moving
    {
        get => navMeshAgent.velocity.magnitude > 0.01f;
    }


#if UNITY_EDITOR
    [Header("Debug Settings")]
    [Tooltip("Show the enemy's roam range")]
    public bool showRoam = false;

    [Tooltip("Show the enemy's attack range")]
    public bool showAttackRange = false;
#endif

    private void Start()
    {
        enemyVision = GetComponent<EnemyVision>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        enemyAnimationController = GetComponent<EnemyAnimationController>();

        if (!isServer)
        {
            enemyVision.enabled = false;
            navMeshAgent.enabled = false;
            return;
        }

        if (!TryGetComponent(out Rigidbody rb))
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            rb.mass = 0;
            //rb.excludeLayers = LayerMask.GetMask("Player");
        }
        else
        {
            //rb.excludeLayers = LayerMask.GetMask("Player");
        }

        spawnpoint = transform.position;

        enemyVision.enemyAIController = this;

        SetSpeed(enemy.moveSpeed);

        navMeshAgent.stoppingDistance = enemy.enemyType == Enemy.EnemyType.Melee ? enemy.attackRange : 1.25f;

        Roam();
    }

    private void Update()
    {
        if (!isServer)
            return;

        if (enemy.dummy)
        {
            enemyVision.enabled = false;
            navMeshAgent.enabled = false;
            enabled = false;
            return;
        }

        if (enemy.isDead)
        {
            enemyVision.ClearTarget();
            enemyAnimationController.SetSpeed(Vector3.zero);
            navMeshAgent.velocity = Vector3.zero;
            navMeshAgent.updateRotation = false;
            navMeshAgent.enabled = false;
            enabled = false;
            return;
        }

        SetNavMeshStoppingDistance(enemyVision.hasTarget ? enemy.attackRange : 0.25f);

        if (navMeshAgent.destination != currentDestination && enemyVision.hasTarget && !enemy.isDead)
        {
            navMeshAgent.SetDestination(currentDestination);
            //Debug.Log($"EnemyAIController: Set new destination to {currentDestination}");
        }

        if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance && !navMeshAgent.pathPending)
        {
            navMeshAgent.updateRotation = false;
            // Get direction to the target (ignoring vertical axis)
            Vector3 direction = currentDestination - transform.position;
            direction.y = 0;

            if (direction.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
        }
        else if (!navMeshAgent.pathPending || !navMeshAgent.updateRotation)
        {
            navMeshAgent.updateRotation = true;
        }

        enemyAnimationController.SetSpeed(navMeshAgent.velocity);
    }

    private void OnDisable()
    {
        if (navMeshAgent != null)
            navMeshAgent.enabled = false;

        StopAllCoroutines();
    }

    public void SetSpeed(float speed)
    {
        if (!isServer)
        {
            CmdSetSpeed(speed);
            return;
        }

        navMeshAgent.speed = speed * enemy.MovementSpeedModifierPercent + enemy.MovementSpeedModifierFlat;
    }

    public void SetDestination(Vector3 destination)
    {
        if (!isServer)
            return;

        if (enemy.isDead)
            return;

        //Debug.Log("Set new destination at " + destination);

        navMeshAgent.SetDestination(destination);
        currentDestination = destination;
    }

    public Vector3 GetDestination()
    {
        if (!isServer)
            return Vector3.zero;

        return currentDestination;
    }

    public void ClearTarget()
    {
        if (!isServer)
            return;

        // Debug.Log("Clearing target");

        enemyVision.ClearTarget();
        if (navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.destination = transform.position;
            currentDestination = transform.position;
        }

    }
    private void Roam()
    {
        if (!roaming && !enemyVision.hasTarget && !enemy.isDead)
        {
            // Debug.Log("Roaming");
            navMeshAgent.stoppingDistance = enemy.enemyType == Enemy.EnemyType.Melee ? enemy.attackRange : 1.25f;
            SetDestination(new Vector3(Random.Range(maxRoamPointA.x, maxRoamPointB.x), 0, Random.Range(maxRoamPointA.z, maxRoamPointB.z)) + spawnpoint);
            roaming = true;
            StartCoroutine(WaitForRoam());
        }
    }

    public void Hit(GameObject originObject)
    {
        //enemyAnimationController.PlayHit();
        if (!enemy.dummy)
        {
            navMeshAgent.velocity = Vector3.zero;

            if (enemy.room != null)
                foreach (Enemy e in enemy.room.EnemiesInRoom)
                    e.enemyAIController.Alarm(originObject);
            else
                foreach (Enemy e in FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID))
                    e.enemyAIController.Alarm(originObject);

            if (!enemyVision.hasTarget)
            {
                enemyVision.SetCurrentTarget(originObject);
            }
        }


    }

    public void LeaveCombat()
    {
        ClearTarget();
        enemy.healthRegen = enemy.maxHealth * 0.05f;
        Roam();
    }

    public void SetNavMeshStoppingDistance(float dist)
    {
        navMeshAgent.stoppingDistance = dist;
    }

    public void Alarm(GameObject target)
    {
        if (!isServer)
            return;

        if (!enemyVision.hasTarget)
        {
            enemyVision.SetCurrentTarget(target);
        }
    }

    /*
     * 
     * 
     * 
     * Commands
     *
     *
     *
     */

    [Command(requiresAuthority = false)]
    private void CmdSetSpeed(float speed)
    {
        SetSpeed(speed);
    }

    /*
     * 
     * 
     * 
     * Coroutines
     * 
     * 
     * 
     */

    IEnumerator WaitForRoam()
    {

        // Wait until the enemy has reached its destination or a target is found
        yield return new WaitUntil(() => enemy.isDead || enemyVision.hasTarget || navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance);

        if (enemy.isDead)
            yield break;

        if (enemyVision.hasTarget)
        {
            //Debug.Log("EnemyAIController: Found target, stopping roaming");
        }
        else
        {
            //Debug.Log("EnemyAIController: Reached destination, stopping roaming");
            //Debug.Log("EnemyAIController: " + currentDestination);
        }

        if (roamingEnabled)
        {
            yield return new WaitForSecondsRealtime(roamWaitTime);
            roaming = false;
            Roam();
        }
        else
        {
            roaming = false;
        }
    }
}


namespace EnemyHelpers
{
    public enum AttackResponse
    {
        Success,
        BlockedByObstacle,
        OutOfRange,
        TargetNotFound,
        Moving,
        Attacking,
        Damaged,
        Failed,
        TargetDead
    }
}