using Steamworks;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class HostMenu : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown privacyDropdown;
    [SerializeField] private TMP_Dropdown maxPlayersDropdown;
    [SerializeField] private TMP_InputField lobbyNameInput;

    private int maxPlayers
    {
        get => maxPlayersDropdown.value + 2;
        set => maxPlayersDropdown.value = value - 2;
    }

    ELobbyType privacy
    {
        get
        {
            switch (privacyDropdown.value)
            {
                case 0:
                    return ELobbyType.k_ELobbyTypePrivate;
                case 1:
                    return ELobbyType.k_ELobbyTypeFriendsOnly;
                case 2:
                    return ELobbyType.k_ELobbyTypePublic;
                default:
                    return ELobbyType.k_ELobbyTypePublic;
            }
        }
    }

    public static HostMenu instance;

    private void OnEnable()
    {
        privacyDropdown.value = 2;
        maxPlayersDropdown.value = 2;
        lobbyNameInput.text = "Somebody's Lobby";
    }

    private void Start()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        lobbyNameInput.text = SteamFriends.GetPersonaName() + "'s Lobby";
    }

    public void HostLobby()
    {
        SteamMatchmaking.CreateLobby(privacy, maxPlayers);

        SteamLobby.instance.LobbyName = lobbyNameInput.text;
        SteamLobby.instance.maxPlayers = maxPlayers;
        SteamLobby.instance.lobbyType = privacy;

        // Debug.Log("Lobby created with name " + lobbyNameInput.text + " and a maximum member count of " + maxPlayers);
    }
}
