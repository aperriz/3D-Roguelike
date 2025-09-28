using UnityEngine;
using UnityEngine.UI;

public class PlayerActiveAbilityCooldownUI : MonoBehaviour
{
    public Image abilityIcon;
    public PlayerController playerController;

    void Update()
    {
        if (playerController == null || abilityIcon == null || playerController.classAbilityCooldown == default)
        {
            //Debug.LogError("PlayerActiveAbilityCooldownUI: Missing references!");
            return;
        }

        float remainingCooldown = playerController.classAbilityCooldown;
        float totalCooldown = playerController.currentAbility.cooldown;

        if (remainingCooldown > 0)
        {
            float progress = 1 - (remainingCooldown / totalCooldown);
            abilityIcon.fillAmount = Mathf.Clamp01(progress);

        }
        else
        {
            abilityIcon.fillAmount = 1; // Ability is ready
        }
    }
}