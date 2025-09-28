using UnityEngine;
using System.Collections.Generic;
using Mirror;
using UnityEngine.AddressableAssets;
using Unity.AI.Navigation;
using System.Collections;

public class EnemySpawner : NetworkBehaviour
{
    [SerializeField] List<GameObject> possibleEnemies;

    [SerializeField] private float baseSpawnWeight = 3f;

    public NavMeshSurface navMeshSurface;

    private void Start()
    {
        if(!isServer)
            return;

    }

    public IEnumerator SpawnEnemies(Dictionary<Vector2Int, GameObject> rooms)
    {
        if(!isServer)
            yield break;

        float spawnMultiplier = NetworkServer.connections.Count switch
        {
            1 => 1f,
            2 => 1.5f,
            3 => 2f,
            4 => 2.5f,
            _ => 1f
        };

        yield return new WaitForSecondsRealtime(0.5f);

        if (navMeshSurface != null && !navMeshSurface.isActiveAndEnabled)
        {
            navMeshSurface.BuildNavMesh();
        }
        else
        {
            navMeshSurface = FindFirstObjectByType<NavMeshSurface>();
            if (navMeshSurface != null)
            {
                navMeshSurface.BuildNavMesh();
            }
            else
            {
                Debug.LogError("No NavMeshSurface found in the scene.");
                yield break;
            }
        }

        if (possibleEnemies.Count == 0)
        {
            possibleEnemies = (List<GameObject>)Addressables.LoadAssetsAsync<GameObject>("enemy", null).WaitForCompletion();
        }

        if (rooms == null || rooms.Count == 0)
        {
            Debug.LogError("No rooms available for enemy spawning.");
            yield break;
        }

        if (possibleEnemies == null || possibleEnemies.Count == 0)
        {
            Debug.LogError("No possible enemies available for spawning.");
            yield break;
        }

        foreach (var room in rooms)
        {
            GameObject roomObject = room.Value;
            RoomBehaviour roomBehaviour = roomObject.GetComponent<RoomBehaviour>();

            if (roomBehaviour != null)
            {
                float weight = 0;
                int attempts = 0;

                float maxWeight = roomBehaviour.EnemySpawnWeight * (baseSpawnWeight * (GameManager.instance.level/2 + 1) * spawnMultiplier);

                while (weight < maxWeight && attempts < 20)
                {
                    GameObject enemyobject = possibleEnemies[Random.Range(0, possibleEnemies.Count)];
                    Enemy enemy = enemyobject.GetComponent<Enemy>();

                    if(roomBehaviour.isBossRoom && roomBehaviour.EnemiesInRoom.Count < Mathf.Ceil(NetworkServer.connections.Count / 2f))
                    {
                        weight += enemy.GetSpawnWeight();
                        GameObject enemyInstance = Instantiate(enemyobject, roomObject.transform.position, Quaternion.identity);
                        enemyInstance.GetComponent<Enemy>().room = roomBehaviour;
                        enemyInstance.GetComponent<Enemy>().MakeBoss();
                        NetworkServer.Spawn(enemyInstance, connectionToClient);
                        roomBehaviour.EnemiesInRoom.Add(enemyInstance.GetComponent<Enemy>());
                        attempts = 0;
                        Debug.Log("Boss spawned in room: " + roomObject.name);
                        continue;
                    }

                    if (enemy.GetSpawnWeight() + weight <= maxWeight)
                    {
                        weight += enemy.GetSpawnWeight();
                        GameObject enemyInstance = Instantiate(enemyobject, roomObject.transform.position, Quaternion.identity);
                        enemyInstance.GetComponent<Enemy>().room = roomBehaviour;
                        NetworkServer.Spawn(enemyInstance, connectionToClient);
                        roomBehaviour.EnemiesInRoom.Add(enemyInstance.GetComponent<Enemy>());
                        attempts = 0;
                        continue;
                    }
                    attempts++;
                }
            }
            else
            {
                Debug.LogError("Room object does not have a RoomBehaviour component.");
            }
        }
    }
}
