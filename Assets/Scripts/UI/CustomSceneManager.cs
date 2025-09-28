using Mirror;
using Steamworks;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class CustomSceneManager : NetworkBehaviour
{
    [SerializeField] private GameObject loadingScreenPrefab;

    [SyncVar] private string currentScene, previousScene;
    [SyncVar] private int playersLoaded;

    public static CustomSceneManager instance;

    public GameObject loadingScreen;

    private bool isLobbyOwner
    {
        get
        {
            if (SteamManager.Initialized)
            {
                return SteamMatchmaking.GetLobbyOwner((CSteamID)SteamLobby.instance.CurrentLobbyId) == SteamUser.GetSteamID();
            }
            else
            {
                return false;
            }
        }

    }

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        if (isServer)
        {
            currentScene = SceneManager.GetActiveScene().name;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;

        DontDestroyOnLoad(gameObject);

    }

    private void FixedUpdate()
    {
        if (currentScene == null)
        {
            currentScene = SceneManager.GetActiveScene().name;
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDisable()
    {
        if (loadingScreen != null)
        {
            Destroy(loadingScreen);
        }

        Debug.Log("Disabling CustomSceneManager");

    }

    private async void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {

        if (previousScene != null && previousScene != "Main Menu")
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (s.name == previousScene && s.isLoaded)
                {
                    await SceneManager.UnloadSceneAsync(s);
                }
            }
        }

        currentScene = scene.name;

        if (NetworkClient.active)
        {
            StartCoroutine(SendReady());
        }
        else if(NetworkServer.active)
        {
            playersLoaded++;
        }
        else
        {
            //ShowLoadingScreen(false);
        }
    }


    private void ShowLoadingScreen(bool show)
    {
        if (!isServer || !isLobbyOwner || !CustomNetworkManager.singleton.isNetworkActive)
            return;

        if (show)
        {
            if(loadingScreenPrefab != null)
            {
                if(NetworkServer.connections.Count > 0)
                    NetworkServer.Spawn(loadingScreen);

                if(loadingScreen == null)
                    loadingScreen = Instantiate(loadingScreenPrefab);
            }
        }
        else
        {
            if (loadingScreen != null)
            {
                if(NetworkServer.connections.Count > 0)
                    NetworkServer.Destroy(loadingScreen);

                if (loadingScreen != null)
                    Destroy(loadingScreen);

            }
        }
    }

    private IEnumerator SendReady()
    {
        yield return new WaitUntil(() => NetworkClient.ready);
        CmdPlayerIsLoaded();
    }

    [Command(requiresAuthority = false)]
    private void CmdPlayerIsLoaded()
    {
        playersLoaded++;

        if (playersLoaded == NetworkServer.connections.Count)
        {
            Debug.Log("All players loaded");
            RpcSendDebug("All players loaded");

            ShowLoadingScreen(false);
        }
    }

    [ClientRpc]
    private void RpcSendDebug(string message)
    {
        Debug.Log(message);
    }
}
