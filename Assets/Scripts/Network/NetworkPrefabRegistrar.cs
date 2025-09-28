using UnityEngine;
using Mirror;
using System.Collections.Generic;

public static class NetworkPrefabRegistrar
{
    private static bool initialized = false;
    private static readonly HashSet<GameObject> registeredPrefabs = new();

    public static void RegisterPrefab(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogWarning("[NetworkPrefabRegistrar] Tried to register a null prefab.");
            return;
        }

        if (!prefab.TryGetComponent<NetworkIdentity>(out var _))
        {
            Debug.LogError($"[NetworkPrefabRegistrar] Prefab {prefab.name} does not have a NetworkIdentity component!");
            return;
        }

        if (registeredPrefabs.Contains(prefab))
        {
            // Already registered
            return;
        }

        if (!NetworkClient.prefabs.ContainsValue(prefab))
        {
            NetworkClient.RegisterPrefab(prefab);
            Debug.Log($"[NetworkPrefabRegistrar] Auto-registered prefab: {prefab.name}");
        }

        registeredPrefabs.Add(prefab);
    }

    public static void Initialize()
    {
        if (initialized) return;
        initialized = true;

        Debug.Log("[NetworkPrefabRegistrar] Initialized.");
    }
}
