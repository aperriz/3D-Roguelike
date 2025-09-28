using UnityEngine;
using Player;
using System;

[Serializable]
[CreateAssetMenu(fileName = "Player Melee Weapon", menuName = "Scriptable Objects/Weapons/Player Melee Weapon")]
public class PlayerWeapon : Weapon
{

    public PlayerEnums.PlayerClassEnum[] classes;

}