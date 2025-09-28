using Steamworks;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ServerBrowser : MonoBehaviour
{
    // Public fields

    // Serialized private fields

    [SerializeField] private GameObject lobbyObjectPrefab, scrollbar;

    [SerializeField] private GameObject lobbyList;

    [SerializeField] private GameObject loadingElipses;

    [SerializeField] private ScrollRect scrollRect;

    [SerializeField] private Button joinButton;

    // Private fields
    private HashSet<LobbyPrefabObject> lobbies = new();
    private LobbyPrefabObject selectedLobby;

    public static ServerBrowser instance;

    //Callbacks
    private Callback<LobbyMatchList_t> lobbyListCallback;
    private Callback<LobbyDataUpdate_t> lobbyDataCallback;

    private void Start()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        
    }

    private void OnEnable()
    {
        while (!SteamManager.Initialized) { Debug.Log("Waiting for steam manager"); }

        selectedLobby = null;

        lobbyListCallback = Callback<LobbyMatchList_t>.Create(OnLobbyListRecieved);
        lobbyDataCallback = Callback<LobbyDataUpdate_t>.Create(OnLobbyDataUpdated);

        joinButton.onClick.AddListener(() => selectedLobby.JoinLobby());

        ClearList();
        ShowLoading();
        Refresh();
    }

    private void OnDisable()
    {
        ClearList();
        StopAllCoroutines();
        joinButton.onClick.RemoveAllListeners();
        lobbyDataCallback.Dispose();
        lobbyListCallback.Dispose();

    }

    private void FixedUpdate()
    {
        if (!scrollbar.activeSelf && lobbies.Count > 6)
        {
            scrollRect.verticalScrollbar = scrollbar.GetComponent<Scrollbar>();
            scrollbar.SetActive(true);
        }
        else if (scrollbar.activeSelf && lobbies.Count <= 6)
        {
            scrollRect.verticalScrollbar = null;
            scrollbar.SetActive(false);
        }
    }

    /// <summary>
    /// <p>Updates the positions of the lobbies</p>
    /// </summary>
    public void UpdatePositions()
    {
        foreach (LobbyPrefabObject lobby in lobbies)
        {
            lobby.transform.position = new Vector3(-6, -5 + -105 * lobbies.ToList().IndexOf(lobby), 0);
        }
    }

    /// <summary>
    /// <p>Refreshes the list of lobbies</p>
    /// </summary>
    public void Refresh(bool fromButton = false)
    {
        Debug.Log("Refreshing lobbies");

        if (fromButton)
        {
            ClearList();
            ShowLoading();
        }

        SteamMatchmaking.AddRequestLobbyListFilterSlotsAvailable(1);

        SteamMatchmaking.AddRequestLobbyListResultCountFilter(50);

        SteamMatchmaking.AddRequestLobbyListNumericalFilter("gameId", 5431113, ELobbyComparison.k_ELobbyComparisonEqual);
        SteamMatchmaking.AddRequestLobbyListStringFilter("GameStarted", "false", ELobbyComparison.k_ELobbyComparisonEqual);

        SteamMatchmaking.RequestLobbyList();

        StartCoroutine(RefreshLobbies());
    }

    private void OnLobbyListRecieved(LobbyMatchList_t callback)
    {
        HideLoading();

        //Debug.Log("Lobby list recieved");

        if (callback.m_nLobbiesMatching == 0)
        {
            //Debug.Log("No lobbies found");
            return;
        }

        //Debug.Log("Lobbies found: " + callback.m_nLobbiesMatching);

        for (int i = 0; i < callback.m_nLobbiesMatching; i++)
        {
            CSteamID lobbyId = SteamMatchmaking.GetLobbyByIndex(i);

            if (lobbyId != null)
            {
                SteamMatchmaking.RequestLobbyData(lobbyId);
            }

        }
    }

    private void OnLobbyDataUpdated(LobbyDataUpdate_t callback)
    {
        if (callback.m_bSuccess == 0)
        {
            Debug.LogError("Failed to get lobby data");
            return;
        }

        if (callback.m_ulSteamIDLobby == callback.m_ulSteamIDMember)
        {
            CSteamID lobbyID = (CSteamID)callback.m_ulSteamIDLobby;
            string lobbyName = SteamMatchmaking.GetLobbyData(lobbyID, "name");
            int numPlayers = SteamMatchmaking.GetNumLobbyMembers(lobbyID);
            int maxPlayers = SteamMatchmaking.GetLobbyMemberLimit(lobbyID);

            //Debug.Log("Lobby name: " + lobbyName + " Players: " + numPlayers + "/" + maxPlayers);

            LobbyPrefabObject lobbyObject = new(lobbyName, numPlayers, maxPlayers, lobbyID);

            if (!lobbies.Contains(lobbyObject))
            {
                lobbies.Add(lobbyObject);

                GameObject entry = Instantiate(lobbyObjectPrefab, lobbyList.transform);

                entry.transform.localPosition = new Vector3(490, -55 + -105 * lobbies.ToList().IndexOf(lobbyObject), 0);

                entry.GetComponent<LobbyPrefabObject>().Set(lobbyObject);
                entry.GetComponent<LobbyPrefabObject>().index = lobbies.ToList().IndexOf(lobbyObject);
            }
            else
            {
                lobbyObject.Set(lobbyObject);
            }
        }
    }

    /// <summary>
    /// <p>Removes a lobby from the list of lobbies</p><br></br>
    /// <p>Returns true if the lobby was removed successfully</p><br></br>
    /// <p>Returns false if the lobby was not found in the list</p>
    /// </summary>
    /// <param name="lobby">The lobby object to remove</param>
    public bool RemoveLobby(LobbyPrefabObject lobby)
    {
        if(lobby = selectedLobby)
        {
            selectedLobby = null;
            joinButton.interactable = false;
        }

        if (lobbies.Contains(lobby))
        {
            lobbies.Remove(lobby);
            UpdatePositions();
            return true;
        }

        return false;
    }

    /// <summary>
    /// <p>Clears the server browser list of lobbies</p>
    /// </summary>
    private void ClearList()
    {
        lobbies.Clear();

        joinButton.interactable = false;
        for (int i = 0; i < lobbyList.transform.childCount; i++)
        {
            Destroy(lobbyList.transform.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// Sets the selected lobby
    /// </summary>
    /// <param name="lobby"></param>
    public void SetSelectedLobby(LobbyPrefabObject lobby)
    {
        //Debug.Log("Selected lobby: " + lobby.GetLobbyName());
        joinButton.interactable = true;
        joinButton.onClick.RemoveAllListeners();

        selectedLobby = lobby;
        joinButton.onClick.AddListener(() => selectedLobby.JoinLobby());
    }

    /// <summary>
    /// Joins the selected lobby
    /// </summary>
    public void JoinSelectedLobby()
    {
        selectedLobby.JoinLobby();
    }

    /// <summary>
    /// <p>Shows the loading elipses</p>
    /// </summary>
    public void ShowLoading()
    {
        loadingElipses.SetActive(true);
    }

    /// <summary>
    /// <p>Hides the loading elipses</p>
    /// </summary>
    public void HideLoading()
    {
        loadingElipses.SetActive(false);
    }

    /// <summary>
    /// <p>Refreshes the list of lobbies every 30 seconds</p>
    /// </summary>
    private IEnumerator RefreshLobbies()
    {
        yield return new WaitForSecondsRealtime(30);
        Refresh();
    }
}
