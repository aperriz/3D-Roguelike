using UnityEngine;
using Mirror;
using Unity.VisualScripting;
using System.Collections;

[RequireComponent(typeof(NetworkIdentity))]
[RequireComponent(typeof(NetworkTransformReliable))]
public class EnemyProjectile : NetworkBehaviour
{
    [SyncVar] public Attack stats;

    [SyncVar] Vector3 targetLocation;
    [SyncVar] bool targetSet = false;
    [SyncVar] GameObject target;
    [SyncVar] bool collided = false;

    [SerializeField] private GameObject impactParticle;
    public GameObject enemyObject;
    public Enemy enemy;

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
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
            return;
        if(collided)
            return;
        collided = true;

        GameObject impactP = Instantiate(impactParticle, transform.position, Quaternion.FromToRotation(Vector3.up, other.transform.position));
        ImpactController impactController = impactP.GetComponent<ImpactController>();

        if (impactController == null)
        {
            impactController = impactP.AddComponent<ImpactController>();
        }
        
        impactController.DestroyAfterTime(5f);


        if (!isServer)
        {
            DestroyProjectile();
            return;
        }

        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Ally"))
        {
            other.gameObject.TryGetComponent(out IDamageable damageTarget);

            damageTarget?.TakeDamage(stats, enemyObject, enemy.DamageModifierPercent, enemy.DamageModifierFlat);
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

    [Command(requiresAuthority = false)]
    private void DestroyProjectile()
    {
        NetworkServer.Destroy(gameObject);
    }
}