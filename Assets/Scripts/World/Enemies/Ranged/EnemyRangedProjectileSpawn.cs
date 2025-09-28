using UnityEngine;
using EnemyHelpers;

public class EnemyRangedProjectileSpawn : MonoBehaviour
{
    public Transform projectileSpawnPoint;


    [Header("Animation Settings")]
    [Range(0, 28)] public int weaponID = 7;
    [SerializeField] public EnemyAnimationSettings attackAnimSettings;
    [SerializeField] public EnemyAnimationSettings hitAnimSettings;
    [SerializeField] public EnemyAnimationSettings idleAnimSettings;
    [SerializeField] public EnemyAnimationSettings deathAnimSettings;
}
