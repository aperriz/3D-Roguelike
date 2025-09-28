using Mirror;
using Steamworks;
using Unity.Services.Matchmaker.Models;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class SteamLobby : MonoBehaviour
{
    protected Callback<LobbyCreated_t> LobbyCreated;
    protected Callback<LobbyEnter_t> LobbyEntered;
    protected Callback<GameLobbyJoinRequested_t> JoinRequested;

    public ulong CurrentLobbyId;
    public string LobbyName;
    public int maxPlayers;
    public ELobbyType lobbyType;

    private const string HostAddressKey = "HostAddress";

    public static SteamLobby instance;

    private void Start()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;


        while (!SteamManager.Initialized)
        {
            Debug.LogError("Steamworks not initialized");
            return;
        }

        LobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        LobbyEntered = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
        JoinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnJoinRequest);

    }

    private void OnDisable()
    {
        SteamMatchmaking.LeaveLobby((CSteamID)CurrentLobbyId);
    }

    private void OnDestroy()
    {
        if(SceneManager.GetActiveScene().name != "MainMenu")
            SteamMatchmaking.LeaveLobby((CSteamID)CurrentLobbyId);

        //if(SceneManager.GetActiveScene().name == "Lobby")
        //    LobbyManager.instance.playerIDs.Remove((ulong)SteamUser.GetSteamID() );
    }

    public void CreateLobby()
    {
        SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, CustomNetworkManager.singleton.maxConnections);
    }

    private void OnLobbyCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult == EResult.k_EResultOK)
        {
            Debug.Log("Lobby created");
            CurrentLobbyId = callback.m_ulSteamIDLobby;
            CustomNetworkManager.singleton.StartHost();
            
            SteamMatchmaking.SetLobbyData((CSteamID)CurrentLobbyId, HostAddressKey, SteamUser.GetSteamID().ToString());

            SteamMatchmaking.SetLobbyMemberLimit((CSteamID)CurrentLobbyId, maxPlayers);
            Debug.Log("Max players: " + maxPlayers);

            SteamMatchmaking.SetLobbyData((CSteamID)CurrentLobbyId, "name", LobbyName);

            SteamMatchmaking.SetLobbyData((CSteamID)CurrentLobbyId, "gameID", "5431113");

            SteamMatchmaking.SetLobbyData((CSteamID)CurrentLobbyId, "GameStarted", "false");
        }
    }

    private void OnLobbyEntered(LobbyEnter_t callback)
    {
        CurrentLobbyId = callback.m_ulSteamIDLobby;
        //Debug.Log("Lobby entered");
        //Debug.Log("Lobby ID: " + CurrentLobbyId);

        if (NetworkServer.active)
            return;

        CustomNetworkManager.singleton.networkAddress = SteamMatchmaking.GetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), HostAddressKey);
        CustomNetworkManager.singleton.StartClient();
    }

    private void OnJoinRequest(GameLobbyJoinRequested_t callback)
    {
        Debug.Log("Join request");
        SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
    }

    /// <summary>
    /// Shows the friends list
    /// </summary>
    public void ShowFriends()
    {
        SteamFriends.ActivateGameOverlay("Friends");
    }

    /// <summary>
    /// Show invite dialog
    /// </summary>
    public void ShowInviteDialog()
    {
        SteamFriends.ActivateGameOverlayInviteDialog((CSteamID)CurrentLobbyId);
    }

    private void OnApplicationQuit()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
            SteamMatchmaking.LeaveLobby((CSteamID)CurrentLobbyId);
    }

    
}
