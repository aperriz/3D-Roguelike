using UnityEngine;
using Mirror;
using Unity.VisualScripting;

public class PortalController : NetworkBehaviour
{
    //[SerializeField] private int sceneId = 3;
    [ReadOnly] SyncList<PlayerEntity> readyPlayers= new();
    [SyncVar] public bool movingToNextLevel = false;
    private void Update()
    {
        if (readyPlayers.Count == 0)
        {
            Debug.Log("No players are ready to move to the next level.");
            return;
        }

        if (readyPlayers.Count == NetworkServer.connections.Count - NetworkedGameManager.instance.GetDeadPlayers().Count)
        {
            if (isServer)
            {
                Debug.Log("All players are ready to move to the next level.");
                readyPlayers.Clear();
                GameManager.instance.levelManager.level++;
                CustomNetworkManager.instance.ServerChangeScene("Secondary Levels");
            }
            else if (!movingToNextLevel)
            {
                CmdMoveToNextLevel();
                Debug.Log("All players are ready to move to the next level, but this is not the server.");
            }
        }
        else
        {
            Debug.Log($"{readyPlayers.Count}/{NetworkServer.connections.Count - NetworkedGameManager.instance.GetDeadPlayers().Count} players ready to move on");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerEntity player = other.GetComponent<PlayerEntity>();
            if (player != null && !readyPlayers.Contains(player))
            {
                readyPlayers.Add(player);
                Debug.Log("Player " + player.name + " is ready to move to the next level.");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerEntity player = other.GetComponent<PlayerEntity>();
            if (player != null && readyPlayers.Contains(player))
            {
                readyPlayers.Remove(player);
                Debug.Log("Player " + player.name + " is no longer ready to move to the next level.");
            }
        }
    }

    [Command(requiresAuthority = false)]
    private void CmdMoveToNextLevel()
    {
        movingToNextLevel = true;
        readyPlayers.Clear();
        GameManager.instance.levelManager.level++;
        CustomNetworkManager.instance.ServerChangeScene("Secondary Levels");
    }
}
