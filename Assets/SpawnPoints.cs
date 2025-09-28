using System.Collections.Generic;
using UnityEngine;

public class SpawnPoints : MonoBehaviour
{
    public List<Transform> spawnPoints;

    private void OnEnable()
    {
        spawnPoints = new List<Transform>();
        foreach (Transform child in transform)
        {
            spawnPoints.Add(child);
        }
        Debug.Log($"Spawn points initialized: {spawnPoints.Count} found.");
    }

    public void MovePlayersToSpawns()
    {
        if (GameManager.instance.level != 1)
        {
            foreach (var player in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            {
                if (player.hasCharacter)
                {
                    Transform t = GetSpawnPoint();
                    player.MovePlayer(t);
                    Debug.Log($"Player {player.name} moved to spawn point {t.name}");
                }
            }
        }
    }

    public Transform GetSpawnPoint()
    {
        if (spawnPoints.Count == 0)
        {
            Debug.LogWarning("No spawn points available!");
            return null;
        }

        Transform point = spawnPoints[0];
        Debug.Log($"Spawn point selected: {point.name} {point.position}");
        spawnPoints.RemoveAt(0);

        return point;
    }
}
