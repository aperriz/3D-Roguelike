using Mirror;
using Weapons;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System;

public class Entity : NetworkBehaviour, IDamageable, IBuffable
{
    public Action OnDeath;

    [Header("Health Settings")]
    [SyncVar] public int maxHealth = 100;
    [SyncVar(hook = nameof(OnHealthChanged))] public int health = 100;
    [SyncVar] public int shield = 0;
    public bool invincible = false;
    [SyncVar] public bool isDead = false;
    [SyncVar(hook = nameof(OnArmorChanged))] public int armor = 0;
    [SyncVar] public float healthRegen = 0;

    [Header("Weaknesses and Resistances")]
    [SerializeField] private List<AttackType> attackWeaknesses;
    [SerializeField] private List<AttackType> attackResistances;

    [SerializeField] private List<DamageType> damageWeaknesses;
    [SerializeField] private List<DamageType> damageResistances;

    [SerializeField] private List<ElementalType> elementalWeaknesses;
    [SerializeField] private List<ElementalType> elementalResistances;
    [SerializeField] private List<ElementalType> elementalImmunities;

    [Header("From IBuffable")]
    protected readonly SyncList<AbilityEffect> activeBuffs = new();
    protected readonly SyncList<AbilityEffect> activeDebuffs = new();



    [Header("Percent Modifiers (Multiplicative)")]
    [SerializeField][SyncVar][ReadOnly] private StatModifier movementSpeedModifierPercent = 1f;
    [SerializeField][SyncVar][ReadOnly] private StatModifier attackSpeedModifierPercent = 1f;
    [SerializeField][SyncVar][ReadOnly] private StatModifier damageModifierPercent = 1f;
    [SerializeField][SyncVar][ReadOnly] private StatModifier armorModifierPercent = 1f;
    [SerializeField][SyncVar][ReadOnly] private StatModifier shieldModifierPercent = 1f;
    [SerializeField][SyncVar][ReadOnly] private StatModifier maxHealthModifierPercent = 1f;
    [SerializeField][SyncVar][ReadOnly] private StatModifier healDealtModiflierPercent = 1f; // TODO
    [SerializeField][SyncVar][ReadOnly] private StatModifier healRecievedModiflierPercent = 1f;


    [Header("Flat Modifiers (Additive)")]
    [SerializeField][SyncVar][ReadOnly] private StatModifier movementSpeedModifierFlat = 0;
    [SerializeField][SyncVar][ReadOnly] private StatModifier attackSpeedModifierFlat = 0;
    [SerializeField][SyncVar][ReadOnly] private StatModifier damageModifierFlat = 0;
    [SerializeField][SyncVar][ReadOnly] protected StatModifier armorModifierFlat = 0;
    [SerializeField][SyncVar][ReadOnly] private StatModifier shieldModifierFlat = 0;
    [SerializeField][SyncVar][ReadOnly] private StatModifier maxHealthModifierFlat = 0;
    [SerializeField][SyncVar][ReadOnly] private StatModifier healDealtModiflierFlat = 0; // TODO
    [SerializeField][SyncVar][ReadOnly] private StatModifier healRecievedModiflierFlat = 0;
    private Timers timers = new();


    public StatModifier MovementSpeedModifierFlat
    {
        get => movementSpeedModifierFlat;
        private set
        {
            movementSpeedModifierFlat.Value = value;
        }
    }

    public StatModifier AttackSpeedModifierFlat
    {
        get => attackSpeedModifierFlat;
        private set
        {
            attackSpeedModifierFlat.Value = value;
        }
    }

    public StatModifier DamageModifierFlat
    {
        get => damageModifierFlat;
        private set
        {
            damageModifierFlat.Value = value;
        }
    }

    public virtual StatModifier ArmorModifierFlat
    {
        get => armorModifierFlat;
        private set
        {
            armorModifierFlat.Value = value;
        }
    }

    public StatModifier ShieldModifierFlat
    {
        get => shieldModifierFlat;
        private set
        {
            shieldModifierFlat.Value = value;
        }
    }

    public StatModifier MaxHealthModifierFlat
    {
        get => maxHealthModifierFlat;
        private set
        {
            maxHealthModifierFlat.Value = value;
        }
    }

    public StatModifier HealDealtModifierFlat
    {
        get => healDealtModiflierFlat;
        private set
        {
            healDealtModiflierFlat = value;
        }
    }

