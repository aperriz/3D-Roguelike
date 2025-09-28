using UnityEngine;
using Player;
using System;

[Serializable]
[CreateAssetMenu(fileName = "Player Melee Weapon", menuName = "Scriptable Objects/Weapons/Player Melee Weapon")]
public class PlayerWeapon : Weapon
{

    public PlayerEnums.PlayerClassEnum[] classes;

    [Header("Customization Settings")]
    [SerializeField] public float verticalOffset = 0f;

    public string[] GetClasses()
    {
        return classes.ToString().Split(',');
    }

    public string GetWeaponType()
    {
        //Substring after last occurance of space
        string[] split = name.Split(" ");
        string weaponType = "";

        for(int i = 2; i < split.Length; i++)
        {
            weaponType += split[i];
            if (i != split.Length - 1)
            {
                weaponType += " ";
            }
        }

        return weaponType;
    }

    public string GetWeaponTier()
    {
        string[] split = name.Split(" ");
        string weaponTier = split[1];
        return weaponTier;
    }
}