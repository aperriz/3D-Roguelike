using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using static Item;
using System.Threading.Tasks;
using Unity.VisualScripting;

[Singleton]
public class LootManager : MonoBehaviour
{
    // Rarity gradients for loot beam colors
    private static ParticleSystem.MinMaxGradient commonGradient = CreateGradient(new Color32(255, 255, 255, 1), new Color32(255, 255, 255, 0));
    private static ParticleSystem.MinMaxGradient uncommonGradient = CreateGradient(new Color32(111, 255, 43, 1), new Color32(0, 255, 23, 0));
    private static ParticleSystem.MinMaxGradient rareGradient = CreateGradient(new Color32(0, 255, 255, 1), new Color32(0, 123, 255, 0));
    private static ParticleSystem.MinMaxGradient epicGradient = CreateGradient(new Color32(255, 114, 255, 1), new Color32(255, 0, 255, 0));
    private static ParticleSystem.MinMaxGradient legendaryGradient = CreateGradient(new Color32(255, 205, 0, 1), new Color32(255, 138, 0, 0));

    // All possible loot items
    private static HashSet<Item> possibleLootItems = new();

    // Loot items categorized by rarity
    private static HashSet<Item> commonItems = new();
    private static HashSet<Item> uncommonItems = new();
    private static HashSet<Item> rareItems = new();
    private static HashSet<Item> epicItems = new();
    private static HashSet<Item> legendaryItems = new();

    // Prefab for loot beam
    private static GameObject commonLootBeamPrefab;
    private static GameObject uncommonLootBeamPrefab;
    private static GameObject rareLootBeamPrefab;
    private static GameObject epicLootBeamPrefab;
    private static GameObject legendaryLootBeamPrefab;

    public static PlayerEntity localPlayer;

    // Odds for each rarity
    private static float t = 0;
    private static int lastLevel = 0;

    private static float currentCommonOdds = 0;
    private static float currentUncommonOdds = 0;
    private static float currentRareOdds = 0;
    private static float currentEpicOdds = 0;

    private static GameObject pickupPrefab;

    public static List<GameObject> potionPrefabs = new();


    static LootManager()
    {
        Initialize();
    }

    private static async void Initialize()
    {
        await AddToLootList("loot");
        AssignRarities();

        var handle = Addressables.LoadAssetsAsync<GameObject>("lootBeam", null);
        var prefabs = await handle.Task;

        foreach (var prefab in prefabs)
        {
            if (prefab.name.ToLower() == "loot beam common")
                commonLootBeamPrefab = prefab;
            else if (prefab.name.ToLower() == "loot beam uncommon")
                uncommonLootBeamPrefab = prefab;
            else if (prefab.name.ToLower() == "loot beam rare")
                rareLootBeamPrefab = prefab;
            else if (prefab.name.ToLower() == "loot beam epic")
                epicLootBeamPrefab = prefab;
            else if (prefab.name.ToLower() == "loot beam legendary")
                legendaryLootBeamPrefab = prefab;
            else
                Debug.LogError($"Unknown loot beam prefab: {prefab.name}");
        }

        handle = Addressables.LoadAssetsAsync<GameObject>("pickup", null);
        prefabs = await handle.Task;

        if (prefabs.Count > 0)
            pickupPrefab = prefabs[0];

        handle = Addressables.LoadAssetsAsync<GameObject>("potion", null);
        prefabs = await handle.Task;

        if(prefabs == null)
        {
            return;
        }

        if (prefabs.Count > 0)
            potionPrefabs.AddRange(prefabs);

        Debug.Log("[LootManager]: LootManager initialized.");
    }

    /// <summary>
    /// Adds all Item class addressables tagged with tag 'addressableTag' to the loot list
    /// </summary>
    /// <param name="addressableTag"></param>
    public async static Task AddToLootList(string addressableTag)
    {
        int count = 0;

        // Validate the addressableTag
        if (string.IsNullOrEmpty(addressableTag))
        {
            //Debug.LogError("Addressable tag is null or empty.");
            return;
        }

        try
        {
            var handle = Addressables.LoadAssetsAsync<Item>(addressableTag, null);
            var result = await handle.Task;

            if (result == null || result.Count == 0)
            {
                //Debug.LogError($"No items found with addressable label '{addressableTag}'.");
                return;
            }

            possibleLootItems.AddRange(result);
            count += result.Count;

        }
        catch (System.Exception)
        {
            //Debug.LogError($"Failed to load addressable assets with tag '{addressableTag}': {e.Message}");
        }

        if (count == 0)
        {
            //Debug.LogError($"No items found with addressable tag '{addressableTag}'.");
            return;
        }
        //Debug.Log($"Loaded {count} items with addressable tag '{addressableTag}'.");
    }

