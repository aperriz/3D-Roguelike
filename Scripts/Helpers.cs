using System.Collections.Generic;
using UnityEngine;

public class Helpers : MonoBehaviour
{
    public static GameObject FindNearestEnemy(Vector3 origin)
    {
        HashSet<GameObject> enemies = new();

        int range = 5;

        int maxRange = 50;

        while (enemies.Count == 0 && range < maxRange)
        {
            Collider[] hitColliders = Physics.OverlapSphere(origin, range, LayerMask.NameToLayer("Enemies"));
            foreach (var hitCollider in hitColliders)
            {
                enemies.Add(hitCollider.gameObject);
            }

            range += 5;
        }

        GameObject nearestEnemy = null;
        float minDistance = Mathf.Infinity;

        foreach (var enemy in enemies)
        {
            float distance = Vector3.Distance(origin, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;

    }
}
