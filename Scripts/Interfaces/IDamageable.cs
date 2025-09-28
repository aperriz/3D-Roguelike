using Weapons;
using UnityEngine;
public interface IDamageable
{
    public abstract void TakeDamage(Attack attack, GameObject originObject);
    public abstract void TakeDamage(AbilityEffect effect, GameObject originObject);
    public abstract void Heal(int amount, bool isPercent);
    public abstract void SetHealth(int newHealth);
    public abstract void SetMaxHealth(int newMaxHealth);
    public abstract void Die();

}