    public StatModifier HealRecievedModifierFlat
    {
        get => healRecievedModiflierFlat;
        private set
        {
            healRecievedModiflierFlat.Value = value;
        }
    }

    public StatModifier MovementSpeedModifierPercent
    {
        get => movementSpeedModifierPercent;
        private set
        {
            movementSpeedModifierPercent.Value = value;
        }
    }

    public StatModifier AttackSpeedModifierPercent
    {
        get => attackSpeedModifierPercent;
        private set
        {
            attackSpeedModifierPercent.Value = value;
        }
    }

    public StatModifier DamageModifierPercent
    {
        get => damageModifierPercent;
        private set
        {
            damageModifierPercent.Value = value;
        }
    }

    public StatModifier ArmorModifierPercent
    {
        get => armorModifierPercent;
        private set
        {
            armorModifierPercent.Value = value;
        }
    }

    public StatModifier ShieldModifierPercent
    {
        get => shieldModifierPercent;
        private set
        {
            shieldModifierPercent.Value = value;
        }
    }

    public StatModifier MaxHealthModifierPercent
    {
        get => maxHealthModifierPercent;
        private set
        {
            maxHealthModifierPercent.Value = value;
        }
    }

    public StatModifier HealDealtModifierPercent
    {
        get => healDealtModiflierPercent;
        private set
        {
            healDealtModiflierPercent.Value = value;
        }
    }

    public StatModifier HealRecievedModifierPercent
    {
        get => healRecievedModiflierPercent;
        private set
        {
            healRecievedModiflierPercent.Value = value;
        }
    }

    protected virtual void Start()
    {
        if (!isServer)
            return;

        SetHealth(maxHealth);
        activeBuffs.OnAdd += OnBuffAdded;
        activeBuffs.OnRemove += OnBuffRemoved;

        activeDebuffs.OnAdd += OnDebuffAdded;
        activeDebuffs.OnRemove += OnDebuffRemoved;

        timers.OnTimerComplete.AddListener(OnEffectEnd);

        StartCoroutine(HealthRegen());
    }

    /*
     * 
     * 
     * 
     * IDamageable
     * 
     * 
     * 
     */

    public virtual void TakeDamage(Attack attack, GameObject originObject, StatModifier damageMultiplier, StatModifier damageFlatAddition)
    {
        if (invincible)
        {
            Debug.Log("Invincible, but would have taken " + attack.damage + " damage from " + originObject.name);
            return;
        }

        if (!isServer)
            CmdTakeDamage(attack, originObject, damageMultiplier, damageFlatAddition);
        else
        {
            var amount = attack.damage * damageMultiplier.Value + damageFlatAddition.Value;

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

            if (attack.damageType != DamageType.True)
                amount -= armor * armorModifierPercent + armorModifierFlat;

            if (amount <= 0)
                amount = 1;

            if (shield > 0)
            {
                shield -= Mathf.CeilToInt(amount);
                if (shield < 0)
                {
                    amount = Mathf.Abs(shield);
                    shield = 0;
                }
                else
                    amount = 0;
            }

            health -= Mathf.CeilToInt(amount);
        }
    }

    public virtual void TakeDamage(AbilityEffect effect, GameObject originObject, StatModifier damageMultiplier, StatModifier damageFlatAddition)
    {
        if (invincible)
            return;

        if (!isServer)
            CmdTakeDamage(effect, originObject, damageMultiplier, damageFlatAddition);
        else
        {
            var amount = effect.value * damageMultiplier + damageFlatAddition;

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

            if (effect.damageType != DamageType.True)
                amount -= armor * armorModifierPercent + armorModifierFlat;

            if (amount <= 0)
                amount = 1;

            amount = Mathf.FloorToInt((amount * damageMultiplier + damageFlatAddition) * damageModifierPercent + damageModifierFlat);

            if (shield > 0)
            {
                shield -= Mathf.CeilToInt(amount);
                if (shield < 0)
                {
                    amount = Mathf.Abs(shield);
                    shield = 0;
                }
                else
                    amount = 0;
            }

            if (health - amount < 0)
                amount = health;

            health -= Mathf.CeilToInt(amount);
        }
    }

    public virtual void Die()
    {
        isDead = true;
        SetMaxHealth(0);
        OnDeath?.Invoke();
        Debug.Log("Entity died");
    }

