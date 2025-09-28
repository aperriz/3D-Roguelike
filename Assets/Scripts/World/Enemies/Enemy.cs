using System;
using UnityEngine;
using EnemyHelpers;
using UnityEditor;
using System.Collections;
using UnityEngine.UIElements;
using Mirror;

[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(EnemyAIController))]
[RequireComponent(typeof(EnemyAnimationController))]
[RequireComponent(typeof(EnemyVision))]
[DisallowMultipleComponent]
public class Enemy : Entity
{
    public enum EnemyType
    {
        Melee,
        Ranged
    }

    int baseMaxHealth;

    public EnemyAIController enemyAIController;
    public EnemyAnimationController enemyAnimationController;
    public EnemyMeleeController enemyMeleeController;
    public EnemyRangedController enemyRangedController;
    public EnemyVision enemyVision;
    public EnemyController enemyController;
    public Rigidbody rb;
    public bool inCombat = false;
    public RoomBehaviour room;
    [SerializeField] public bool dummy = false;

    public bool isBoss = false;
    public float spawnWeight = 1f;

    [Header("Enemy Type")]
    public EnemyType enemyType;


    [Header("Materials")]
    [SerializeField] private Material epicMaterial;
    [SerializeField] private Material bossMaterial;

    [Header("AI Settings")]
    [SerializeField][Range(0.01f, 25f)] public float moveSpeed = 3f;
    [SerializeField] public float attackRange = 1.5f;
    [SerializeField] public float attackCooldown = 1f;
    [SerializeField] public float aggroRange = 100f;
    private float defaultAttackCooldown;

    private float attackSpeed = 0;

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
        if (!isServer)
            return;

        baseMaxHealth = maxHealth;

        attackSpeed = attackCooldown;

        enemyAIController = GetComponent<EnemyAIController>();
        enemyAnimationController = GetComponent<EnemyAnimationController>();
        enemyVision = GetComponent<EnemyVision>();
        rb = GetComponent<Rigidbody>();
        enemyController = GetComponent<EnemyController>();

        combatTimer = 999f;

        enemyAIController.enemy = this;

        foreach (Transform child in transform)
        {
            if (child.name != "Root")
                child.gameObject.tag = "Enemy";
        }

        if (enemyType == EnemyType.Melee)
        {
            if (TryGetComponent(out enemyMeleeController))
            {
                enemyMeleeController.enemy = this;
            }

        }
        else if (enemyType == EnemyType.Ranged)
        {
            if (TryGetComponent(out enemyRangedController))
            {
                enemyRangedController.enemy = this;
            }
        }

        defaultAttackCooldown = attackCooldown;

        MovementSpeedModifierFlat.OnValueChanged += SetSpeed;

        MovementSpeedModifierPercent.OnValueChanged += SetSpeed;

        AttackSpeedModifierFlat.OnValueChanged += SetAttackSpeed;

        AttackSpeedModifierPercent.OnValueChanged += (SetAttackSpeed);

