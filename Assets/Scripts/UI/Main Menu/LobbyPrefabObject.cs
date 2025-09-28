using UnityEngine;
using Steamworks;
using TMPro;
using System.Collections;

public class LobbyPrefabObject : MonoBehaviour
{
    [SerializeField] private TMP_Text lobbyNameLabel;
    [SerializeField] private TMP_Text numPlayersLabel;
    [SerializeField] private TMP_Text maxPlayersLabel;
    public int index;

    private string _name;
    private string lobbyName
    {
        get => lobbyNameLabel.text;
        set
        {
            if (value == null || value == "")
            {
                // Debug.LogWarning("Lobby name is null, deleting");
                Destroy(gameObject);
            }
            lobbyNameLabel.text = value;
            _name = value;
        }
    }

    private int _numPlayers;
    private int numPlayers
    {
        get => int.Parse(numPlayersLabel.text);
        set
        {
            numPlayersLabel.text = value.ToString();
            _numPlayers = value;
        }
    }

    private int _maxPlayers;
    private int maxPlayers
    {
        get => int.Parse(maxPlayersLabel.text);
        set {
            maxPlayersLabel.text = value.ToString();
            _maxPlayers = value;
        }
    }

    private CSteamID lobbyID;

    public LobbyPrefabObject(string lobbyName, int numPlayers, int maxPlayers, CSteamID lobbyID)
    {
        _name = lobbyName;
        _numPlayers = numPlayers;
        _maxPlayers = maxPlayers;
        this.lobbyID = lobbyID;
    }

    /// <summary>
    /// Sets the lobby object to the given values
    /// </summary>
    /// <param name="lobbyName"></param>
    /// <param name="numPlayers"></param>
    /// <param name="maxPlayers"></param>
    /// <param name="lobbyID"></param>
    public void Set(string lobbyName, int numPlayers, int maxPlayers, CSteamID lobbyID)
    {
        if (lobbyName == null)
        {
            // Debug.LogError("Lobby name is null");
            Destroy(gameObject);
        }

        _name = lobbyName;
        this.numPlayers = numPlayers;
        this.maxPlayers = maxPlayers;
        this.lobbyID = lobbyID;
    }

    /// <summary>
    /// Sets the lobby object to the same as another lobby object
    /// </summary>
    /// <param name="other"></param>
    public void Set(LobbyPrefabObject other)
    {
        _name = other._name;
        _numPlayers = other._numPlayers;
        _maxPlayers = other._maxPlayers;


        lobbyID = other.lobbyID;
    }

    /// <summary>
    /// Updates the lobby with new information
    /// </summary>
    /// <param name="lobbyName"></param>
    /// <param name="numPlayers"></param>
    /// <param name="maxPlayers"></param>
    public void UpdateLobby(string lobbyName, int numPlayers, int maxPlayers)
    {
        this.lobbyName = lobbyName;
        this.numPlayers = numPlayers;
        this.maxPlayers = maxPlayers;
    }

    /// <summary>
    /// Joins the lobby
    /// </summary>
    public void JoinLobby()
    {
        // Debug.Log("Joining lobby: " + lobbyName);
        SteamMatchmaking.JoinLobby(lobbyID);
    }

    /// <summary>
    /// Sets the selected lobby in the server browser to this lobby
    /// </summary>
    public void SetLobby()
    {
        // Debug.Log("Setting lobby: " + lobbyName);

        if (ServerBrowser.instance != null)
        {
            ServerBrowser.instance.SetSelectedLobby(this);
        }


    }

    private void Start()
    {
        if (lobbyNameLabel == null)
        {
            lobbyNameLabel = transform.Find("Name").GetComponent<TMP_Text>();
        }

        if (numPlayersLabel == null)
        {
            numPlayersLabel = transform.Find("Member Count").Find("Current").GetComponent<TMP_Text>();
        }

        if (maxPlayersLabel == null)
        {
            maxPlayersLabel = transform.Find("Member Count").Find("Max").GetComponent<TMP_Text>();
        }

        lobbyName = _name;
        numPlayers = _numPlayers;
        maxPlayers = _maxPlayers;

        StartCoroutine(DestroyIfEmpty());
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
        ServerBrowser.instance.RemoveLobby(this);
    }

    /// <summary>
    /// Checks every second to see if lobby is empty and if it exists, If either fails, destroy the object
    /// </summary>
    /// <returns></returns>
    private IEnumerator DestroyIfEmpty()
    {
        yield return new WaitForSecondsRealtime(5);
        if (lobbyID != null)
        {
            if (SteamMatchmaking.GetNumLobbyMembers(lobbyID) == 0)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }

        if (SteamMatchmaking.GetLobbyData(lobbyID, "name") == "")
        {
            Destroy(gameObject);
        }
    }

    public static bool operator ==(LobbyPrefabObject lhs, LobbyPrefabObject rhs)
    {
        return lhs.lobbyID == rhs.lobbyID;
    }

    public static bool operator !=(LobbyPrefabObject lhs, LobbyPrefabObject rhs)
    {
        return lhs.lobbyID != rhs.lobbyID;
    }

    public override bool Equals(object other)
    {
        return ((LobbyPrefabObject)other).lobbyID == lobbyID;
    }

    public override int GetHashCode()
    {
        return lobbyID.GetHashCode();
    }

    public string GetLobbyName()
    {
        return _name;
    }
}
