using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Passive Ability", menuName = "Scriptable Objects/Abilities/Passive Ability")]
public class PassiveAbility : ScriptableObject
{
    public string abilityName;

    public bool targetSelf;
    public bool targetAlly;
    public bool targetEnemy;

    public float cooldown;
    public AbilityEffect[] effects;
    public string abilityDescription;
    public float tickRate = 0.25f;

    public float lifetime = 5f;

    public string abilityPrefabPath = "Player/Abilities/";

    public GameObject GetAbilityPrefab()
    {
        return Resources.Load<GameObject>(abilityPrefabPath);
    }

    public GameObject ApplyEffects(GameObject target, GameObject origin, bool hasPrefab = true)
    {
        if(target == null)
        {
            Debug.LogError("Target is null");
            return null;
        }
        if (origin == null)
        {
            Debug.LogError("Origin is null");
            return null;
        }

        if (hasPrefab)
        {
            if (GetAbilityPrefab() != null)
            {
                GameObject abilityObject = Instantiate(GetAbilityPrefab(), target.transform.position, Quaternion.identity);
                abilityObject.transform.SetParent(target.transform);
                abilityObject.transform.localPosition = Vector3.zero;
                abilityObject.transform.localRotation = Quaternion.identity;
                foreach (AbilityEffect effect in effects)
                    effect.ApplyEffect(target, origin);
                return abilityObject;
            }
            else
            {
                Debug.LogError("Ability prefab not found at path: " + abilityPrefabPath);
            }
        }
        else
        {
            Debug.Log("No prefab found for ability: " + abilityName);
            Debug.Log("Applying effects directly to target: " + target.name);
            foreach (AbilityEffect effect in effects)
                effect.ApplyEffect(target, origin);
        }


        return null;
    }
}
