using UnityEngine;
using Mirror;
using System.Collections;
using EnemyHelpers;

public class EnemyRangedController : MonoBehaviour
{
    public Enemy enemy;
    [SerializeField] private Attack stats;
    public bool canAttack = true;
    private Attack currentStats;

    public GameObject weaponGameObject;

    public EnemyProjectile enemyProjectile;
    public EnemyRangedProjectileSpawn spawnPoint;


    private void Start()
    {
        currentStats = stats;
        spawnPoint = weaponGameObject.GetComponent<EnemyRangedProjectileSpawn>();
        
        enemy.enemyAnimationController.weaponID = spawnPoint.weaponID;

        enemy.attackAnimSettings = spawnPoint.attackAnimSettings;
        enemy.hitAnimSettings = spawnPoint.hitAnimSettings;
        enemy.idleAnimSettings = spawnPoint.idleAnimSettings;
        enemy.deathAnimSettings = spawnPoint.deathAnimSettings;
        StartCoroutine(TryAttack());

    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }
    public void MakeBossWeapon()
    {
        currentStats.damage = Mathf.RoundToInt(currentStats.damage * 2);
    }

    public void Shoot()
    {
        GameObject projectile = Instantiate(currentStats.projectilePrefab, new Vector3(0, -100000, 0), Quaternion.identity, weaponGameObject.transform);
        enemyProjectile = projectile.GetComponent<EnemyProjectile>();
        enemyProjectile.enemy = enemy;

        if (currentStats == null)
        {
            //Debug.LogError("Stats is null");
            return;
        }

        if (enemyProjectile == null)
        {
            //Debug.LogError("Enemy projectile is null");
            return;
        }

        enemyProjectile.stats = currentStats;
        enemyProjectile.enemyObject = enemy.gameObject;

        Vector3 projectileTarget = enemy.enemyVision.hasTarget ? enemy.enemyVision.GetCurrentTarget().transform.position : transform.forward * 15f + transform.position;

        projectileTarget.y = projectileTarget.y + 0.9f;

        Debug.Log("Projectile target: " + projectileTarget);

        projectile.transform.localPosition = spawnPoint.projectileSpawnPoint.localPosition;
        projectile.transform.LookAt(projectileTarget);

        projectile.transform.parent = null;
        NetworkServer.Spawn(projectile);

        StartCoroutine(ResetAttack());
    }

    public AttackResponse Attack()
    {

        if (enemy.health <= 0)
        {
            //Debug.Log("Enemy is dead, cannot attack.");
            enabled = false;
            return AttackResponse.Failed;
        }

        if (enemy.enemyAIController.roaming)
        {
            //Debug.Log("Roaming, no need to attack");
            return AttackResponse.TargetNotFound;
        }

        if (enemy.enemyAIController.moving)
        {
            //Debug.Log("Enemy is moving, cannot attack.");
            return AttackResponse.Moving;
        }

        if (!canAttack)
        {
            //Debug.Log("Enemy is already attacking, cannot attack.");
            return AttackResponse.Attacking;
        }

        if (enemy.enemyAnimationController.GetAnimatorSettings() == enemy.hitAnimSettings)
        {
            //Debug.Log("Enemy is in hit animation, cannot attack.");
            return AttackResponse.Damaged;
        }

        if (enemy.enemyVision.hasTarget)
        {
            float distanceToTarget = Vector3.Distance(transform.position, enemy.enemyVision.GetCurrentTarget().transform.position);

            //Make sure nothing is blocking the attack
            Vector3 dirToTarget = (enemy.enemyVision.GetCurrentTarget().transform.position - transform.position).normalized;
            if (Physics.Raycast(transform.position + Vector3.up, dirToTarget, out RaycastHit hit, distanceToTarget, ~LayerMask.GetMask("Enemy", "Player")))
            {
                if (hit.collider.gameObject != enemy.enemyVision.GetCurrentTarget())
                {
                    //Debug.Log("Target is blocked by an obstacle.");
                    return AttackResponse.BlockedByObstacle;
                }
            }

            if (distanceToTarget <= enemy.attackRange)
            {
                if (!canAttack)
                    return AttackResponse.Attacking;

                canAttack = false;

                //Debug.Log("Attacking target");

                enemy.enemyAnimationController.Attack();

                StartCoroutine(GuarenteeCanAttack());

                return AttackResponse.Success ;
            }
            else
            {
                //Debug.Log("Target is out of range.");
                return AttackResponse.OutOfRange;
            }
        }
        else
        {
            //Debug.Log("No target to attack.");
        }

        //Debug.Log("Reached end of attack");
        return AttackResponse.Failed;
    }


    private IEnumerator ResetAttack()
    {
        yield return new WaitForSecondsRealtime(enemy.attackAnimSettings.GetAnimationLength() / 2);

        canAttack = true;

    }

    private IEnumerator TryAttack()
    {
        yield return new WaitForSecondsRealtime(1f);

        while (true)
        {
            if (canAttack)
                switch (Attack())
                {
                    case AttackResponse.TargetNotFound:
                        // Debug.Log("Enemy is not in combat or is dead");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown);
                        break;
                    case AttackResponse.Success:
                        // Debug.Log("Attack successful");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown);
                        break;
                    case AttackResponse.Failed:
                        // Debug.Log("Attack failed");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                    case AttackResponse.Damaged:
                        // Debug.Log("Attack failed, enemy is in hit animation");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                    case AttackResponse.BlockedByObstacle:
                        // Debug.Log("Attack failed, target is blocked by an obstacle");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                    case AttackResponse.OutOfRange:
                        // Debug.Log("Attack failed, target is out of range");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                    case AttackResponse.Moving:
                        // Debug.Log("Attack failed, enemy is moving");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                    case AttackResponse.Attacking:
                        // Debug.Log("Attack failed, enemy is already attacking");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 2);
                        break;
                    case AttackResponse.TargetDead:
                        // Debug.Log("Attack failed, enemy is dead");
                        enemy.enemyAIController.ClearTarget();
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                    default:
                        // Debug.LogError("Attack failed, unknown error");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                }

        }

    }

    private IEnumerator GuarenteeCanAttack()
    {
        yield return new WaitForSecondsRealtime(enemy.attackAnimSettings.GetAnimationLength());
        canAttack = true;
    }
}
