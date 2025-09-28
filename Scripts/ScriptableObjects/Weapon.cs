using UnityEngine;
using Player;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : ScriptableObject
{
    [Header("Weapon Details")]
    public string weaponName;
    public string weaponDescription;
    private GameObject weaponPrefab;
    public string weaponPrefabPath = "Weapons/";
    public bool isTwoHanded;

    [Header("Weapon Abilities")]
    public Attack attack;
    public Ability Ability1;
    public Ability Ability2;
    public Ability Ability3;

    //[Header("Melee Settings")]
    //public float weaponDamage;
    //public float weaponKnockback;

    [Header("Default Weapon Animator Settings")]
    public int weaponId;

    [Header("Animator Trigger Settings")]
    public AnimatorTriggerSettings attackTrigger;
    public AnimatorTriggerSettings ability1Trigger;
    public AnimatorTriggerSettings ability2Trigger;
    public AnimatorTriggerSettings ability3Trigger;

    public GameObject GetWeaponPrefab()
    {
        return Resources.Load<GameObject>(weaponPrefabPath);
    }
}
