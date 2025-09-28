using System.Collections.Generic;
using UnityEngine;
using EnemyHelpers;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using System.Collections;
using UnityEngine.AddressableAssets;
using System.Linq;

//[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(MeshCollider))]
public class EnemyMeleeWeaponController : MonoBehaviour
{

    //private Rigidbody rb;
    private LayerMask defaultLayerMask;
    private MeshCollider meshCollider;
    [SerializeField] private Attack stats;
    public Enemy enemy;
    private Attack currentStats;

    private List<Collider> hitColliders = new();

    [Header("Weapon Settings")]
    [Range(0, 28)] public int weaponID = 7;
    public EnemyAnimationSettings attackAnimSettings;
    public EnemyAnimationSettings hitAnimSettings;
    public EnemyAnimationSettings idleAnimSettings;
    public EnemyAnimationSettings deathAnimSettings;

    AudioClip[] impactSounds;

    private void Awake()
    {
        impactSounds = Addressables.LoadAssetsAsync<AudioClip>("HitSounds", null).WaitForCompletion().ToArray();
    }

    private void Start()
    {
        enemy = GetComponentInParent<Enemy>();
        defaultLayerMask = LayerMask.GetMask("Enemy");
        currentStats = stats;

        //rb = GetComponent<Rigidbody>();

        //rb.useGravity = false;
        //rb.constraints = RigidbodyConstraints.FreezeAll;
        //rb.mass = 0f;
        //rb.excludeLayers = defaultLayerMask;

        meshCollider = GetComponent<MeshCollider>();
        if (meshCollider == null)
        {
            meshCollider = GetComponentInChildren<MeshCollider>();
        }
        if (meshCollider == null)
        {
            Debug.LogError("No MeshCollider found on this GameObject or its children.");
            return;
        }


        ToggleComponents(false);
    }

    public void ToggleComponents(bool enabled)
    {
        meshCollider.enabled = enabled;
        Physics.SyncTransforms();
    }

    private void OnTriggerEnter(Collider other)
    {   
        //Debug.LogFormat("Trigger Entered: {0}", other.gameObject.name);
        if (other.gameObject.tag == "Player" || other.gameObject.tag == "Ally")
        {
            if (other.gameObject.TryGetComponent(out PlayerEntity player) && !hitColliders.Contains(other))
            {
                AudioSource.PlayClipAtPoint(impactSounds[Random.Range(0, impactSounds.Length)], transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
                hitColliders.Add(other);
                hitColliders.AddRange(other.GetComponentsInChildren<Collider>());
                player.TakeDamage(currentStats, gameObject, enemy.DamageModifierPercent, enemy.DamageModifierFlat);

                Debug.LogFormat("Dealing {0} damage to {1}", stats.damage, other.gameObject.name);
            }
        }

    }

    public void ResetAttack()
    {
        ToggleComponents(false);
        hitColliders.Clear();
    }

    public void Attack()
    {
        ToggleComponents(true);
    }

    public void MakeBossWeapon()
    {
        currentStats.damage = Mathf.RoundToInt(currentStats.damage * 2);
    }

}
