using System;
using Unity.Services.Matchmaker.Models;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Potion", menuName = "Scriptable Objects/Potion")]
public class Potion : Item
{
    [SerializeField] public string potionName;
    [SerializeField] public string potionDescription;
    [SerializeField] public Sprite potionIcon;
    [SerializeField] public string potionPrefabName;

    [Header("Potion Effects")]
    [SerializeField] public AbilityEffect[] potionEffects;

    public bool Consume(PlayerEntity player)
    {
        if (potionEffects == null || potionEffects.Length == 0)
        {
            Debug.LogError($"Potion {potionName} has no effects to apply.");
            return false;
        }

        if(player.isDead)
        {
            //Debug.LogError($"Potion {potionName} cannot be consumed by a dead player.");
            return false;
        }

        foreach (var effect in potionEffects)
        {
            if (!effect.TargetIsValid(player.gameObject))
            {
                Debug.LogError($"Potion {potionName} has an invalid target for effect {effect.effectType}.");
                return false;
            }
        }

        foreach (var effect in potionEffects)
        {
            effect.ApplyEffect(player.gameObject, player.gameObject);
        }

        Debug.Log($"Potion {potionName} consumed by {player.gameObject.name}. Effects applied: {string.Join(", ", potionEffects)}");
        return true;
    }

    public override Mesh GetItemMesh()
    {
        return GetItemPrefab().GetComponent<MeshFilter>().sharedMesh;
    }

    public override GameObject GetItemPrefab()
    {
        foreach (var potion in LootManager.potionPrefabs)
        {
            if (potion.name == potionPrefabName)
            {
                return potion;
            }
        }
        return null;
    }
}