    private static void AssignRarities()
    {
        int commons = 0;
        int uncommons = 0;
        int rares = 0;
        int epics = 0;
        int legendaries = 0;

        foreach (Item item in possibleLootItems)
        {
            switch (item.rarity)
            {
                case ItemRarity.Common:
                    commonItems.Add(item);
                    commons++;
                    break;
                case ItemRarity.Uncommon:
                    uncommonItems.Add(item);
                    uncommons++;
                    break;
                case ItemRarity.Rare:
                    rareItems.Add(item);
                    rares++;
                    break;
                case ItemRarity.Epic:
                    epicItems.Add(item);
                    epics++;
                    break;
                case ItemRarity.Legendary:
                    legendaryItems.Add(item);
                    legendaries++;
                    break;
            }
        }

        //Debug.Log($"Assigned {commons} common, {uncommons} uncommon, {rares} rare, {epics} epic, and {legendaries} legendary items.");
        //Debug.Log($"Total Common Items: {commonItems.Count}");
        //Debug.Log($"Total Uncommon Items: {uncommonItems.Count}");
        //Debug.Log($"Total Rare Items: {rareItems.Count}");
        //Debug.Log($"Total Epic Items: {epicItems.Count}");
        //Debug.Log($"Total Legendary Items: {legendaryItems.Count}");
    }

    public static bool RemoveItemFromLootList(Item item)
    {
        if (item == null)
        {
            //Debug.LogError("Item is null.");
            return false;
        }

        if (!possibleLootItems.Contains(item))
        {
            //Debug.LogError("Item not found in possible loot items.");
            return false;
        }

        commonItems.Remove(item);
        uncommonItems.Remove(item);
        rareItems.Remove(item);
        epicItems.Remove(item);
        legendaryItems.Remove(item);

        return possibleLootItems.Remove(item);
    }

    public static Item GetRandomItem()
    {
        if (lastLevel != GameManager.instance.level)
        {
            UpdateOdds();
        }

        float randomValue = Mathf.Floor(Random.Range(0f, 100f));
        ItemRarity rarity;

        if (randomValue < currentCommonOdds)
            rarity = ItemRarity.Common;
        else if (randomValue < currentCommonOdds + currentUncommonOdds)
            rarity = ItemRarity.Uncommon;
        else if (randomValue < currentCommonOdds + currentUncommonOdds + currentRareOdds)
            rarity = ItemRarity.Rare;
        else if (randomValue < currentCommonOdds + currentUncommonOdds + currentRareOdds + currentEpicOdds)
            rarity = ItemRarity.Epic;
        else
            rarity = ItemRarity.Legendary;

        //Debug.Log($"Random Value: {randomValue}, Rarity: {rarity}");

        return GetRandomItemFromSet(GetItemSetByRarity(rarity));
    }

    private static HashSet<Item> GetItemSetByRarity(ItemRarity rarity)
    {
        if (rarity == ItemRarity.Common && commonItems.Count == 0)
            UpdateOdds();

        HashSet<Item> itemSet = rarity switch
        {
            ItemRarity.Common => commonItems,
            ItemRarity.Uncommon => uncommonItems,
            ItemRarity.Rare => rareItems,
            ItemRarity.Epic => epicItems,
            ItemRarity.Legendary => legendaryItems,
            _ => null,
        };

        //Debug.Log($"Item set for {rarity}: {itemSet?.Count} items.");

        //Debug.Log($"Commons: {commonItems.Count}");
        //Debug.Log($"Uncommons: {uncommonItems.Count}");
        //Debug.Log($"Rares: {rareItems.Count}");
        //Debug.Log($"Epics: {epicItems.Count}");
        //Debug.Log($"Legendaries: {legendaryItems.Count}");

        if (itemSet == null || itemSet.Count == 0)
        {
            //Debug.LogError($"No items found for rarity {rarity}.");
            return null;
        }

        return itemSet;
    }