        base.Start();

    }

    private void Update()
    {
        base.Update();

        if (isDead)
            return;

        if (enemyVision.hasTarget && enemyVision.canSeeTarget)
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

    private void SetAttackSpeed(float v)
    {
        if (!isServer)
        {
            CmdSetAttackSpeed(v);
            return;
        }

        attackCooldown = defaultAttackCooldown / AttackSpeedModifierPercent - AttackSpeedModifierFlat;
    }

    override public void TakeDamage(Attack attack, GameObject originObject, StatModifier damageMultiplier, StatModifier damageFlatAddition)
    {
        if (isDead)
            return;

        if (!isServer)
            return;

        base.TakeDamage(attack, originObject, damageMultiplier, damageFlatAddition);

        combatTimer = 0f;
        enemyAIController.Hit(originObject);
        Debug.Log("Hit by " + attack.name + " from " + (transform.position - originObject.transform.position).normalized);

        var force = attack.meleeKnockback * (transform.position - originObject.transform.position).normalized;
        force.y = 0;
        if (!invincible && attack.attackType == Weapons.AttackType.Melee && !dummy)
            rb.AddForce(force, ForceMode.Impulse);
    }

    public void ResetTimer()
    {
        combatTimer = 0f;
        healthRegen = 0;
    }

    public void ResetAnimation()
    {
        if (enemyType == EnemyType.Melee)
        {
            enemyMeleeController.enemyMeleeWeaponController.ResetAttack();
        }
    }

    public override void Die()
    {
        base.Die();

        if (room)
            room.RemoveEnemy(this);

        StartCoroutine(DespawnEnemy());

        Debug.Log("Enemy is dead");

        enemyAnimationController.PlayDeath();

        enemyAIController.enabled = false;

        enemyController.enabled = false;

        enemyVision.enabled = false;

        if (enemyMeleeController != null)
        {
            enemyMeleeController.enemyMeleeWeaponController.enabled = false;

            enemyMeleeController.enabled = false;
        }

        if (enemyRangedController != null)
        {
            enemyRangedController.enabled = false;
        }

        foreach (Collider collider in GetColliders())
        {
            collider.enabled = false;
        }

        foreach (Rigidbody rb in GetComponents<Rigidbody>())
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>())
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }


    }

    public float GetSpawnWeight()
    {
        return isBoss ? spawnWeight * 3 : spawnWeight;
    }

    public void MakeBoss()
    {
        if (isBoss)
            return;


        StartCoroutine(MakeBossDelay());
    }

    public Collider[] GetColliders()
    {
        Collider[] colliders = new Collider[GetComponents<Collider>().Length + GetComponentsInChildren<Collider>().Length];
        int i = 0;
        foreach (Collider collider in GetComponents<Collider>())
        {
            colliders[i] = collider;
            i++;
        }
        foreach (Collider collider in GetComponentsInChildren<Collider>())
        {
            colliders[i] = collider;
            i++;
        }
        return colliders;
    }

    private void SetSpeed(float value)
    {
        //Debug.Log($"Enemy: {name} Setting speed to {value}");
        if (!isServer)
        {
            CmdSetSpeed(value);
            return;
        }

        enemyAIController.SetSpeed(moveSpeed);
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
    private void CmdMakeBoss()
    {
        Debug.Log($"Making {name} boss");

        transform.GetChild(0).GetComponent<SkinnedMeshRenderer>().materials = new Material[] { bossMaterial };

        isBoss = true;
        transform.localScale *= 1.25f;
        SetMaxHealth(baseMaxHealth * 2);
        SetHealth(maxHealth);

        if (enemyType == EnemyType.Melee)
        {
            enemyMeleeController.enemyMeleeWeaponController.MakeBossWeapon();
        }
        else
        {
            enemyRangedController.MakeBossWeapon();
        }
    }

    [Command(requiresAuthority = false)]
    private void CmdSetSpeed(float value)
    {
        SetSpeed(value);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetAttackSpeed(float v)
    {
        SetAttackSpeed(v);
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

    private IEnumerator DespawnEnemy()
    {
        yield return new WaitForSecondsRealtime(10f);
        Debug.Log("Despawn enemy");
        while (transform.position.y > -5f)
        {
            transform.position += Vector3.down * Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }

    private IEnumerator MakeBossDelay()
    {
        yield return new WaitForSecondsRealtime(0.1f);


        if (!isServer)
        {
            CmdMakeBoss();
            yield break;
        }

        Debug.Log($"Making {name} boss");

        transform.GetChild(0).GetComponent<SkinnedMeshRenderer>().materials = new Material[] { bossMaterial };

        isBoss = true;
        transform.localScale *= 1.25f;
        SetMaxHealth(maxHealth * 2);
        SetHealth(maxHealth);

        if (enemyType == EnemyType.Melee)
        {
            enemyMeleeController.enemyMeleeWeaponController.MakeBossWeapon();
        }
        else
        {
            enemyRangedController.MakeBossWeapon();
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