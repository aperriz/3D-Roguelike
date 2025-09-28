using System.Collections.Generic;
using UnityEngine;

public class PlayerMeleeController : MonoBehaviour
{
    public Attack stats;
    [SerializeField] private List<Collider> affectedColliders = new();
    private MeshCollider col;
    private Rigidbody rb;
    LayerMask defaultLayerMask;
    public GameObject playerObject;

    [SerializeField] private AudioClip[] attackSounds, fleshImpactSounds, stoneImpactSounds;

    private void Start()
    {
        gameObject.layer = LayerMask.NameToLayer("Weapon");

        col = GetComponent<MeshCollider>();

        if (!TryGetComponent(out Rigidbody _))
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints.HasFlag(RigidbodyConstraints.FreezeAll);
            rb.mass = 0;
        }
        else
        {
            rb = GetComponent<Rigidbody>();
        }

        defaultLayerMask = rb.excludeLayers;

        ToggleCollisions();
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.LogFormat($"PlayerMeleeController: Collision with {collision.gameObject.name} detected");

        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Ally"))
            return;

        if (affectedColliders.Contains(collision.collider))
            return;

        Debug.LogFormat($"PlayerMeleeController: Collided with {collision.gameObject.name}");

        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Player Damageable"))
        {
            Debug.LogFormat("Dealing {0} damage to {1}", stats.damage, collision.gameObject.name);

            collision.gameObject.TryGetComponent(out IDamageable damageTarget);

            if (damageTarget != null)
                damageTarget.TakeDamage(stats, playerObject);

            affectedColliders.Add(collision.collider);

            AudioSource.PlayClipAtPoint(fleshImpactSounds[Random.Range(0,fleshImpactSounds.Length)], collision.transform.position);

            Debug.Log("PlayerMeleeController: Flesh impact sound played");

            return;
        }

        AudioSource.PlayClipAtPoint(stoneImpactSounds[Random.Range(0, stoneImpactSounds.Length)], collision.transform.position);
    }

    public void ResetAttack()
    {
        affectedColliders.Clear();
        ToggleCollisions();
        Debug.Log("PlayerMeleeController: Resetting attack");
    }

    public void PlaySwing()
    {
        ToggleCollisions();

    }

    public void PlayAttackSound()
    {
        if (attackSounds.Length != 0)
        {
            // Play a random swing sound
            int randomIndex = Random.Range(0, attackSounds.Length);
            AudioSource.PlayClipAtPoint(attackSounds[randomIndex], transform.position);
        }
    }

    private void ToggleCollisions()
    {
        if(rb.excludeLayers == defaultLayerMask)
        {
            // Not swinging

            rb.excludeLayers =~ defaultLayerMask;
            col.enabled = false;
        }
        else
        {
            // Swinging

            rb.excludeLayers = defaultLayerMask;
            col.enabled = true;
        }
    }
}
