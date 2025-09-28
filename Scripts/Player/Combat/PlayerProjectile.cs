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

    // Homing projectile variables
    [SyncVar] Vector3 targetLocation;
    [SyncVar] bool targetSet = false;
    [SyncVar] GameObject target;

    [SerializeField] private GameObject impactParticle;
    public GameObject playerObject;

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
        if(collision.gameObject.CompareTag("Player"))
            return;

        GameObject impactP = Instantiate(impactParticle, transform.position, Quaternion.FromToRotation(Vector3.up, collision.transform.position));
        impactP.GetComponent<ImpactController>().DestroyAfterTime(5f);


        if (!isServer)
        {
            DestroyProjectile();
            return;
        }

        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Player Damageable"))
        {
            collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageTarget);

            if (damageTarget != null)
                damageTarget.TakeDamage(stats, playerObject);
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

        yield return new WaitForSeconds(stats.projectileLifetime);
        DestroyProjectile();
    }

    //[Command(requiresAuthority = false)]
    private void HandleMovement()
    {
        if (!isServer)
            return;

        if (stats.homingProjectile)
        {

            AquireTarget();

            if (target != null)
            {
                targetLocation = Helpers.FindNearestEnemy(transform.position).transform.position;

                // Interpolate rotation towards target
                Vector3 direction = targetLocation - transform.position;
                Quaternion toRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, 0.1f);
            }
            else if (targetLocation != null)
            {
                Vector3 direction = targetLocation - transform.position;
                Quaternion toRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, 0.1f);
            }

        }

        transform.position += (stats.projectileSpeed * Time.deltaTime * transform.forward);
    }

    [Command(requiresAuthority = false)]
    private void DestroyProjectile()
    {
        NetworkServer.Destroy(gameObject);
    }
}
