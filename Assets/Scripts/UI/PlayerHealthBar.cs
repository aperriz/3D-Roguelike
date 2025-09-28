using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image healthBarFill;
    private PlayerEntity playerEntity;

    void Start()
    {
        // Find the correct PlayerEntity instance
        playerEntity = FindObjectOfType<PlayerEntity>();

        if (playerEntity != null)
        {
            // Subscribe to health update event
            playerEntity.OnHealthUpdated += UpdateHealth;
            UpdateHealth(playerEntity.health); // Initialize with current health
        }
        else
        {
            Debug.LogError("HealthBar: PlayerEntity not found!");
        }
    }

    public void UpdateHealth(int currentHealth)
    {
        if (healthBarFill == null)
        {
            Debug.LogError("HealthBarFill is NULL! Make sure the UI element is assigned.");
            return;
        }

        if (playerEntity == null)
        {
            Debug.LogError("PlayerEntity reference is NULL!");
            return;
        }

        float fillAmount = (float)currentHealth / playerEntity.maxHealth;
        healthBarFill.fillAmount = fillAmount;

        Debug.Log($"Updated health bar: {currentHealth}/{playerEntity.maxHealth} -> fillAmount = {fillAmount}");
    }
}