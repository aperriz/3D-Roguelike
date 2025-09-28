using UnityEngine;
using Mirror;
using Steamworks;
using UnityEngine.UI;
using TMPro;
using System;
using Mirror.BouncyCastle.Ocsp;

[DisallowMultipleComponent]
public class LobbyPlayer : MonoBehaviour, IEquatable<LobbyPlayer>
{
    [SerializeField] private RawImage playerAvatar;
    [SerializeField] private TMP_Text playerName;
    [SerializeField] private Image readyImage;

    private Texture2D _avatarTexture;
    private Texture2D avatarTexture
    {
        get
        {
            return _avatarTexture;
        }
        set
        {
            _avatarTexture = value;

            if (playerAvatar != null)
            {
                playerAvatar.texture = value;
                //Debug.Log("Player avatar is not null");
            }
        }
    }

    private string _playerName;
    private string playerNameString
    {
        get
        {
            return _playerName;
        }
        set
        {
            _playerName = value;

            if (playerName != null)
            {
                playerName.text = value;
            }
        }
    }

    private CSteamID linkedPlayer;

    public bool ready
    {
        set
        {
            readyImage.gameObject.SetActive(value);
            readyImage.color = value ? Color.white : new Color(0, 0, 0, 0);
        }
        get
        {
            return readyImage.gameObject.activeSelf;
        }
    }

    private void Start()
    {

    }

    public LobbyPlayer(CSteamID steamID)
    {
        SetPlayerInfo(steamID);
    }

    private Callback<LobbyChatUpdate_t> lobbyChatUpdate;

    private void GetPlayerImageAsTexture(CSteamID user)
    {
        //Debug.Log("Getting player image as texture");

        int imageID = SteamFriends.GetLargeFriendAvatar(user);

        if(imageID == -1 || imageID == 0)
        {
            Debug.LogError("Failed to get image");
            return;
        }

        SetAvatar(imageID);
    }


    private void SetAvatar(int id)
    {
        //Debug.Log("Avatar loaded");
        uint ImageWidth, ImageHeight;
        bool success = SteamUtils.GetImageSize(id, out ImageWidth, out ImageHeight);

        if (success)
        {
            byte[] Image = new byte[ImageWidth * ImageHeight * 4];
            success = SteamUtils.GetImageRGBA(id, Image, (int)(ImageWidth * ImageHeight * 4));

            if (success)
            {
                avatarTexture = new Texture2D((int)ImageWidth, (int)ImageHeight, TextureFormat.RGBA32, false, true);
                avatarTexture.LoadRawTextureData(Image);

                avatarTexture.Apply();
            }
            else
            {
                Debug.LogError("Failed to get image data");
            }
        }
        else
        {
            Debug.LogError("Failed to get image size");
        }
    }

    public void SetPlayerInfo(CSteamID id)
    {
        linkedPlayer = id;
        playerNameString = SteamFriends.GetFriendPersonaName(id);

        if(avatarTexture == null)
        {
            GetPlayerImageAsTexture(id);
        }
    }

    public void ClearPlayer()
    {
        avatarTexture = null;

        playerName.text = "Waiting for player...";
        ready = false;
    }

    public void SetReady()
    {
        ready = true;
    }

    public CSteamID GetLinkedPlayer()
    {
        return linkedPlayer;
    }

    public string GetPlayerName()
    {
        return playerNameString;
    }

    public Texture2D GetPlayerAvatar()
    {
        return avatarTexture;
    }

    public bool Equals(LobbyPlayer other)
    {
        return linkedPlayer == other.linkedPlayer;
    }




}
