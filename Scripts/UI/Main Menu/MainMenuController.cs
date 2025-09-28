using Mirror;
using Steamworks;
using Unity.VisualScripting;
using UnityEngine;

[DisallowMultipleComponent]
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuObject;
    [SerializeField] private GameObject serverBrowserObject;
    [SerializeField] private GameObject hostMenuObject;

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

    /// <summary>
    /// Opens the server browser
    /// </summary>
    public void OpenServerBrowser()
    {
        mainMenuObject.SetActive(false);
        serverBrowserObject.SetActive(true);
        Debug.Log("Opening server browser");
    }

    /// <summary>
    /// Closes the server browser
    /// </summary>
    public void CloseServerBrowser()
    {
        mainMenuObject.SetActive(true);
        serverBrowserObject.SetActive(false);
        Debug.Log("Closing server browser");
    }

    /// <summary>
    /// Opens the host menu
    /// </summary>
    public void OpenHostMenu()
    {
        mainMenuObject.SetActive(false);
        hostMenuObject.SetActive(true);
        Debug.Log("Opening host menu");
    }

    /// <summary>
    /// Closes the host menu
    /// </summary>
    public void CloseHostMenu() {
        mainMenuObject.SetActive(true);
        hostMenuObject.SetActive(false);
        Debug.Log("Closing host menu");
    }
}
