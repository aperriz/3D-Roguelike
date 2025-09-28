using UnityEngine;
using Mirror;

public class NetworkedGameManager : NetworkBehaviour
{
    public static NetworkedGameManager instance;
    [HideInInspector] private SyncList<uint> deadPlayers = new();

    public void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public void AddDeadPlayer(PlayerEntity player)
    {
        if (!Application.isPlaying || player == null) return;

        if (!isServer || !NetworkServer.active) return;

        if (!deadPlayers.Contains(player.netId))
        {
            deadPlayers.Add(player.netId);
        }
    }

    public void RemoveDeadPlayer(PlayerEntity player)
    {
        if (!Application.isPlaying || player == null) return;

        if (!isServer || !NetworkServer.active) return;

        if (deadPlayers.Contains(player.netId))
        {
            deadPlayers.Remove(player.netId);
        }
    }

    public bool IsPlayerDead(PlayerEntity player)
    {
        return deadPlayers.Contains(player.netId);
    }

    public SyncList<uint> GetDeadPlayers()
    {
        return deadPlayers;
    }

    public void ClearDeadPlayers()
    {
        if (!isServer)
        {
            CmdClearDeadPlayers();
            return;
        }

        deadPlayers.Clear();
    }

    [Command(requiresAuthority = false)]
    private void CmdAddDeadPlayer(PlayerEntity player)
    {
        AddDeadPlayer(player);
    }

    [Command(requiresAuthority = false)]
    private void CmdRemoveDeadPlayer(PlayerEntity player)
    {
        RemoveDeadPlayer(player);
    }

    [Command(requiresAuthority = false)]
    private void CmdClearDeadPlayers()
    {
        ClearDeadPlayers();
    }
}
