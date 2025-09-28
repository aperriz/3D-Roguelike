using Weapons;
using UnityEngine;
public interface IDamageable
{
    public abstract void TakeDamage(Attack attack, GameObject originObject, StatModifier multiplier, StatModifier flatAddition);
    public abstract void TakeDamage(AbilityEffect effect, GameObject originObject, StatModifier multiplier, StatModifier flatAddition);
    public abstract void Heal(int amount, bool isPercent, StatModifier healMultiplier, StatModifier healFlatAddition);
    public abstract void SetHealth(int newHealth);
    public abstract void SetMaxHealth(int newMaxHealth);
    public abstract void Die();

}
