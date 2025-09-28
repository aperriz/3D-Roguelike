using UnityEngine;
using Mirror;
using System.Collections.Generic;
using System.Linq;
using System.Collections;



#if UNITY_EDITOR
using UnityEditor;
#endif

public class ChestController : NetworkBehaviour, IInteractable
{

    [SerializeField] private Transform lid;

    [SyncVar] private bool isOpen = false;
    private HashSet<GameObject> lootObjects = new();

    public bool IsOpen
    {
        get => isOpen;
        set
        {
            if (isServer)
            {
                isOpen = value;
                lidAnimator.SetBool("Open", value);
            }
        }
    }

    public int interactionRange => 3;

    private List<Item> spawnedItems = new();

    [Header("Chest Settings")]
    [SerializeField][SyncVar] private int maxItemCount = 5;
    [SerializeField][SyncVar] private int minItemCount = 1;
    [SerializeField][SyncVar] private int lootMaxWeight = 3;
    [SerializeField] private GameObject pickupPrefab;
    [SerializeField] private Animator lidAnimator;
    [SerializeField] private bool supersonic = false;

    [Header("Loot Settings")]
    [SerializeField] private float maxForce = 7f;
    [SerializeField] private float minForce = 2f;
    [SerializeField] private float supersonicForce = 25f;

    [Header("Chest UI")]
    [SerializeField] private GameObject chestUIPrefab;

    public float maxYaw = 22.5f;
    public float minYaw = -22.5f;
    public float maxPitch = 70f;
    public float minPitch = 40f;

    private float currentLootWeight = 0;

    public void Interact(PlayerEntity player)
    {
        if (isOpen)
            return;

        if (!isServer)
        {
            CmdInteract(player);
            return;
        }

        IsOpen = true;
        GetComponent<BoxCollider>().enabled = false;
    }
    public void SpawnLoot()
    {
        if (!isServer)
            return;

        RPCSpawnLoot(Random.Range(minItemCount, maxItemCount));
    }

    public void SetInteraction(PlayerEntity player)
    {
        if(isOpen)
            return;
        player.playerController.interactionTarget.SetValue(this);
    }

    public void SpawnPopup(PlayerEntity player)
    {
        PopupController pc = player.SpawnPopupForPlayer(chestUIPrefab, transform, this);
        pc.SetButtonText(GameManager.instance.GetBinding("Interact"));
        pc.SetPostText("to open the chest");
    }

#if UNITY_EDITOR
    public void ResetChest()
    {
        IsOpen = false;
        spawnedItems.Clear();
        currentLootWeight = 0;

        foreach (GameObject loot in lootObjects)
        {
            Destroy(loot);
        }

        lootObjects.Clear();

    }
#endif

    /*
     *
     *
     * 
     * Commands
     *
     *
     * 
     */

    [Command]
    private void CmdInteract(PlayerEntity player)
    {
        Interact(player);
    }

    /*
     *
     *
     * 
     * RPCs
     *
     *
     * 
     */

    [ClientRpc]
    private void RPCSpawnLoot(int amount)
    {
        StartCoroutine(SpawnItems(amount));
    }

    /*
     *
     *
     * 
     * Coroutines
     *
     *
     * 
     */

    private IEnumerator SpawnItems(int amount)
    {
        if ((int)LootManager.localPlayer.playerController.GetPlayerClass() == 32)
        {
            Debug.Log("Player is a spectator, not spawning loot");
            yield return null;
        }

        Debug.Log($"Spawning {amount} items");

        int attempts = 0;

        while (attempts <= 10 && spawnedItems.Count < amount)
        {

            Item item = LootManager.GetRandomItem();

            if (item == null)
            {
                Debug.Log("No item found, skipping");
                attempts++;
                continue;
            }
            else
            {
                //Debug.Log($"Item found: {item.name}");
            }

            if (item.itemLootWeight + currentLootWeight > lootMaxWeight)
            {
                //Debug.Log("Loot weight exceeded, skipping item");
                attempts++;
                continue;
            }

            if (item is PlayerWeapon weapon)
            {
                if (spawnedItems.Contains(weapon))
                {
                    Debug.Log($"Item {weapon.name} already spawned, skipping");
                    continue;
                }

                if (!weapon.classes.Contains(LootManager.localPlayer.playerController.GetPlayerClass()))
                {
                    LootManager.RemoveItemFromLootList(item);
                    Debug.Log($"{item.name} does not fit class {LootManager.localPlayer.playerController.GetPlayerClass()}");
                    continue;
                }
                spawnedItems.Add(item);
            }
            else if (item is Potion potion)
            {
                if (spawnedItems.Contains(potion))
                {
                    Debug.Log($"Item {potion.name} already spawned, skipping");
                    continue;
                }
                spawnedItems.Add(item);
            }

            currentLootWeight += item.itemLootWeight;

            GameObject loot = Instantiate(pickupPrefab, transform.position, Quaternion.identity);
            lootObjects.Add(loot);

            loot.transform.rotation = transform.rotation;

            loot.GetComponent<PickupableItem>().item = item;

            float yaw = Random.Range(minYaw, maxYaw);

            float pitch = Random.Range(minPitch, maxPitch);

            Quaternion rotation = Quaternion.Euler(-pitch, yaw, 0);

            Vector3 randomDirection = rotation * loot.transform.forward;

            Debug.Log($"Random direction: {randomDirection}");
            Debug.Log(loot.transform.forward);

            float force = Random.Range(0f, 1f) switch
            {
                <= 0.01f => supersonicForce,
                _ => Random.Range(minForce, maxForce)
            };

            if (supersonic)
            {
                force = supersonicForce;
            }

            loot.GetComponent<PickupableItem>().LaunchItem(randomDirection, force);

            attempts = 0;
            yield return new WaitForSecondsRealtime(0.1f);

        }

        Debug.Log($"Spawned {spawnedItems.Count} items");
    }
}


#if UNITY_EDITOR
[CustomEditor(typeof(ChestController))]
public class ChestControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        ChestController chestController = (ChestController)target;

        if (GUILayout.Button("Open Chest"))
        {
            chestController.IsOpen = true;
        }

        if (GUILayout.Button("Reset Chest"))
        {
            chestController.ResetChest();
        }
    }
}
#endif
