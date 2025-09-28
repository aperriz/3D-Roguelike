using System;
using UnityEngine;
using EnemyHelpers;
using UnityEditor;

[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(EnemyAIController))]
[RequireComponent(typeof(EnemyAnimationController))]
[RequireComponent(typeof(EnemyVision))]
public class Enemy : Entity
{
    public EnemyAIController enemyAIController;
    public EnemyAnimationController enemyAnimationController;
    public EnemyMeleeController enemyMeleeController;
    public EnemyRangedController enemyRangedController;
    public EnemyVision enemyVision;
    public EnemyController enemyController;
    public Rigidbody rb;
    public bool inCombat = false;

    public enum EnemyType
    {
        Melee,
        Ranged
    }

    public bool isBoss = false;
    public int spawnWeight = 1;

    [Header("Enemy Type")]
    public EnemyType enemyType;

    [Header("AI Settings")]
    [SerializeField] [Range(0.01f, 25f)] public float moveSpeed = 3f;
    [SerializeField] public float attackRange = 1.5f;
    [SerializeField] public float attackCooldown = 1f;
    [SerializeField] public float aggroRange = 50f;

    [Header("Animator Trigger Settings")]
    [SerializeField] public EnemyAnimationSettings attackAnimSettings;
    [SerializeField] public EnemyAnimationSettings hitAnimSettings;
    [SerializeField] public EnemyAnimationSettings deathAnimSettings;
    [SerializeField] public EnemyAnimationSettings idleAnimSettings;

    public float combatTimer
    {

        private set;
        get;
    }

    private void Start()
    {
        enemyAIController = GetComponent<EnemyAIController>();
        enemyAnimationController = GetComponent<EnemyAnimationController>();
        enemyVision = GetComponent<EnemyVision>();
        rb = GetComponent<Rigidbody>();
        enemyController = GetComponent<EnemyController>();

        combatTimer = 999f;

        enemyAIController.enemy = this;

        if (enemyType == EnemyType.Melee)
        {
            enemyMeleeController = GetComponent<EnemyMeleeController>();
            enemyMeleeController.enemy = this;
        }
        else if (enemyType == EnemyType.Ranged)
        {
            enemyRangedController = GetComponent<EnemyRangedController>();
            enemyRangedController.enemy = this;
        }

        if (isBoss)
        {
            SetMaxHealth(maxHealth * 2);
            SetHealth(maxHealth);

            if(enemyType == EnemyType.Melee)
            {
                enemyMeleeController.enemyMeleeWeaponController.MakeBossWeapon();
            }
            else
            {
                enemyRangedController.MakeBossWeapon();
            }
        }
    }

    private void Update()
    {
        if(enemyVision.hasTarget && enemyVision.canSeeTarget)
        {
            ResetTimer();
            inCombat = true;
        }

        combatTimer += Time.deltaTime;
        if ((combatTimer >= 30f || Vector3.Distance(enemyAIController.spawnpoint, transform.position) >= aggroRange) && !enemyVision.canSeeTarget && inCombat)
        {
            enemyAIController.LeaveCombat();
            inCombat = false;
        }

    }

    override public void TakeDamage(Attack attack, GameObject originObject)
    {
        base.TakeDamage(attack, originObject);
        combatTimer = 0f;
        enemyAIController.Hit(originObject);
        rb.AddForce(attack.meleeKnockback * (transform.position - originObject.transform.position).normalized, ForceMode.Impulse);
    }

    public void ResetTimer()
    {
        combatTimer = 0f;
    }

    public void ResetAnimation()
    {
        if(enemyType == EnemyType.Melee)
        {
            enemyMeleeController.enemyMeleeWeaponController.ResetAttack();
        }
    }

    public override void Die()
    {
        base.Die();
        enemyAnimationController.PlayDeath();
        
        enemyAIController.StopAllCoroutines();
        enemyAIController.enabled = false;

        enemyController.StopAllCoroutines();
        enemyController.enabled = false;

        enemyVision.StopAllCoroutines();
        enemyVision.enabled = false;

        if (enemyMeleeController != null)
        {
            enemyMeleeController.enemyMeleeWeaponController.StopAllCoroutines();
            enemyMeleeController.enemyMeleeWeaponController.enabled = false;

            enemyMeleeController.StopAllCoroutines();
            enemyMeleeController.enabled = false;
        }

        if (enemyRangedController != null)
        {
            enemyRangedController.StopAllCoroutines();
            enemyRangedController.enabled = false;
        }
    }
}

namespace EnemyHelpers
{
    [Serializable]
    public struct EnemyAnimationSettings
    {
        [Header("Action Trigger Toggles")]
        public bool needsActionID;
        public bool needsRightSide;
        public bool needsLeftSide;
        public bool needsSide;
        public bool needsTriggerID;

        [Header("Action Trigger Values")]
        public int actionID;
        public int rightSide;
        public int leftSide;
        public int side;
        public int triggerID;
        public bool looping;

        public AnimationClip[] clips;

        public static bool operator !=(EnemyAnimationSettings a, EnemyAnimationSettings b)
        {
            return a.needsActionID != b.needsActionID || a.needsRightSide != b.needsRightSide || a.needsLeftSide != b.needsLeftSide || a.needsSide != b.needsSide || a.needsTriggerID != b.needsTriggerID || a.actionID != b.actionID || a.rightSide != b.rightSide || a.leftSide != b.leftSide || a.side != b.side || a.triggerID != b.triggerID || a.looping != b.looping;
        }

        public static bool operator ==(EnemyAnimationSettings a, EnemyAnimationSettings b)
        {
            return a.needsActionID == b.needsActionID && a.needsRightSide == b.needsRightSide && a.needsLeftSide == b.needsLeftSide && a.needsSide == b.needsSide && a.needsTriggerID == b.needsTriggerID && a.actionID == b.actionID && a.rightSide == b.rightSide && a.leftSide == b.leftSide && a.side == b.side && a.triggerID == b.triggerID && a.looping == b.looping;
        }

        public override bool Equals(object obj)
        {
            if (obj is EnemyAnimationSettings)
            {
                EnemyAnimationSettings other = (EnemyAnimationSettings)obj;
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 23 + needsActionID.GetHashCode();
            hash = hash * 23 + needsRightSide.GetHashCode();
            hash = hash * 23 + needsLeftSide.GetHashCode();
            hash = hash * 23 + needsSide.GetHashCode();
            hash = hash * 23 + needsTriggerID.GetHashCode();
            hash = hash * 23 + actionID.GetHashCode();
            hash = hash * 23 + rightSide.GetHashCode();
            hash = hash * 23 + leftSide.GetHashCode();
            hash = hash * 23 + side.GetHashCode();
            hash = hash * 23 + triggerID.GetHashCode();
            return hash;
        }

        public float GetAnimationLength()
        {
            float totalLength = 0;

            foreach (AnimationClip clip in clips)
            {
                totalLength += clip.length;
            }

            return totalLength;
        }

        public float GetLoopingAnimationLength()
        {
            float totalLength = 0;

            for (int i = 0; i < clips.Length - 1; i++)
            {
                totalLength += clips[i].length;
            }

            return totalLength;
        }
    }
}