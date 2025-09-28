using UnityEngine;

public class Item : ScriptableObject
{
    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    public string itemName;
    public string itemDescription;

    public float itemLootWeight;

    public string itemPrefabPath = "Items/";

    public ItemRarity rarity;

    public virtual GameObject GetItemPrefab()
    {
        var itemPrefab = Resources.Load<GameObject>(itemPrefabPath);
        return itemPrefab;
    }

    public virtual Material GetItemMaterial()
    {
        return GetItemPrefab().GetComponent<MeshRenderer>().sharedMaterial;
    }

    public virtual Mesh GetItemMesh()
    {
        return GetItemPrefab().GetComponent<MeshFilter>().sharedMesh;
    }
}
