using Mirror;
using Weapons;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using JetBrains.Annotations;

public class Entity : NetworkBehaviour, IDamageable
{
    [SyncVar] public int maxHealth = 100;
    [SyncVar(hook = nameof(OnHealthChanged))] public int health = 100;
    [SyncVar] public int shield = 0;
    [SyncVar] private bool invincible = false;
    [SyncVar] public bool isDead = false;

    [Header("Weaknesses and Resistances")]
    [SerializeField] private List<AttackType> attackWeaknesses;
    [SerializeField] private List<AttackType> attackResistances;

    [SerializeField] private List<DamageType> damageWeaknesses;
    [SerializeField] private List<DamageType> damageResistances;

    [SerializeField] private List<ElementalType> elementalWeaknesses;
    [SerializeField] private List<ElementalType> elementalResistances;
    [SerializeField] private List<ElementalType> elementalImmunities;

    private void Start()
    {
        if (!isServer)
            return;

        SetHealth(maxHealth);
    }

    public virtual void TakeDamage(Attack attack, GameObject originObject)
    {
        if(invincible)
            return;

        if (!isServer)
            CmdTakeDamage(attack, originObject);
        else
        {
            var amount = attack.damage;

            if (attackWeaknesses.Contains(attack.attackType))
                amount *= 2;
            if (attackResistances.Contains(attack.attackType))
                amount /= 2;

            if (damageWeaknesses.Contains(attack.damageType))
                amount *= 2;
            if (damageResistances.Contains(attack.damageType))
                amount /= 2;

            if (elementalWeaknesses.Contains(attack.elementalType))
                amount *= 2;
            if (elementalResistances.Contains(attack.elementalType))
                amount /= 2;
            if (elementalImmunities.Contains(attack.elementalType))
                amount = 0;

            if (shield > 0)
            {
                shield -= amount;
                if (shield < 0)
                {
                    amount = Mathf.Abs(shield);
                    shield = 0;
                }
                else
                    amount = 0;
            }

            health -= amount;
            if (health <= 0)
            {
                health = 0;
                isDead = true;
                Die();
            }
        }
    }

    public virtual void TakeDamage(AbilityEffect effect, GameObject originObject)
    {
        if (invincible)
            return;

        if (!isServer)
            CmdTakeDamage(effect, originObject);
        else
        {
            var amount = effect.value;

            if (effect.isPercentage)
                amount = (int)(maxHealth * (amount / 100f));

            if (attackWeaknesses.Contains(effect.attackType))
                amount *= 2;
            if (attackResistances.Contains(effect.attackType))
                amount /= 2;

            if (damageWeaknesses.Contains(effect.damageType))
                amount *= 2;
            if (damageResistances.Contains(effect.damageType))
                amount /= 2;

            if (elementalWeaknesses.Contains(effect.elementalType))
                amount *= 2;
            if (elementalResistances.Contains(effect.elementalType))
                amount /= 2;
            if (elementalImmunities.Contains(effect.elementalType))
                amount = 0;

            if (shield > 0)
            {
                shield -= amount;
                if (shield < 0)
                {
                    amount = Mathf.Abs(shield);
                    shield = 0;
                }
                else
                    amount = 0;
            }

            if(health - amount < 0)
                amount = health;

            health -= amount;
            if (health <= 0)
            {
                health = 0;
                isDead = true;

            }
        }
    }

    public virtual void Die()
    {
        Debug.Log("Entity died");
        isDead = true;
    }

    public virtual void Heal(int amount, bool isPercent)
    {
        if (!isServer)
            CmdHeal(amount, isPercent);
        else
        {
            amount = isPercent ? (int)(maxHealth * (amount / 100f)) : amount;

            if(health + amount > maxHealth)
                amount = maxHealth - health;

            if(amount < 0)
                amount = 0;

            health += amount;

            if (health > maxHealth)
                health = maxHealth;
        }
    }

    public void SetHealth(int newHealth)
    {
        if (!isServer)
            CmdSetHealth(newHealth);
        else
        {
            if(newHealth > maxHealth)
                newHealth = maxHealth;
            if (newHealth < 0)
                newHealth = 0;
        }
            
    }

    public void SetMaxHealth(int newMaxHealth)
    {
        if (!isServer)
            CmdSetMaxHealth(newMaxHealth);
        else
        {
            maxHealth = newMaxHealth;
            if(health > maxHealth)
                health = maxHealth;
        }
    }

    [Command]
    private void CmdTakeDamage(Attack attack, GameObject originObject)
    {
        TakeDamage(attack, originObject);
    }

    [Command]
    private void CmdTakeDamage(AbilityEffect effect, GameObject originObject)
    {
        TakeDamage(effect, originObject);
    }

    [Command]
    private void CmdHeal(int amount, bool isPercentage)
    {
        Heal(amount, isPercentage);
    }

    [Command]
    private void CmdSetHealth(int newHealth)
    {
        SetHealth(newHealth);
    }

    [Command]
    private void CmdSetMaxHealth(int newMaxHealth)
    {
        SetMaxHealth(newMaxHealth);
    }

    // Hooks
    public virtual void OnHealthChanged(int oldValue, int newValue)
    {
        Debug.Log($"Health changed from {oldValue} to {newValue}");
    }
}