    public virtual void Heal(int amount, bool isPercent, StatModifier healMultiplier, StatModifier healFlatAddition)
    {
        if (!isServer)
            CmdHeal(amount, isPercent, healMultiplier, healFlatAddition);
        else
        {
            amount = isPercent ? (int)(maxHealth * (amount / 100f)) : amount;
            amount = Mathf.CeilToInt((amount * healMultiplier + healFlatAddition) * healRecievedModiflierPercent + healRecievedModiflierFlat);

            if (health + amount > maxHealth)
                amount = maxHealth - health;

            if (amount < 0)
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
            health = Mathf.Clamp(newHealth, 0, maxHealth);
            if (health <= 0)
            {
                health = 0;
                isDead = true;
                Die();
            }
        }
    }

    public void SetMaxHealth(int newMaxHealth)
    {
        if (!isServer)
        {
            CmdSetMaxHealth(newMaxHealth);
            return;
        }

        Debug.Log($"Setting max health to {newMaxHealth}");

        if (newMaxHealth != 0)
            health += newMaxHealth - maxHealth;

        maxHealth = newMaxHealth;
        Debug.Log($"Max health set to {maxHealth}");
    }

    public void SetShield(int newShield)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSetShield(newShield);
            return;
        }

        shield = newShield;
    }

    public void AddShield(int amount)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdAddShield(amount);
            return;
        }

        shield += Mathf.CeilToInt(amount * shieldModifierPercent + ShieldModifierFlat);
    }

    public virtual void Revive()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdRevive();
            return;
        }

        isDead = false;
        health = (int)maxHealth / 2;
        shield = 0;
        ResetMultipliers();
        SetMaxHealth(maxHealth);
        // TODO
    }

    protected void ResetMultipliers()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdResetMultipliers();
            return;
        }

        foreach (var buff in activeBuffs)
        {
            RemoveBuff(buff);
        }

        foreach (var debuff in activeDebuffs)
        {
            RemoveDebuff(debuff);
        }
    }

    /*
     * 
     * 
     * 
     * IBuffable
     * 
     * 
     * 
     */

    public void AddBuff(AbilityEffect buff)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdAddBuff(buff);
            return;
        }

        if (activeBuffs.Contains(buff))
        {
            ResetTimer(buff);
            return;
        }

        Debug.Log($"Adding buff: {buff}");
        activeBuffs.Add(buff);
    }

    public void AddDebuff(AbilityEffect debuff)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdAddDebuff(debuff);
            return;
        }

        if (activeDebuffs.Contains(debuff))
        {
            ResetTimer(debuff);
            return;
        }

        Debug.Log($"Adding debuff: {debuff}");
        activeDebuffs.Add(debuff);
    }

    public void RemoveBuff(AbilityEffect buff)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdRemoveBuff(buff);
            return;
        }

        timers.Remove(buff);
        Debug.Log($"Removing buff: {buff}");
        activeBuffs.Remove(buff);
    }

    public void RemoveDebuff(AbilityEffect debuff)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdRemoveDebuff(debuff);
            return;
        }
        timers.Remove(debuff);
        Debug.Log($"Removing debuff: {debuff}");
        activeDebuffs.Remove(debuff);
    }

    private void ResetTimer(AbilityEffect buff)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdResetTimer(buff);
            return;
        }
        Debug.Log($"Resetting timer for buff: {buff}");
        timers[buff] = buff.duration;
        Debug.Log($"Timer for {buff.effectName}: {timers[buff]}");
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
    private void CmdTakeDamage(Attack attack, GameObject originObject, StatModifier damageMultiplier, StatModifier damageFlatAddition)
    {
        TakeDamage(attack, originObject, damageMultiplier, damageFlatAddition);
    }

    [Command(requiresAuthority = false)]
    private void CmdTakeDamage(AbilityEffect effect, GameObject originObject, StatModifier damageMultiplier, StatModifier damageFlatAddition)
    {
        TakeDamage(effect, originObject, damageMultiplier, damageFlatAddition);
    }

    [Command(requiresAuthority = false)]
    private void CmdHeal(int amount, bool isPercentage, StatModifier healMultiplier, StatModifier healFlatAddition)
    {
        Heal(amount, isPercentage, healMultiplier, healFlatAddition);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetHealth(int newHealth)
    {
        SetHealth(newHealth);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetMaxHealth(int newMaxHealth)
    {
        Debug.Log($"CmdSetMaxHealth: {newMaxHealth}");
        SetMaxHealth(newMaxHealth);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetShield(int newShield)
    {
        SetShield(newShield);
    }
    [Command(requiresAuthority = false)]
    private void CmdAddShield(int amount)
    {
        AddShield(amount);
    }

    [Command(requiresAuthority = false)]
    protected virtual void CmdRevive()
    {
        Revive();
    }

    [Command(requiresAuthority = false)]
    private void CmdResetMultipliers()
    {
        ResetMultipliers();
    }

    [Command(requiresAuthority = false)]
    private void CmdRemoveBuff(AbilityEffect buff)
    {
        RemoveBuff(buff);
    }

    [Command(requiresAuthority = false)]
    private void CmdRemoveDebuff(AbilityEffect debuff)
    {
        RemoveDebuff(debuff);
    }

    [Command(requiresAuthority = false)]
    private void CmdAddBuff(AbilityEffect buff)
    {
        AddBuff(buff);
    }

    [Command(requiresAuthority = false)]
    private void CmdAddDebuff(AbilityEffect debuff)
    {
        AddDebuff(debuff);
    }

    [Command(requiresAuthority = false)]
    private void CmdOnBuffAdded(int index)
    {
        OnBuffAdded(index);
    }

    [Command(requiresAuthority = false)]
    private void CmdOnBuffRemoved(int index, AbilityEffect buff)
    {
        OnBuffRemoved(index, buff);
    }

    [Command(requiresAuthority = false)]
    private void CmdOnDebuffAdded(int index)
    {
        Debug.Log($"CmdOnDebuffAdded: {index}");
        OnDebuffAdded(index);
    }

    [Command(requiresAuthority = false)]
    private void CmdOnDebuffRemoved(int index, AbilityEffect debuff)
    {
        OnDebuffRemoved(index, debuff);
    }

    [Command(requiresAuthority = false)]
    private void CmdResetTimer(AbilityEffect buff)
    {
        ResetTimer(buff);
    }

    /*
     * 
     * 
     * 
     * Hooks
     * 
     * 
     * 
     */

    public virtual void OnHealthChanged(int oldValue, int newValue)
    {
        //Debug.Log($"Health changed from {oldValue} to {newValue}");
        if (newValue <= 0)
        {
            isDead = true;
            Die();
        }
    }

    public virtual void OnArmorChanged(int oldArmor, int newArmor)
    {
        Debug.Log($"Armor changed from {oldArmor} to {newArmor}");
    }

    public void OnBuffAdded(int index)
    {
        if (!isServer && isLocalPlayer)
        {
            Debug.Log($"Buff added: {activeBuffs.ElementAt(index)}");
            CmdOnBuffAdded(index);
            return;
        }

        Debug.Log($"Buff added: {activeBuffs.ElementAt(index)}");
        var buff = activeBuffs.ElementAt(index);

        switch (buff.buffStatType)
        {
            case AbilityEffect.BuffStatType.MovementSpeed:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                {
                    MovementSpeedModifierFlat.Value += buff.value;
                }
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    MovementSpeedModifierPercent.Value *= buff.value;
                }
                break;

            case AbilityEffect.BuffStatType.AttackSpeed:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                {
                    AttackSpeedModifierFlat.Value += buff.value;
                }
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    AttackSpeedModifierPercent.Value *= buff.value;
                }
                break;

            case AbilityEffect.BuffStatType.Damage:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                {
                    DamageModifierFlat.Value += buff.value;
                }
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    DamageModifierPercent.Value *= buff.value;
                }
                break;

            case AbilityEffect.BuffStatType.Armor:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                {
                    ArmorModifierFlat.Value += buff.value;
                    Debug.Log("ArmorModifierFlat getter triggered. Current Value: " + ArmorModifierFlat.Value);
                }
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    ArmorModifierPercent.Value *= buff.value;
                }
                break;

            case AbilityEffect.BuffStatType.Shield:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                {
                    ShieldModifierFlat.Value += buff.value;
                }
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    ShieldModifierPercent.Value *= buff.value;
                }
                break;

            case AbilityEffect.BuffStatType.MaxHealth:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                {
                    MaxHealthModifierFlat.Value += buff.value;
                }
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    maxHealthModifierPercent.Value *= buff.value;
                }
                break;

            case AbilityEffect.BuffStatType.Invincibility:
                invincible = true;
                break;

            default:
                Debug.LogError($"Buff type {buff.buffStatType} not handled in OnBuffAdded");
                break;
        }

        if (!buff.isPermanent)
            timers.Add(buff, buff.duration);
    }

    public void OnBuffRemoved(int index, AbilityEffect buff)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdOnBuffRemoved(index, buff);
            return;
        }

        Debug.Log($"Buff removed: {buff}");

        switch (buff.buffStatType)
        {
            case AbilityEffect.BuffStatType.MaxHealth:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                    MaxHealthModifierFlat.Value -= buff.value;
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                    MaxHealthModifierPercent.Value /= buff.value;
                break;

            case AbilityEffect.BuffStatType.MovementSpeed:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                    MovementSpeedModifierFlat.Value -= buff.value;
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                    MovementSpeedModifierPercent.Value /= buff.value;
                break;

            case AbilityEffect.BuffStatType.AttackSpeed:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                    AttackSpeedModifierFlat.Value -= buff.value;
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                    AttackSpeedModifierPercent.Value /= buff.value;
                break;

            case AbilityEffect.BuffStatType.Damage:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                    DamageModifierFlat.Value -= buff.value;
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                    DamageModifierPercent.Value /= buff.value;
                break;

            case AbilityEffect.BuffStatType.Armor:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                {
                    ArmorModifierFlat.Value -= buff.value;
                    Debug.Log("ArmorModifierFlat getter triggered. Current Value: " + ArmorModifierFlat.Value);
                }
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                    ArmorModifierPercent.Value /= buff.value;
                break;

            case AbilityEffect.BuffStatType.Shield:
                if (buff.buffType == AbilityEffect.BuffType.Flat)
                    ShieldModifierFlat.Value -= buff.value;
                else if (buff.buffType == AbilityEffect.BuffType.Percentage)
                    ShieldModifierPercent.Value /= buff.value;
                break;

            case AbilityEffect.BuffStatType.Invincibility:
                invincible = false;
                break;

            default:
                Debug.LogError($"Buff type {buff.buffStatType} not handled in OnBuffRemoved");
                break;
        }
    }

    public void OnDebuffAdded(int index)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdOnDebuffAdded(index);
            return;
        }
        else if (!isServer)
        {
            Debug.LogError($"OnDebuffAdded called on non-server non-local player: {index}");
        }

        Debug.Log($"On Debuff added: {activeDebuffs.ElementAt(index)}");

        var debuff = activeDebuffs.ElementAt(index);

        switch (debuff.buffStatType)
        {
            case AbilityEffect.BuffStatType.MovementSpeed:
                Debug.Log($"Speed debuff applied");
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    MovementSpeedModifierFlat.Value -= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    MovementSpeedModifierPercent.Value *= Mathf.Clamp(Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue), 0.01f, 100);
                }
                else
                    Debug.LogError($"Debuff type {debuff.buffType} not handled in OnDebuffAdded");
                break;

            case AbilityEffect.BuffStatType.AttackSpeed:
                Debug.Log($"Attack speed debuff applied");
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    AttackSpeedModifierFlat.Value -= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                    AttackSpeedModifierPercent.Value *= Mathf.Clamp(Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue), 0.01f, 100);
                else
                    Debug.LogError($"Debuff type {debuff.buffType} not handled in OnDebuffAdded");
                break;

            case AbilityEffect.BuffStatType.Damage:
                Debug.Log($"Damage debuff applied");
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    DamageModifierFlat.Value -= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                    DamageModifierPercent.Value *= Mathf.Clamp(Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue), 0.01f, 100);
                else
                    Debug.LogError($"Debuff type {debuff.buffType} not handled in OnDebuffAdded");
                break;

            case AbilityEffect.BuffStatType.Armor:
                Debug.Log($"Armor debuff applied");
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                {
                    ArmorModifierFlat.Value -= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                    Debug.Log("ArmorModifierFlat getter triggered. Current Value: " + ArmorModifierFlat.Value);
                }
                    
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                    ArmorModifierPercent.Value *= Mathf.Clamp(Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue), 0.01f, 100);
                else
                    Debug.LogError($"Debuff type {debuff.buffType} not handled in OnDebuffAdded");
                break;

            case AbilityEffect.BuffStatType.Shield:
                Debug.Log($"Shield debuff applied");
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    ShieldModifierFlat.Value -= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                    ShieldModifierPercent.Value *= Mathf.Clamp(Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue), 0.01f, 100);
                else
                    Debug.LogError($"Debuff type {debuff.buffType} not handled in OnDebuffAdded");
                break;

            case AbilityEffect.BuffStatType.MaxHealth:
                Debug.Log($"Max health debuff applied");
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    MaxHealthModifierFlat.Value -= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                    MaxHealthModifierPercent.Value *= Mathf.Clamp(Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue), 0.01f, 100);
                else
                    Debug.LogError($"Debuff type {debuff.buffType} not handled in OnDebuffAdded");
                break;

            default:
                Debug.LogError($"Debuff type {debuff.buffStatType} not handled in OnDebuffAdded");
                break;
        }

        if (!debuff.isPermanent)
            timers.Add(debuff, debuff.duration);
    }

    public StatModifier GetDamageModifierPercent()
    {
        return damageModifierPercent;
    }

    public void OnDebuffRemoved(int index, AbilityEffect debuff)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdOnDebuffRemoved(index, debuff);
            return;
        }

        //Debug.Log($"Debuff removed: {debuff}");

        switch (debuff.buffStatType)
        {
            case AbilityEffect.BuffStatType.MaxHealth:
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    MaxHealthModifierFlat.Value += (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    if (MaxHealthModifierPercent.Value == 0f)
                        MaxHealthModifierPercent.Value = 0.01f;
                    MaxHealthModifierPercent.Value /= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                }
                break;

            case AbilityEffect.BuffStatType.MovementSpeed:
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    MovementSpeedModifierFlat.Value += (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    if (MovementSpeedModifierPercent.Value == 0f)
                        MovementSpeedModifierPercent.Value = 0.01f;
                    MovementSpeedModifierPercent.Value /= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                }
                break;

            case AbilityEffect.BuffStatType.AttackSpeed:
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    AttackSpeedModifierFlat.Value += (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    if (AttackSpeedModifierPercent.Value == 0f)
                        AttackSpeedModifierPercent.Value = 0.01f;
                    AttackSpeedModifierPercent.Value /= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                }
                break;

            case AbilityEffect.BuffStatType.Damage:
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    DamageModifierFlat.Value += (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    if (DamageModifierPercent.Value == 0f)
                        DamageModifierPercent.Value = 0.01f;
                    DamageModifierPercent.Value /= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                }
                break;

            case AbilityEffect.BuffStatType.Armor:
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                {
                    ArmorModifierFlat.Value += (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                    Debug.Log("ArmorModifierFlat getter triggered. Current Value: " + ArmorModifierFlat.Value);
                }
                    
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    if (ArmorModifierPercent.Value == 0f)
                        ArmorModifierPercent.Value = 0.01f;
                    ArmorModifierPercent.Value /= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                }
                break;

            case AbilityEffect.BuffStatType.Shield:
                if (debuff.buffType == AbilityEffect.BuffType.Flat)
                    ShieldModifierFlat.Value += (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                else if (debuff.buffType == AbilityEffect.BuffType.Percentage)
                {
                    if (ShieldModifierPercent.Value == 0f)
                        ShieldModifierPercent.Value = 0.01f;
                    ShieldModifierPercent.Value /= (Mathf.Clamp(1 - debuff.value, 0.01f, float.MaxValue));
                }
                break;
        }
    }

    private void OnEffectEnd(AbilityEffect effect)
    {
        Debug.Log($"Effect ended: {effect}");
        timers.Remove(effect);

        if (effect.effectType == AbilityEffect.EffectType.Buff)
            RemoveBuff(effect);
        else
            RemoveDebuff(effect);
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

    protected void Update()
    {
        // Make a temporary list of keys
        var keys = timers.Keys;

        foreach (var key in keys)
        {
            timers[key] -= Time.deltaTime;
        }

        
    }

    private IEnumerator HealthRegen()
    {
        while (true && !isDead)
        {
            if(health >= maxHealth)
            {
                yield return new WaitForSecondsRealtime(.5f);
                continue;
            }
            health += Mathf.CeilToInt(healthRegen);
            yield return new WaitForSecondsRealtime(.5f);
        }
    }
}