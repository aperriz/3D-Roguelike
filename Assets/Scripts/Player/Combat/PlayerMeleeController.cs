using Mirror;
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
    public PlayerEntity player;

    [SerializeField] private AudioClip[] attackSounds, fleshImpactSounds, stoneImpactSounds;

    private void Start()
    {
        gameObject.layer = LayerMask.NameToLayer("Player");

        col = GetComponent<MeshCollider>();
        if (col == null)
        {
            col = GetComponentInChildren<MeshCollider>();
        }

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

        defaultLayerMask = new LayerMask();

        ToggleCollisions(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.LogFormat($"PlayerMeleeController: Collision with {collision.gameObject.name} detected");

        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Ally"))
            return;

        if (affectedColliders.Contains(collision.collider))
            return;

        //Debug.LogFormat($"PlayerMeleeController: Collided with {collision.gameObject.name}");

        affectedColliders.Add(collision.collider);


        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Player Damageable"))
        {
            affectedColliders.AddRange(collision.gameObject.GetComponent<Enemy>().GetColliders());

            Debug.LogFormat("Dealing {0} damage to {1}", stats.damage, collision.gameObject.name);

            collision.gameObject.TryGetComponent(out IDamageable damageTarget);

            if (damageTarget != null)
            {
                damageTarget.TakeDamage(stats, playerObject, player.DamageModifierPercent, player.DamageModifierFlat);
                if (stats.onHit != null)
                {
                    GameObject effect = stats.onHit.ApplyEffects(collision.gameObject, playerObject);
                    if (effect != null)
                    {
                        if (GameManager.instance.levelManager != null)
                        {
                            GameManager.instance.levelManager.SpawnOnServer(effect);
                        }
                        else
                        {
                            Debug.LogError("PlayerMeleeController: No level manager found");
                        }
                    }
                    else
                    {
                        stats.onHit.ApplyEffects(collision.gameObject, playerObject, false);
                        Debug.Log("PlayerMeleeController: No prefab found for onHit");
                    }
                }
                else
                {
                    Debug.Log("PlayerMeleeController: No onHit found");
                }
            }

            AudioSource.PlayClipAtPoint(fleshImpactSounds[Random.Range(0, fleshImpactSounds.Length)], collision.transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);

            //Debug.Log("PlayerMeleeController: Flesh impact sound played");

            return;
        }

        AudioSource.PlayClipAtPoint(stoneImpactSounds[Random.Range(0, stoneImpactSounds.Length)], collision.transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
    }

    public void ResetAttack()
    {
        affectedColliders.Clear();
        ToggleCollisions(false);
        Debug.Log("PlayerMeleeController: Resetting attack");
    }

    public void PlaySwing()
    {
        Debug.Log("PlayerMeleeController: Swinging weapon");
        ToggleCollisions(true);
        PlayAttackSound();
    }

    public void PlayAttackSound()
    {
        if (attackSounds.Length != 0)
        {
            // Play a random swing sound
            int randomIndex = Random.Range(0, attackSounds.Length);
            AudioSource.PlayClipAtPoint(attackSounds[randomIndex], transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
        }
    }

    private void ToggleCollisions(bool value)
    {
        if (!value)
        {
            // Not swinging

            rb.excludeLayers = ~defaultLayerMask;
            col.enabled = false;
        }
        else
        {
            // Swinging

            rb.excludeLayers = LayerMask.GetMask("Player");
            col.enabled = true;
        }
    }
}
