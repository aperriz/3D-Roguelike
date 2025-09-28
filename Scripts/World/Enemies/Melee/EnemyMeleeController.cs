using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyMeleeController : MonoBehaviour
{
    public Enemy enemy;
    public EnemyMeleeWeaponController enemyMeleeWeaponController;

    private List<Collider> affectedColliders = new();

    [SerializeField] private LayerMask defaultLayerMask;

    private bool canAttack = true;

    private void OnEnable()
    {
        defaultLayerMask = LayerMask.GetMask("Enemies");

        StartCoroutine(TryAttack());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        affectedColliders.Clear();
    }

    public int Attack()
    {

        if (enemy.health <= 0)
        {
            Debug.Log("Enemy is dead, cannot attack.");
            enabled = false;
            return -1;
        }

        if (enemy.enemyAIController.roaming)
        {
            Debug.Log("Roaming, no need to attack");
            return -1;
        }

        if (enemy.enemyAIController.moving)
        {
            Debug.Log("Enemy is moving, cannot attack.");
            return 1;
        }

        if (!canAttack)
        {
            Debug.Log("Enemy is already attacking, cannot attack.");
            return 1;
        }

        if (enemy.enemyAnimationController.GetAnimatorSettings() == enemy.hitAnimSettings)
        {
            Debug.Log("Enemy is in hit animation, cannot attack.");
            return 2;
        }

        if (enemy.enemyVision.hasTarget)
        {
            float distanceToTarget = Vector3.Distance(transform.position, enemy.enemyVision.GetCurrentTarget().transform.position);

            //Make sure nothing is blocking the attack
            Vector3 dirToTarget = (enemy.enemyVision.GetCurrentTarget().transform.position - transform.position).normalized;
            if (Physics.Raycast(transform.position, dirToTarget, out RaycastHit hit, distanceToTarget))
            {
                if (hit.collider.gameObject != enemy.enemyVision.GetCurrentTarget())
                {
                    Debug.Log("Target is blocked by an obstacle.");
                    return 1;
                }
            }

            if (distanceToTarget <= enemy.attackRange)
            {
                if (!canAttack)
                    return 1;

                canAttack = false;

                Debug.Log("Attacking target");

                enemy.enemyAnimationController.Attack();
                enemyMeleeWeaponController.Attack();

                StartCoroutine(GuarenteeCanAttack());

                return 0;
            }
            else
            {
                Debug.Log("Target is out of range.");
            }
        }
        else
        {
            Debug.Log("No target to attack.");
        }

        return -1;
    }

    public void Die()
    {
        if (enemy.health <= 0)
        {
            Debug.Log("Enemy is dead, cannot die.");
            enabled = false;
            return;
        }

    }

    public void Hit()
    {
        StartCoroutine(ResetAttack());
        StopCoroutine(GuarenteeCanAttack());
    }

    /*
     * 
     * 
     * Coroutines
     * 
     * 
     * 
     */

    private IEnumerator ResetAttack()
    {
        yield return new WaitForSeconds(enemy.attackAnimSettings.GetAnimationLength()/2);
        
        affectedColliders.Clear();
        enemyMeleeWeaponController.ResetAttack();

        canAttack = true;
        
    }

    private IEnumerator TryAttack()
    {
        yield return new WaitForSeconds(1f);

        while (true)
        {
            if (canAttack)
                switch (Attack())
                {
                    case -1:
                        Debug.Log("Enemy is not in combat or is dead");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown);
                        break;
                    case 0:
                        Debug.Log("Attack successful");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown);
                        break;
                    case 1:
                        Debug.Log("Attack failed");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown/10);
                        break;
                    case 2:
                        Debug.Log("Attack failed, enemy is in hit animation");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                    default:
                        Debug.LogError("Attack failed, unknown error");
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown / 10);
                        break;
                }

        }

    }

    private IEnumerator GuarenteeCanAttack()
    {
        yield return new WaitForSeconds(enemy.attackAnimSettings.GetAnimationLength());
        canAttack = true;
    }

}
