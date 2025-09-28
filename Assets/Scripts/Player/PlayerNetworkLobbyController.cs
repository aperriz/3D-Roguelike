using Mirror;
using UnityEngine;
using Cursor = UnityEngine.Cursor;
using TMPro;
using Steamworks;

public class PlayerNetworkLobbyController : MonoBehaviour
{
    public static PlayerNetworkLobbyController instance;

    [SerializeField] TMP_InputField hostAddressField;

    void Start()
    {
        if(instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void JoinAsHost()
    {
        NetworkManager.singleton.StartHost();
        SteamMatchmaking.SetLobbyData((CSteamID)SteamLobby.instance.CurrentLobbyId, "HostAddress", SteamUser.GetSteamID().ToString());
    }

    /// <summary>
    /// Runs when the player joins a lobby
    /// </summary>
    private void StartGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    
}
