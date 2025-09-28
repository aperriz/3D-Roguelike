using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LootPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text rarityText;
    [SerializeField] private TMP_Text itemDescriptionText;
    [SerializeField] private TMP_Text classesText;

    [SerializeField] AttackPopupSection attackPopupSection;
    [SerializeField] AttackPopupSection abilityPopupSection;


    public void SetItem(PlayerWeapon weapon)
    {
        Debug.Log("[LootPopup] Setting item: " + weapon.weaponName + " " + weapon.rarity.ToString().ToLower().FirstCharacterToUpper() + " " + weapon.weaponDescription);
        itemNameText.text = weapon.weaponName;
        rarityText.text = weapon.rarity.ToString().ToLower().FirstCharacterToUpper();
        itemDescriptionText.text = weapon.weaponDescription;

        ParticleSystem.MinMaxGradient gradient = LootManager.GetLootBeamColor(weapon.rarity);

        itemNameText.color = gradient.gradient.colorKeys[0].color;
        rarityText.color = gradient.gradient.colorKeys[1].color;

        if (weapon.attack != null)
        {
            attackPopupSection.gameObject.SetActive(true);
            attackPopupSection.SetAttack(weapon.attack);
        }
        else
        {
            attackPopupSection.gameObject.SetActive(false);
        }

        if (weapon.activeAbility != null)
        {
            abilityPopupSection.gameObject.SetActive(true);
            abilityPopupSection.SetAbility(weapon.activeAbility);
        }
        else
        {
            abilityPopupSection.gameObject.SetActive(false);
        }
    }

    public void SetItem(Item item)
    {
        Debug.Log("[LootPopup] Setting item: " + item.itemName + " " + item.rarity.ToString().ToLower().FirstCharacterToUpper() + " " + item.itemDescription);
        if (item is PlayerWeapon weapon)
        {
            SetItem(weapon);
            return;
        }

        itemNameText.text = item.itemName;
        rarityText.text = item.rarity.ToString().ToLower().FirstCharacterToUpper();
        itemDescriptionText.text = item.itemDescription;

        ParticleSystem.MinMaxGradient gradient = LootManager.GetLootBeamColor(item.rarity);

        itemNameText.color = gradient.gradient.colorKeys[0].color;
        rarityText.color = gradient.gradient.colorKeys[1].color;

    }
}
