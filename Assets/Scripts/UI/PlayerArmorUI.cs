using UnityEngine;
using UnityEngine.UI;

public class ArmorUI : MonoBehaviour
{
    public Text armorText; // UI text reference
    private PlayerEntity playerEntity;

    void Start()
    {
        playerEntity = FindObjectOfType<PlayerEntity>();

        if (playerEntity != null)
        {
            playerEntity.OnArmorUpdated += UpdateArmorText; // Subscribe to armor updates
            UpdateArmorText(playerEntity.armor); // Display initial armor value
        }
        else
        {
            Debug.LogError("ArmorUI: PlayerEntity not found!");
        }
    }

    void UpdateArmorText(int armorValue)
    {
        if (armorText != null)
        {
            armorText.text = "" + armorValue;
        }
    }
}