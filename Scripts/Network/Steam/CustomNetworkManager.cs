#define DEBUG

using UnityEngine;
using Mirror;
using System.Collections.Generic;

public class CustomNetworkManager : NetworkManager
{
    public static CustomNetworkManager instance;

    [SerializeField] private HashSet<GameObject> prefabsToRegister = new();


    private void OnEnable()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;


        if (!Application.isEditor)
        {
            GameObject[] allPrefabs = Resources.LoadAll<GameObject>("");

            if(allPrefabs == null || allPrefabs.Length == 0)
            {
                Debug.LogError("No prefabs found in Resources folder.");
                return;
            }

            foreach (GameObject prefab in allPrefabs)
            {
                if (prefab != null && prefab.TryGetComponent(out NetworkIdentity nid))
                {
                    prefabsToRegister.Add(prefab);
#if DEBUG
                    Debug.Log($"Prefab {prefab.name} registered");
#endif
                    continue;
                }

#if DEBUG
                Debug.Log($"Prefab {prefab.name} not registered");
#endif
            }

            foreach (GameObject prefab in spawnPrefabs)
            {
                if (prefab != null)
                {
                    prefabsToRegister.Add(prefab);
                }
            }

            foreach (GameObject prefab in prefabsToRegister)
            {
                try
                {
                    NetworkClient.RegisterPrefab(prefab);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Failed to register prefab {prefab.name}: {e.Message}");
                }
            }
        }
    }


}
