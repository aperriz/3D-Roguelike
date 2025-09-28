using Mirror;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(EnemyVision))]
[RequireComponent(typeof(EnemyAIController))]
[RequireComponent(typeof(EnemyAnimationController))]
[DisallowMultipleComponent]
public class EnemyController : NetworkBehaviour
{
    [Header("Components")]
    private Enemy enemy;
    [SerializeField] private Transform weaponSpawnPoint;

    [Header("Other References")]
    [SerializeField] private GameObject weaponObject;
    [SerializeField] private List<GameObject> possibleWeapons;


    private void Start()
    {
        enemy = GetComponent<Enemy>();
        enemy.enemyAnimationController = GetComponent<EnemyAnimationController>();
        enemy.enemyVision = GetComponent<EnemyVision>();
        enemy.enemyAIController = GetComponent<EnemyAIController>();

        if (enemy.enemyType == Enemy.EnemyType.Melee)
        {
            enemy.enemyMeleeController = GetComponent<EnemyMeleeController>();
        }
        else if (enemy.enemyType == Enemy.EnemyType.Ranged)
        {
            enemy.enemyRangedController = GetComponent<EnemyRangedController>();
        }

        SpawnWeapon();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }
    private void SpawnWeapon()
    {
        if (possibleWeapons.Count == 0 || possibleWeapons == null)
            return;

        weaponObject = Instantiate(possibleWeapons[Random.Range(0, possibleWeapons.Count)], weaponSpawnPoint.position, Quaternion.identity);
        weaponObject.layer = LayerMask.NameToLayer("Enemy");
        weaponObject.transform.SetParent(weaponSpawnPoint);
        weaponObject.transform.localPosition = Vector3.zero;
        weaponObject.transform.localRotation = new Quaternion(0, 0, 0, 0);

        if (enemy.enemyType == Enemy.EnemyType.Melee)
        {
            enemy.enemyMeleeController.enemyMeleeWeaponController = weaponObject.GetComponent<EnemyMeleeWeaponController>();
            enemy.attackAnimSettings = enemy.enemyMeleeController.enemyMeleeWeaponController.attackAnimSettings;
            enemy.hitAnimSettings = enemy.enemyMeleeController.enemyMeleeWeaponController.hitAnimSettings;
            enemy.idleAnimSettings = enemy.enemyMeleeController.enemyMeleeWeaponController.idleAnimSettings;
            enemy.deathAnimSettings = enemy.enemyMeleeController.enemyMeleeWeaponController.deathAnimSettings;
            enemy.enemyAnimationController.weaponID = enemy.enemyMeleeController.enemyMeleeWeaponController.weaponID;
        }
        else if (enemy.enemyType == Enemy.EnemyType.Ranged)
        {
            enemy.enemyRangedController.weaponGameObject = weaponObject;
        }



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
