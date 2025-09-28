using Mirror;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using Weapons;

[RequireComponent(typeof(NetworkIdentity))]
[RequireComponent(typeof(NetworkTransformReliable))]
public class PlayerProjectile : NetworkBehaviour
{
    [SyncVar] public Attack stats;

    [SyncVar] Vector3 targetLocation;
    [SyncVar] bool targetSet = false;
    [SyncVar] GameObject target;

    [SerializeField] private GameObject impactParticle;
    public GameObject playerObject;
    public PlayerEntity player;
    [SyncVar] private bool collided = false;

    void Start()
    {
        if (stats == null && isServer)
            NetworkServer.Destroy(gameObject);

        StartCoroutine(DestroyAfterLifetime());
    }

    void Update()
    {
        if (isServer)
            HandleMovement();
    }

    //[Command(requiresAuthority = false)]
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Aim Ignore"))
            return;

        if (collision.gameObject.CompareTag("Player"))
            return;

        if (collided)
            return;

        collided = true;

        GameObject impactP = Instantiate(impactParticle, transform.position, Quaternion.FromToRotation(Vector3.up, collision.transform.position));
        impactP.GetComponent<ImpactController>().DestroyAfterTime(5f);


        if (!isServer)
        {
            DestroyProjectile();
            return;
        }

        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Player Damageable"))
        {
            collision.gameObject.TryGetComponent(out IDamageable damageTarget);

            if (damageTarget != null)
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
                }
            }
        }


        DestroyProjectile();

    }

    // Find nearest enemy to target; Only happens once
    void AquireTarget()
    {
        if (!targetSet && targetLocation != null)
        {
            targetSet = true;
            target = Helpers.FindNearestEnemy(transform.position);
        }
        else
        {
            if (target.IsDestroyed())
            {
                target = null;
            }
        }
    }

    //[Command(requiresAuthority = false)]
    private void SetTarget(GameObject newTarget)
    {
        target = newTarget;
        targetSet = true;
    }

    private IEnumerator DestroyAfterLifetime()
    {
        if (!isServer)
            yield break;

        yield return new WaitForSecondsRealtime(stats.projectileLifetime);
        DestroyProjectile();
    }

    //[Command(requiresAuthority = false)]
    private void HandleMovement()
    {
        if (!isServer)
            return;

        //if (stats.homingProjectile)
        //{

        //    AquireTarget();

        //    if (target != null)
        //    {
        //        targetLocation = Helpers.FindNearestEnemy(transform.position).transform.position;

        //        // Interpolate rotation towards target
        //        Vector3 direction = targetLocation - transform.position;
        //        Quaternion toRotation = Quaternion.LookRotation(direction);
        //        transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, 0.1f);
        //    }
        //    else if (targetLocation != null)
        //    {
        //        Vector3 direction = targetLocation - transform.position;
        //        Quaternion toRotation = Quaternion.LookRotation(direction);
        //        transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, 0.1f);
        //    }

        //}

        transform.position += (stats.projectileSpeed * Time.deltaTime * transform.forward);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Aim Ignore"))
            return;

        if (other.gameObject.CompareTag("Player"))
            return;

        if (collided)
            return;

        collided = true;

        GameObject impactP = Instantiate(impactParticle, transform.position, Quaternion.FromToRotation(Vector3.up, other.transform.position));
        impactP.GetComponent<ImpactController>().DestroyAfterTime(5f);


        if (!isServer)
        {
            DestroyProjectile();
            return;
        }

        if (other.gameObject.CompareTag("Enemy") || other.gameObject.CompareTag("Player Damageable"))
        {
            other.gameObject.TryGetComponent(out IDamageable damageTarget);

            if (damageTarget != null)
                damageTarget.TakeDamage(stats, playerObject, player.DamageModifierPercent, player.DamageModifierFlat);

            if (stats.onHit != null)
            {
                GameObject effect = stats.onHit.ApplyEffects(other.gameObject, playerObject);
                if (effect != null)
                {
                    if (GameManager.instance.levelManager != null)
                    {
                        GameManager.instance.levelManager.SpawnOnServer(effect);
                    }
                }
            }
        }


        DestroyProjectile();
    }

    public void SetStats(Attack newStats)
    {
        if (!isServer)
        {
            CmdSetStats(newStats);
            return;
        }

        stats = newStats;
    }

    [Command(requiresAuthority = false)]
    private void DestroyProjectile()
    {
        NetworkServer.Destroy(gameObject);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetStats(Attack newStats)
    {
        stats = newStats;
    }
}
