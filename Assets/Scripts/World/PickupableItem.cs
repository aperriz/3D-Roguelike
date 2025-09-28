using Mirror;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class PickupableItem : NetworkBehaviour, IPickup
{
    [SyncVar(hook = nameof(OnItemChanged))] public Item item;
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private MeshCollider itemCollider;
    [SerializeField] private GameObject modelObject;
    [SerializeField] private GameObject lootBeam;
    [SerializeField] private ParticleSystem ps;
    [SerializeField] private Rigidbody rb;

    [SerializeField] private GameObject popup;

    public string PickupName { get; set; }
    public string PickupDescription { get; set; }

    public int interactionRange => 3;

    public void Interact(PlayerEntity player)
    {
        Debug.Log("Interacting with item: " + item.itemName);

        if (item is PlayerWeapon weapon)
        {
            if(weapon != player.playerController.inventory.GetPrimaryWeapon())
            {
                player.playerController.inventory.SetPrimaryWeapon(weapon);
                Destroy(gameObject);
            }
            else
            {
                player.playerController.inventory.SetPrimaryWeapon(null, true);
                player.playerController.inventory.SetPrimaryWeapon(weapon);
                Destroy(gameObject);
            }
        }
        else if (item is Potion potion)
        {
            player.playerController.inventory.SetPotion(potion);
            Destroy(gameObject);
        }
        else
        {
            Debug.LogError("Item type not supported for interaction.");
        }

    }

    private void OnItemChanged(Item oldItem, Item newItem)
    {
        if (newItem == null)
        {
            Debug.LogError("Item is null");
            return;
        }

        if (meshFilter == null)
        {
            meshFilter = GetComponent<MeshFilter>();
            meshRenderer = GetComponent<MeshRenderer>();
        }

        if(lootBeam != null)
            Destroy(lootBeam);
        lootBeam = Instantiate(LootManager.GetLootBeamObject(newItem), transform.position, Quaternion.Euler(-90, 0, 0), modelObject.transform);

        try
        {
            meshFilter.mesh = newItem.GetItemMesh();
            meshRenderer.material = newItem.GetItemMaterial();
            itemCollider.sharedMesh = newItem.GetItemMesh();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error setting item mesh or material for {newItem.name}: {e.Message}");
        }

        if (newItem is Weapon weapon)
        {
            PickupName = weapon.weaponName;
            PickupDescription = weapon.weaponDescription;
        }
        else
        {
            PickupName = newItem.itemName;
            PickupDescription = newItem.itemDescription;
        }

    }

    public void LaunchItem(Vector3 direction, float force)
    {
        rb.AddForce(direction * force, ForceMode.Impulse);
    }

    public void SetInteraction(PlayerEntity player)
    {
        player.playerController.interactionTarget.SetValue(this);
        Debug.Log($"Setting interaction target to {this}");
    }
    public void SpawnPopup(PlayerEntity player)
    {
        player.SpawnPopupForPlayer(popup, transform, item);

    }

#if UNITY_EDITOR
    public Item itemToSwitchTo;
    public void DebugSetItem()
    {
        if (itemToSwitchTo == null)
        {
            Debug.LogError("Item to switch to is null");
            return;
        }
        item = itemToSwitchTo;
    }
#endif
}

#if UNITY_EDITOR
[CustomEditor(typeof(PickupableItem))]
public class PickupableItemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        PickupableItem pickupableItem = (PickupableItem)target;

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Debug", EditorStyles.boldLabel);

        if (GUILayout.Button("Set Item"))
        {
            pickupableItem.DebugSetItem();
        }
    }
}
#endif