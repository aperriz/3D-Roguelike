using Mirror;
using Steamworks;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class LobbyManager : NetworkBehaviour
{
    [Header("Players")]
    [SerializeField] private LobbyPlayer player1;
    [SerializeField] private LobbyPlayer player2;
    [SerializeField] private LobbyPlayer player3;
    [SerializeField] private LobbyPlayer player4;

    [SerializeField] private GameObject startGameButton;
    [SerializeField] private int max_players = 4;

    bool leaving = false;

    public HorizontalLayoutGroup buttonGroup;

    private int lobbyPlayerID = 0;

    [ReadOnly] public SyncList<ulong> playerIDs = new();
    [ReadOnly] public SyncList<ulong> playersReady = new();

    public static LobbyManager instance;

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

    private void Awake()
    {
        if (!SteamManager.Initialized)
        {
            LeaveGame();
            return;
        }
    }

    private void Start()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        LoadingScreenController.Instance.gameObject.SetActive(false);

        if (!SteamManager.Initialized)
        {
            return;
        }

        //Debug.Log("LobbyManager started");
        //Debug.Log("Players in lobby: " + SteamMatchmaking.GetNumLobbyMembers((CSteamID)SteamLobby.instance.CurrentLobbyId));
        lobbyPlayerID = SteamMatchmaking.GetNumLobbyMembers((CSteamID)SteamLobby.instance.CurrentLobbyId);

        if (!isServer)
        {
            //Debug.Log("isClient");

            startGameButton.SetActive(false);
            buttonGroup.spacing = 300;

            CmdSendDebug("Adding player: " + SteamUser.GetSteamID());
            CmdAddPlayer((ulong)SteamUser.GetSteamID());
        }
        else
        {
            //Debug.Log("isServer");
            playerIDs.Add((ulong)SteamUser.GetSteamID());
            RpcUpdatePlayerList();
            UpdatePlayers();
        }

        max_players = SteamMatchmaking.GetLobbyMemberLimit((CSteamID)SteamLobby.instance.CurrentLobbyId);

        //Debug.Log(SteamLobby.instance.CurrentLobbyId);
        //Debug.Log("Max players: " + max_players);

        switch (max_players)
        {
            case 3:
                player3.gameObject.SetActive(true);
                player4.gameObject.SetActive(false);
                break;
            case 2:
                player3.gameObject.SetActive(false);
                player4.gameObject.SetActive(false);
                break;
            case 4:
                player3.gameObject.SetActive(true);
                player4.gameObject.SetActive(true);
                break;
        }

        playersReady.OnAdd += (index) => UpdatePlayers();
        playersReady.OnRemove += (index, item) => UpdatePlayers();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        playerIDs.OnAdd += (index) => OnPlayerIDsListChange(playerIDs.ElementAt(index));
        playerIDs.OnRemove += (index, item) => OnPlayerIDsListChange(item);


    }

    private void OnPlayerIDsListChange(ulong item)
    {
        playersReady.Remove(item);

        Debug.Log("Updated player list");

        UpdatePlayers();
    }

    public void UpdatePlayers()
    {
        CmdSendDebug("Updating players");
        UpdatePlayerObjects();
        UpdateReadyStates();
    }

    private void UpdatePlayerObjects()
    {
        int pos = 0;

        foreach (ulong id in playerIDs)
        {
            //Debug.Log("Player ID: " + id);

            switch (pos)
            {
                case 0:
                    player1.SetPlayerInfo((CSteamID)id);
                    break;
                case 1:
                    player2.SetPlayerInfo((CSteamID)id);
                    break;
                case 2:
                    player3.SetPlayerInfo((CSteamID)id);
                    break;
                case 3:
                    player4.SetPlayerInfo((CSteamID)id);
                    break;
            }

            pos++;
        }

        for (int i = max_players; i > playerIDs.Count; i--)
        {
            switch (i)
            {
                case 1:
                    player1.ClearPlayer();
                    break;
                case 2:
                    player2.ClearPlayer();
                    break;
                case 3:
                    player3.ClearPlayer();
                    break;
                case 4:
                    player4.ClearPlayer();
                    break;
            }
        }
    }

    private void UpdateReadyStates()
    {
        foreach (ulong id in playerIDs)
        {
            UpdateReady(id, playersReady.Contains(id));
        }

        if ((player1.ready || (!player1.ready && playersReady.Count == max_players - 1))
            && isLobbyOwner)
        {
            startGameButton.GetComponent<Button>().interactable = true;
        }
        else
        {
            startGameButton.GetComponent<Button>().interactable = false;
        }
    }

    private void UpdateReady(ulong id, bool ready)
    {
        switch (playerIDs.IndexOf(id))
        {
            case 0:
                player1.ready = ready;
                break;
            case 1:
                player2.ready = ready;
                break;
            case 2:
                player3.ready = ready;
                break;
            case 3:
                player4.ready = ready;
                break;
        }
    }

    public void LeaveGame()
    {

        if (isLobbyOwner)
        {
            Debug.Log("Closing lobby");
            RpcCloseLobby();
        }
        else
        {
            Debug.Log("Leaving game");
            CmdSendDebug("Removing player: " + SteamUser.GetSteamID());
            CmdRemovePlayer(SteamUser.GetSteamID().m_SteamID);
        }

        StartCoroutine(LeaveAfterDelay());
    }

    public void StartGame()
    {
        SteamMatchmaking.SetLobbyData((CSteamID)SteamLobby.instance.CurrentLobbyId, "GameStarted", "true");
        leaving = false;
        CustomNetworkManager.instance.ServerChangeScene("Main Steam");
    }

    public void SetReadyButtonCall()
    {
        if(isLobbyOwner)
        {
            SetReady((ulong)SteamUser.GetSteamID());
        }
        else
        {
            CmdSetReady((ulong)SteamUser.GetSteamID());
        }
    }

    private void SetReady(ulong id)
    {

        if (playersReady.Contains(id))
        {
            playersReady.Remove(id);
            Debug.Log("Player is not ready");
        }
        else
        {
            playersReady.Add(id);
            Debug.Log("Player is ready");
        }

        UpdatePlayers();
    }

    private IEnumerator LeaveAfterDelay()
    {
        yield return new WaitForSecondsRealtime(0.1f);

        if (!leaving)
        {
            leaving = true;

            SteamMatchmaking.LeaveLobby((CSteamID)SteamLobby.instance.CurrentLobbyId);

            if (isClient)
            {
                CustomNetworkManager.singleton.StopClient();
                NetworkClient.Disconnect();
            }
            else if (isServer)
            {
                CustomNetworkManager.singleton.StopHost();
                NetworkServer.Shutdown();
            }

            if(CustomNetworkManager.singleton.isNetworkActive)
            {
                CustomNetworkManager.singleton.ServerChangeScene("Main Menu");
            }
            else
            {
                SceneManager.LoadScene("Main Menu");
            }
        }
    }

    [Command(requiresAuthority = false)]
    private void CmdAddPlayer(ulong id)
    {
        RpcSendDebug("Adding player: " + id);
        Debug.Log("Adding player: " + id);

        playerIDs.Add(id);
        RpcUpdatePlayerList();
        UpdatePlayers();
    }

    [Command(requiresAuthority = false)]
    private void CmdRemovePlayer(ulong id)
    {
        RpcSendDebug("Removing player: " + id);

        playerIDs.Remove(id);
        UpdatePlayers();

        playersReady.Remove(id);

        RpcUpdatePlayerList();
    }

    [Command(requiresAuthority = false)]
    private void CmdSendDebug(string message)
    {
        Debug.Log(message);
        RpcSendDebug(message);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetReady(ulong id)
    {
        if (playersReady.Contains(id))
        {
            playersReady.Remove(id);
            Debug.Log(SteamFriends.GetFriendPersonaName((CSteamID)id) + " is not ready");
            RpcSendDebug(SteamFriends.GetFriendPersonaName((CSteamID)id) + " is not ready");
        }
        else
        {
            playersReady.Add(id);
            Debug.Log(SteamFriends.GetFriendPersonaName((CSteamID)id) + " is ready");
            RpcSendDebug(SteamFriends.GetFriendPersonaName((CSteamID)id) + " is ready");
        }

        RpcUpdatePlayerList();
        UpdatePlayers();
    }

    [ClientRpc]
    private void RpcCloseLobby()
    {
        if (!isLobbyOwner)
        {
            LeaveGame();
        }
        else
        {
            StartCoroutine(LeaveAfterDelay());
        }
    }

    [ClientRpc]
    private void RpcSendDebug(string message)
    {
        Debug.Log(message);
    }

    [ClientRpc]
    private void RpcUpdatePlayerList()
    {
        UpdatePlayers();
    }

    private void OnApplicationQuit()
    {
        LeaveGame();
    }
}
