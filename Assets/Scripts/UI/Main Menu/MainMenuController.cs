using Mirror;
using Steamworks;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[DisallowMultipleComponent]
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuObject;
    [SerializeField] private GameObject serverBrowserObject;
    [SerializeField] private GameObject hostMenuObject;
    [SerializeField] private GameObject settingsMenuObject;

    public static MainMenuController instance;

    private void Start()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        if(!SteamManager.Initialized)
        {
            // get error message

            return;
        }

        if(CustomSceneManager.instance != null)
        {
            Destroy(CustomSceneManager.instance.loadingScreen);
            Destroy(CustomSceneManager.instance.gameObject);
        }

        if (NetworkServer.active)
        {
            NetworkServer.Shutdown();
        }

        if (NetworkClient.active)
        {
            NetworkClient.Disconnect();
        }
    }

    private void OnEnable()
    {
        StartCoroutine(WaitForSettings());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (SettingsController.instance != null)
        {
            SettingsController.instance.cancelButton.onClick.RemoveListener(ToggleSettings);
            SettingsController.instance.saveAndExitButton.onClick.RemoveListener(ToggleSettings);
        }
    }

    private IEnumerator WaitForSettings()
    {
        yield return new WaitUntil(() => SettingsController.instance != null);
        SettingsController.instance.cancelButton.onClick.AddListener(ToggleSettings);
        SettingsController.instance.saveAndExitButton.onClick.AddListener(ToggleSettings);
    }

    /// <summary>
    /// Opens the server browser
    /// </summary>
    public void OpenServerBrowser()
    {
        mainMenuObject.SetActive(false);
        serverBrowserObject.SetActive(true);
        // Debug.Log("Opening server browser");
    }

    /// <summary>
    /// Closes the server browser
    /// </summary>
    public void CloseServerBrowser()
    {
        mainMenuObject.SetActive(true);
        serverBrowserObject.SetActive(false);
        // Debug.Log("Closing server browser");
    }

    /// <summary>
    /// Opens the host menu
    /// </summary>
    public void OpenHostMenu()
    {
        mainMenuObject.SetActive(false);
        hostMenuObject.SetActive(true);
        // Debug.Log("Opening host menu");
    }

    /// <summary>
    /// Closes the host menu
    /// </summary>
    public void CloseHostMenu() {
        mainMenuObject.SetActive(true);
        hostMenuObject.SetActive(false);
        // Debug.Log("Closing host menu");
    }

    public void SinglePlayerLobby()
    {
        SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePrivate, 1);

        SteamLobby.instance.LobbyName = "Somebody's Lobby";
        SteamLobby.instance.maxPlayers = 1;
        SteamLobby.instance.lobbyType = ELobbyType.k_ELobbyTypePrivate;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ToggleSettings()
    {
        settingsMenuObject.SetActive(!settingsMenuObject.activeSelf);
        mainMenuObject.SetActive(!mainMenuObject.activeSelf);
    }
}
