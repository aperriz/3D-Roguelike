using UnityEngine;
using UnityEditor;
using Player;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : Item
{
    [Header("Weapon Details")]
    public string weaponName;
    public string weaponDescription;
    public string weaponPrefabPath = "Weapons/";
    public bool isTwoHanded;

    [Header("Weapon Abilities")]
    public Attack attack;
    public ActiveAbility activeAbility;

    [Header("Default Weapon Animator Settings")]
    public int weaponId;
    [Range(0.01f, 5f)] public float animationSpeedMultiplier = 1f;

    [Header("Animator Trigger Settings")]
    public AnimatorTriggerSettings attackTrigger;
    public AnimatorTriggerSettings weaponAbilityTrigger;

    public GameObject GetWeaponPrefab()
    {
        var itemPrefab = Resources.Load<GameObject>(weaponPrefabPath);
        return itemPrefab;
    }

    public override Material GetItemMaterial()
    {
        return GetWeaponPrefab().GetComponent<MeshRenderer>().sharedMaterial;
    }

    public override Mesh GetItemMesh()
    {
        return GetWeaponPrefab().GetComponent<MeshFilter>().sharedMesh;
    }
}