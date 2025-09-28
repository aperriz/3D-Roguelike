#define DEBUG

using UnityEngine;
using Mirror;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class CustomNetworkManager : NetworkManager
{
    public static CustomNetworkManager instance;

    [SerializeField] private HashSet<GameObject> prefabsToRegister = new();

    public int level = 0;
    [SerializeField] private GameObject loadingScreenObject;
    

    private void OnEnable()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if(loadingScreenObject == null)
        {
            Debug.LogWarning("Loading screen object not set, trying to find it");
            loadingScreenObject = FindFirstObjectByType<LoadingScreenController>(FindObjectsInactive.Include).gameObject;
            loadingScreenObject.SetActive(false);
        }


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

    public GameObject levelManagerPrefab;

    private GameObject levelManagerInstance;

    public override void OnStartServer()
    {
        base.OnStartServer();

        if (levelManagerInstance == null)
        {
            levelManagerInstance = Instantiate(levelManagerPrefab);
            DontDestroyOnLoad(levelManagerInstance);
            NetworkServer.Spawn(levelManagerInstance);
        }
    }

    public override void OnClientChangeScene(string newSceneName, SceneOperation sceneOperation, bool customHandling)
    {
        base.OnClientChangeScene(newSceneName, sceneOperation, customHandling);
        if (newSceneName == "Main Menu")
        {
            if (levelManagerInstance != null)
            {
                Destroy(levelManagerInstance);
                levelManagerInstance = null;
            }
            level = 0;
        }

        if(loadingScreenObject != null)
        {
            loadingScreenObject.SetActive(true);
            Debug.Log("Loading screen activated");
        }
    }

    public override void OnClientSceneChanged()
    {
        if (loadingScreenObject != null)
        {
            loadingScreenObject.SetActive(false);
            Debug.Log("Loading screen deactivated");
        }
        base.OnClientSceneChanged();

    }

    private void Start()
    {
        base.Start();
        loadingScreenObject.SetActive(false);
    }
}