    private static Item GetRandomItemFromSet(HashSet<Item> itemSet)
    {
        if (itemSet == null)
        {
            //Debug.LogError("Item set is null.");
            return null;
        }

        if (itemSet.Count == 0)
        {
            //Debug.LogError("Item set is empty.");
            return null;
        }

        int randomIndex = Random.Range(0, itemSet.Count);
        foreach (Item item in itemSet)
        {
            if (randomIndex-- == 0)
            {
                return item;
            }
        }

        return null;
    }

    public static GameObject GetLootBeamObject(Item item)
    {
        return item.rarity switch
        {
            ItemRarity.Common => commonLootBeamPrefab,
            ItemRarity.Uncommon => uncommonLootBeamPrefab,
            ItemRarity.Rare => rareLootBeamPrefab,
            ItemRarity.Epic => epicLootBeamPrefab,
            ItemRarity.Legendary => legendaryLootBeamPrefab,
            _ => null,
        };
    }

    public static ParticleSystem.MinMaxGradient GetLootBeamColor(ItemRarity rarity)
    {
        return rarity switch
        {
            ItemRarity.Common => commonGradient,
            ItemRarity.Uncommon => uncommonGradient,
            ItemRarity.Rare => rareGradient,
            ItemRarity.Epic => epicGradient,
            ItemRarity.Legendary => legendaryGradient,
            _ => commonGradient,
        };
    }

    public static void ResetVariables()
    {
        possibleLootItems.Clear();
        commonItems.Clear();
        uncommonItems.Clear();
        rareItems.Clear();
        epicItems.Clear();
        legendaryItems.Clear();
    }

    private static void UpdateOdds()
    {
        t = (GameManager.instance.level - 1) / 10f;
        lastLevel = GameManager.instance.level;


        UpdateCommonOdds();
        UpdateUncommonOdds();
        UpdateRareOdds();
        UpdateEpicOdds();
    }

    private static void UpdateCommonOdds()
    {
        currentCommonOdds = Mathf.Lerp(80f, 1f, Mathf.Pow(t, 1.5f));
        //Debug.Log($"Current Common Odds: {currentCommonOdds}");
    }

    private static void UpdateUncommonOdds()
    {
        currentUncommonOdds = 12f + 108f * Mathf.Sin(Mathf.Clamp01((t - 0.15f) / 0.5f) * Mathf.PI);
        //Debug.Log($"Current Uncommon Odds: {currentUncommonOdds}");
    }

    private static void UpdateRareOdds()
    {
        float rare = Mathf.Clamp01((t - 0.3f) / 0.5f);
        rare = 5f + 105f * Mathf.Pow(rare, 2f);
        currentRareOdds = rare;
        //Debug.Log($"Current Rare Odds: {currentRareOdds}");
    }

    private static void UpdateEpicOdds()
    {
        float epic = Mathf.Clamp01((t - 0.6f) / 0.4f);
        epic = 5f + 50f * Mathf.Pow(epic, 1.5f);
        currentEpicOdds = epic;
        //Debug.Log($"Current Epic Odds: {currentEpicOdds}");
    }

    private static ParticleSystem.MinMaxGradient CreateGradient(Color32 startColor, Color32 endColor)
    {
        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
            new (startColor, 0f),
            new (endColor, 1f)
            },
            new GradientAlphaKey[]
            {
            new (startColor.a / 255f, 0f),
            new (endColor.a / 255f, 1f)
            }
        );

        return new ParticleSystem.MinMaxGradient(gradient);
    }

    public static GameObject SpawnLootItem(Item item, Vector3 position, Quaternion rotation, Vector3 throwDir, float throwForce = 0f)
    {
        if (item == null)
        {
            return null;
        }

        GameObject lootItem = Instantiate(pickupPrefab, position, rotation);

        // Auto-register before spawning
        NetworkPrefabRegistrar.RegisterPrefab(pickupPrefab);

        lootItem.GetComponent<PickupableItem>().item = item;
        lootItem.GetComponent<PickupableItem>().LaunchItem(throwDir, throwForce);

        return lootItem;
    }

}
