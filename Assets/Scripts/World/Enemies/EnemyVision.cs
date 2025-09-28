using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [Range(0, 360)] public float viewAngle = 45f;
    public float delayBetweenChecks = 0.2f;

    public LayerMask targetMask;
    private LayerMask obstacleMask;

    private HashSet<PlayerEntity> targets = new();
    private PlayerEntity currentTarget;
    private Vector3 roamTarget;
    
    public bool canSeeTarget
    {
        set { }
        get => targets.Contains(currentTarget);
    }
    public bool hasTarget
    {
        set { }
        get => currentTarget != null;
    }

    public EnemyAIController enemyAIController;

#if UNITY_EDITOR
    public bool showSight = false;
#endif

    private void Start()
    {
        obstacleMask = ~targetMask;

        StartCoroutine(FindTargetsDelay());
    }

    private void Update()
    {
        if (currentTarget != null && !enemyAIController.enemy.isDead)
        {
            enemyAIController.SetDestination(currentTarget.transform.position);
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    void FindVisibleTargets()
    {
        if(currentTarget != null)
            if (currentTarget.isDead)
                enemyAIController.LeaveCombat();

        PlayerEntity pastTarget = currentTarget;

        targets.Clear();

        Collider[] targetsInViewRadius = Physics.OverlapSphere(transform.position, enemyAIController.enemy.aggroRange, targetMask);

        foreach (Collider target in targetsInViewRadius)
        {
            GameObject targetGO = target.gameObject;
            Vector3 dirToTarget = (targetGO.transform.position - transform.position).normalized;
            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, targetGO.transform.position);
                if (!Physics.Raycast(transform.position, dirToTarget, distanceToTarget, obstacleMask))
                {
                    if (!targetGO.TryGetComponent(out PlayerEntity player))
                        return;

                    if (player.isDead || !player.playerController.hasCharacter)
                        return;

                    targets.Add(player);

                    if (currentTarget == null)
                    {
                        currentTarget = player;
                    }
                    else
                    {
                        if (Vector3.Distance(currentTarget.transform.position, transform.position) > Vector3.Distance(targetGO.transform.position, transform.position))
                        {
                            currentTarget = player;
                            enemyAIController.SetNavMeshStoppingDistance(enemyAIController.enemy.attackRange);
                        }
                    }


                }
            }
        }

        if(pastTarget != currentTarget)
        {
            if(pastTarget != null)
                pastTarget.OnDeath -= PlayerDead;

            if (currentTarget != null)
            {
                currentTarget.OnDeath += PlayerDead;
                enemyAIController.enemy.ResetTimer();
                enemyAIController.enemy.inCombat = true;
            }
        }
    }

    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal)
            angleInDegrees += transform.eulerAngles.y;

        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }

    public void ClearTarget()
    {
        currentTarget = null;
    }

    private void PlayerDead()
    {
        if(enemyAIController == null)
            return;

        enemyAIController.ClearTarget();
        Debug.Log("Player Dead");
    }

    public PlayerEntity GetCurrentTarget()
    {
        return currentTarget;
    }

    public void SetCurrentTarget(GameObject target)
    {
        if(target == null)
            return;

        if(!target.TryGetComponent(out PlayerEntity player))
            return;

        currentTarget = player;
        enemyAIController.enemy.ResetTimer();
        enemyAIController.enemy.inCombat = true;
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

    IEnumerator FindTargetsDelay()
    {
        while (TryGetComponent(out Enemy enemy) && enemy.health > 0)
        {
            yield return new WaitForSecondsRealtime(delayBetweenChecks);
            FindVisibleTargets();
        }

    }
}
