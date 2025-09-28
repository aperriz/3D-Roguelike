using UnityEngine;
using UnityEngine.Events;
using Weapons;
using System;

[Serializable]
[CreateAssetMenu(fileName = "AbilityEffect", menuName = "Scriptable Objects/Abilities/AbilityEffect")]
public class AbilityEffect : ScriptableObject
{
    public enum EffectType
    {
        Damage,
        Heal,
        Buff,
        Debuff
    }

    public EffectType effectType;

    [Header("Continuous Effect")]
    [Tooltip("If true, the effect will be applied every tick while the ability is active")]
    public bool continuousEffect;
    [Tooltip("The time in between when the effect is applied and when it can next be applied")]
    public float tickRate;

    [Header("Buff/Debuff Settings")]
    public bool isStackable;
    public bool isUnique;
    public bool isRemovable;
    public bool isOverTime;
    public float duration;

    [Header("Damage/Heal Settings")]
    public int value;
    public bool isPercentage;
    public bool isCrit;
    public float critMultiplier;

    [Header("Damage Specific Settings")]
    public DamageType damageType;
    public AttackType attackType;
    public ElementalType elementalType;

    //event to be invoked
    public UnityEvent onApply;

    public void ApplyEffect(GameObject target, GameObject originObject)
    {
        switch (effectType)
        {
            // Handle checks in player controller
            case EffectType.Damage:
                value = isCrit ? (int)(value * critMultiplier) : value;
                target.GetComponent<IDamageable>().TakeDamage(this, originObject);
                break;
            case EffectType.Heal:
                value = isCrit ? (int)(value * critMultiplier) : value;
                target.GetComponent<IDamageable>().Heal(value, isPercentage);
                break;
            case EffectType.Buff:
                target.GetComponent<IBuffable>().AddBuff(this);
                break;
            case EffectType.Debuff:
                target.GetComponent<IBuffable>().AddDebuff(this);
                break;
        }
        onApply.Invoke();
    }

}
