using UnityEngine;
using UnityEngine.Events;
using UnityEditor;
using Weapons;
using System;
using System.Collections;

[Serializable]
//[CreateAssetMenu(fileName = "AbilityEffect", menuName = "Scriptable Objects/Abilities/AbilityEffect")]
public struct AbilityEffect : IEquatable<AbilityEffect>
{
    public enum EffectType
    {
        Damage,
        Heal,
        Buff,
        Debuff
    }

    public enum BuffStatType
    {
        MovementSpeed,
        AttackSpeed,
        Damage,
        Armor,
        Shield,
        MaxHealth,
        Invincibility
    }

    public enum BuffType
    {
        Flat,
        Percentage
    }

    [SerializeField] public float value;
    [SerializeField] public EffectType effectType;
    [SerializeField] public string effectName;
    [SerializeField] public float duration;

    [Header("Buff/Debuff Settings")]
    [SerializeField] public bool isRemovable;
    [SerializeField] public bool isPermanent;
    [SerializeField] public BuffType buffType;
    [SerializeField] public BuffStatType buffStatType;

    [Header("Damage/Heal Settings")]
    [SerializeField] public bool isPercentage;
    [Tooltip("If true, the effect will be applied every tick while the ability is active")]
    [SerializeField] public bool continuousEffect;

    [Header("Damage Specific Settings")]
    [SerializeField] public DamageType damageType;
    [SerializeField] public AttackType attackType;
    [SerializeField] public ElementalType elementalType;
    [SerializeField] public float damageMultiplier;
    [SerializeField] public float damageFlatAddition;

    [Header("Heal Specific Settings")]
    [SerializeField] public float healMultiplier;
    [SerializeField] public float healFlatAddition;

    //event to be invoked
    //[SerializeField] public UnityEvent onApply;

    public void ApplyEffect(GameObject target, GameObject originObject)
    {
        IDamageable damageable = target.GetComponent<IDamageable>();

        if (damageable == null)
        {
            damageable = target.GetComponentInParent<IDamageable>();
        }
        if (damageable == null)
        {
            Debug.LogError("Target does not have IDamageable component");
            return;
        }

        IBuffable buffable = target.GetComponent<IBuffable>();
        if (buffable == null)
        {
            buffable = target.GetComponentInParent<IBuffable>();
        }
        if (buffable == null)
        {
            Debug.LogError("Target does not have IBuffable component");
            return;
        }

        switch (effectType)
        {
            case EffectType.Damage:
                damageable.TakeDamage(this, originObject, damageMultiplier, damageFlatAddition);
                break;
            case EffectType.Heal:
                damageable.Heal((int)value, isPercentage, healMultiplier, healFlatAddition);
                break;
            case EffectType.Buff:
                buffable.AddBuff(this);
                Debug.Log("Buff applied");
                break;
            case EffectType.Debuff:
                buffable.AddDebuff(this);
                Debug.Log("Debuff applied");
                break;
        }

        return;
    }

    public bool TargetIsValid(GameObject target)
    {
        if (target == null)
        {
            Debug.LogError("Target is null");
            return false;
        }

        // Check if the target has the required component
        if (!target.TryGetComponent<IDamageable>(out var _))
        {
            Debug.LogError("Target does not have IDamageable component");
            return false;
        }

        if (!target.TryGetComponent<IBuffable>(out _))
        {
            Debug.LogError("Target does not have IBuffable component");
            return false;
        }

        return true;
    }

    public bool Equals(AbilityEffect other)
    {
        return effectName == other.effectName;
    }

    public override string ToString()
    {
        return effectName;
    }
}
