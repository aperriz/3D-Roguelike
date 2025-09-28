using Mirror;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(EnemyVision))]
[RequireComponent(typeof(EnemyAIController))]
[RequireComponent(typeof(EnemyAnimationController))]
public class EnemyController : NetworkBehaviour
{
    [Header("Components")]
    private Enemy enemy;
    [SerializeField] private Transform weaponSpawnPoint;

    [Header("Other References")]
    [SerializeField] private GameObject weaponObject;
    [SerializeField] private List<GameObject> possibleWeapons;

    [Range(0, 28)] public int weaponID = 7;

    private void Start()
    {
        enemy = GetComponent<Enemy>();
        enemy.enemyAnimationController = GetComponent<EnemyAnimationController>();
        enemy.enemyVision = GetComponent<EnemyVision>();
        enemy.enemyAIController = GetComponent<EnemyAIController>();

        enemy.enemyAnimationController.weaponID = weaponID;

        if (enemy.enemyType == Enemy.EnemyType.Melee)
        {
            enemy.enemyMeleeController = GetComponent<EnemyMeleeController>();
        }

        SpawnWeapon();
    }

    private void SpawnWeapon()
    {
        weaponObject = Instantiate(possibleWeapons[Random.Range(0, possibleWeapons.Count)], weaponSpawnPoint.position, Quaternion.identity, weaponSpawnPoint);
        weaponObject.transform.localPosition = Vector3.zero;
        weaponObject.transform.localRotation = new Quaternion(0,0,0,0);

        if(enemy.enemyType == Enemy.EnemyType.Melee)
            enemy.enemyMeleeController.enemyMeleeWeaponController = weaponObject.GetComponent<EnemyMeleeWeaponController>();
        else if (enemy.enemyType == Enemy.EnemyType.Ranged)
            enemy.enemyRangedController.weaponGameObject = weaponObject;

        enemy.attackAnimSettings = weaponObject.GetComponent<EnemyMeleeWeaponController>().attackAnimSettings;
        enemy.hitAnimSettings = weaponObject.GetComponent<EnemyMeleeWeaponController>().hitAnimSettings;
        enemy.idleAnimSettings = weaponObject.GetComponent<EnemyMeleeWeaponController>().idleAnimSettings;
        enemy.deathAnimSettings = weaponObject.GetComponent<EnemyMeleeWeaponController>().deathAnimSettings;

        NetworkServer.Spawn(weaponObject);

        enemy.enemyAnimationController.PlayIdle();
    }

    /*
     * 
     * 
     * Commands
     * 
     * 
     * 
     */
}
