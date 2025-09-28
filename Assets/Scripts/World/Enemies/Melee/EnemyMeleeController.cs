using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using EnemyHelpers;
using UnityEngine.AddressableAssets;
using System.Linq;

[DisallowMultipleComponent]
public class EnemyMeleeController : MonoBehaviour
{
    public Enemy enemy;
    public EnemyMeleeWeaponController enemyMeleeWeaponController;

    private List<Collider> affectedColliders = new();

    [SerializeField] private LayerMask defaultLayerMask;

    AudioClip[] swingSounds;

    private bool canAttack = true;

    private void OnEnable()
    {
        defaultLayerMask = LayerMask.GetMask("Enemy");

        StartCoroutine(TryAttack());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        affectedColliders.Clear();
    }

    public AttackResponse Attack()
    {

        if (enemy.health <= 0)
        {
            // Debug.Log("Enemy is dead, cannot attack.");
            enabled = false;
            return AttackResponse.TargetNotFound;
        }

        if (enemy.enemyAIController.roaming)
        {
            // Debug.Log("Roaming, no need to attack");
            return AttackResponse.TargetNotFound;
        }

        if (enemy.enemyAIController.moving)
        {
            // Debug.Log("Enemy is moving, cannot attack.");
            return AttackResponse.Moving;
        }

        if (!canAttack)
        {
            // Debug.Log("Enemy is already attacking, cannot attack.");
            return AttackResponse.Attacking;
        }

        if (enemy.enemyAnimationController.GetAnimatorSettings() == enemy.hitAnimSettings)
        {
            // Debug.Log("Enemy is in hit animation, cannot attack.");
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
                    // Debug.Log("Target is blocked by an obstacle.");
                    return AttackResponse.BlockedByObstacle;
                }
            }

            if (distanceToTarget <= enemy.attackRange)
            {
                if (!canAttack)
                    return AttackResponse.Attacking;

                canAttack = false;

                // Debug.Log("Attacking target");

                enemy.enemyAnimationController.Attack();
                enemyMeleeWeaponController.Attack();

                StartCoroutine(GuarenteeCanAttack());

                return AttackResponse.Success;
            }
            else
            {
                // Debug.Log("Target is out of range.");
            }
        }
        else
        {
            // Debug.Log("No target to attack.");
        }

        return AttackResponse.TargetNotFound;
    }

    public void Die()
    {
        if (enemy.health <= 0)
        {
            // Debug.Log("Enemy is dead, cannot die.");
            enabled = false;
            return;
        }

    }

    public void Hit()
    {
        StartCoroutine(ResetAttack());
        StopCoroutine(GuarenteeCanAttack());
        AudioSource.PlayClipAtPoint(swingSounds[Random.Range(0, swingSounds.Length)], transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
    }

    private void Awake()
    {
        swingSounds = Addressables.LoadAssetsAsync<AudioClip>("BladeSounds", null).WaitForCompletion().ToArray();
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
        yield return new WaitForSecondsRealtime(enemy.attackAnimSettings.GetAnimationLength()/2);
        
        affectedColliders.Clear();
        enemyMeleeWeaponController.ResetAttack();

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
                        yield return new WaitForSecondsRealtime(enemy.attackCooldown/10);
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
