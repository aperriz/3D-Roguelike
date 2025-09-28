using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class JoinButton : MonoBehaviour
{
    public Button joinButton;

    private void Start()
    {
        joinButton.onClick.AddListener(() => SteamLobby.instance.ShowFriends());
    }
}
