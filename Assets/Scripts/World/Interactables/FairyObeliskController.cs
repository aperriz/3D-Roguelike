using Mirror;
using UnityEngine;

public class FairyObeliskController : NetworkBehaviour, IInteractable
{

    [SyncVar][ReadOnly] public int charges;
    [SerializeField] private GameObject popup;
    PopupController popupController;
    public int interactionRange => 3;
    private void Start()
    {
        if (!isServer)
            return;

        charges = NetworkServer.connections.Count;
    }

    public void Interact(PlayerEntity player)
    {
        if (charges <= 0)
        {
            Debug.Log("No charges left");
            return;
        }

        if (!isServer)
        {
            CmdInteract(player);
            return;
        }

        Debug.Log("Interacting with Fairy Obelisk");
        if (NetworkedGameManager.instance.GetDeadPlayers().Count > 0)
        {
            PlayerEntity deadPlayer = NetworkServer.spawned[NetworkedGameManager.instance.GetDeadPlayers()[0]].GetComponent<PlayerEntity>();
            if (deadPlayer != null)
            {
                deadPlayer.Revive();
                charges--;
                Debug.Log($"Revived {deadPlayer.name}. Charges left: {charges}");
            }
            else
            {
                player.health = player.maxHealth;
                charges--;
            }
        }
        else
        {
            player.health = player.maxHealth;
            charges--;
        }
    }

    [Command(requiresAuthority = false)]
    private void CmdInteract(PlayerEntity player)
    {
        Interact(player);
    }

    public void SetInteraction(PlayerEntity player)
    {
        player.playerController.interactionTarget.SetValue(this);
        Debug.Log("Setting interaction target to Fairy Obelisk");
    }

    public void SpawnPopup(PlayerEntity player)
    {
        PopupController pc = player.SpawnPopupForPlayer(popup, player.transform, this);
        popupController = pc;
        pc.SetButtonText(GameManager.instance.GetBinding("Interact"));
        pc.SetPostText("to use the obelisk");
    }

}
