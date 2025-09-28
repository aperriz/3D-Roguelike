using UnityEngine;
using System;

[Serializable]
[CreateAssetMenu(fileName = "Ability", menuName = "Scriptable Objects/Abilities/Ability")]
public class Ability : ScriptableObject
{
    public string abilityName;
    
    public bool targetSelf;
    public bool targetAlly;
    public bool targetEnemy;

    public bool aoe;

    public float cooldown;
    public float range;
    public GameObject abilityPrefab;
    public AbilityEffect[] effects;

    private void OnEnable()
    {
        if(abilityPrefab.TryGetComponent(out PlayerAbilityHandler pah))
        {
            pah.abilityObject = this;
        }
    }
}
