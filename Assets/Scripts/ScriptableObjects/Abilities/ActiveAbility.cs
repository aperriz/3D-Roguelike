using UnityEngine;
using System;

[Serializable]
[CreateAssetMenu(fileName = "Active Ability", menuName = "Scriptable Objects/Abilities/Active Ability")]
public class ActiveAbility : ScriptableObject
{
    public string abilityName;
    
    public bool targetSelf;
    public bool targetAlly;
    public bool targetEnemy;

    public float cooldown;
    public float range;
    public AbilityEffect[] effects;
    public string abilityDescription;
    public float tickRate = 0.25f;

    public float lifetime = 5f;

    public string abilityPrefabPath = "Player/Abilities/";

    [Header("Aura Settings")]
    public bool isAura;
    public bool goesOnSelf;
    public bool goesOnAlly;
    public bool goesOnEnemy;

    [Header("AOE Settings")]
    public bool aoe;
    
    public GameObject GetAbilityPrefab()
    {
        return Resources.Load<GameObject>(abilityPrefabPath);
    }
}