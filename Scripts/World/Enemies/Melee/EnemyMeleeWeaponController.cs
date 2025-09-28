using System.Collections.Generic;
using UnityEngine;
using EnemyHelpers;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using System.Collections;

//[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(MeshCollider))]
public class EnemyMeleeWeaponController : MonoBehaviour
{

    //private Rigidbody rb;
    private LayerMask defaultLayerMask;
    private MeshCollider meshCollider;
    [SerializeField] private Attack stats;

    private List<Collider> hitColliders = new();

    public EnemyAnimationSettings attackAnimSettings;
    public EnemyAnimationSettings hitAnimSettings;
    public EnemyAnimationSettings idleAnimSettings;
    public EnemyAnimationSettings deathAnimSettings;


    private void Start()
    {
        defaultLayerMask = LayerMask.GetMask("Enemies");
     
        //rb = GetComponent<Rigidbody>();

        //rb.useGravity = false;
        //rb.constraints = RigidbodyConstraints.FreezeAll;
        //rb.mass = 0f;
        //rb.excludeLayers = defaultLayerMask;

        meshCollider = GetComponent<MeshCollider>();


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
                hitColliders.Add(other);
                hitColliders.AddRange(other.GetComponentsInChildren<Collider>());
                player.TakeDamage(stats, gameObject);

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
        Attack newStats = stats;
        stats.damage = Mathf.RoundToInt(stats.damage * 2);
    }

}
