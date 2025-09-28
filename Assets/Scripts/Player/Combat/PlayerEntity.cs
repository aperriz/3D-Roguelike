using Mirror;
using UnityEngine;
using UnityEngine.UI;
using System;

#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(PlayerController))]
public class PlayerEntity : Entity
{
    public PlayerController playerController;
    private PopupController popup;

    // Added health bar UI reference
    public Image healthBarFill;
    public event Action<int> OnHealthUpdated; // Event for health UI updates
    public event Action<int> OnArmorUpdated; // Event for armor UI updates
    //[SyncVar(hook = nameof(OnArmorChanged))] public int armor = 0;


    protected override void Start()
    {
        if (!isLocalPlayer)
            return;

        playerController = GetComponent<PlayerController>();

        LootManager.localPlayer = this;

        base.Start();
        Debug.Log("PlayerEntity Start");

        // Ensure health bar UI reference is correctly assigned
        healthBarFill = FindObjectOfType<HealthBar>()?.healthBarFill;

        // Fire initial armor update event
        OnArmorUpdated?.Invoke(base.armor);
    }

    public override void Die()
    {
        if (playerController == null)
        {
            Debug.LogError("PlayerController is NULL! Ensure it's assigned.");
            return;
        }

        base.Die();
        playerController.Die();
        NetworkedGameManager.instance.AddDeadPlayer(this);
    }

    public override void Revive()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdRevive();
            return;
        }

        Debug.Log("PlayerEntity Revive");

        if (!isDead)
            return;

        SetMaxHealth(100);
        health = maxHealth / 2;
        isDead = false;
        shield = 0;
        ResetMultipliers();
        playerController.Revive();
        NetworkedGameManager.instance.RemoveDeadPlayer(this);

        OnHealthUpdated?.Invoke(health);
        UpdateHealthBar();
        Debug.Log($"Reviving: Setting Health to {health}, Updating Health Bar.");
    }

    public override void OnHealthChanged(int oldValue, int newValue)
    {
        Debug.Log($"Health changed from {oldValue} to {newValue}");

        if (newValue <= 0)
        {
            isDead = true;
            Die();
        }

        OnHealthUpdated?.Invoke(newValue);
    }

    public override void OnArmorChanged(int oldArmor, int newArmor)
    {
        Debug.Log($"Armor changed from {oldArmor} to {newArmor}");

        // Fire armor update event so UI can update dynamically
        OnArmorUpdated?.Invoke(newArmor);
    }

    [Command] // Runs on the server
    void ModifyArmor(int armorChange)
    {
        armor += armorChange;
        Debug.Log($"Armor modified: New Armor = {armor}");

        // Ensure UI updates dynamically
        OnArmorUpdated?.Invoke(armor);
    }

    public override StatModifier ArmorModifierFlat
    {
        get
        {
            Debug.Log("ArmorModifierFlat getter called! Current Value: " + armorModifierFlat.Value);

            // Calculate the total displayed armor value
            int displayedArmor = Mathf.CeilToInt(armor + armorModifierFlat.Value);

            // Trigger the UI update
            OnArmorUpdated?.Invoke(displayedArmor);
            Debug.Log("Armor UI updated with new total armor value: " + displayedArmor);

            return armorModifierFlat;
        }
    }

    private void TriggerArmorUpdate()
    {
        int calculatedArmor = Mathf.CeilToInt((armor * ArmorModifierPercent.Value) + ArmorModifierFlat.Value);
        Debug.Log($"TriggerArmorUpdate() Called. Updated Armor Value: {calculatedArmor}");

        if (OnArmorUpdated != null)
        {
            Debug.Log("Firing OnArmorUpdated Event.");
            OnArmorUpdated.Invoke(calculatedArmor);
        }
        else
        {
            Debug.LogError("OnArmorUpdated is NULL! Ensure ArmorUI is subscribed.");
        }
    }



    void UpdateHealthBar()
    {
        if (healthBarFill == null)
        {
            Debug.LogError("HealthBarFill is NULL! Make sure the UI element is assigned.");
            return;
        }

        Debug.Log($"Updating health bar: Current Health = {base.health}, Max Health = {base.maxHealth}");

        float fillAmount = (float)base.health / base.maxHealth;
        Debug.Log($"Calculated fillAmount: {fillAmount}");

        healthBarFill.fillAmount = fillAmount;
    }

    public override void TakeDamage(AbilityEffect effect, GameObject originObject, StatModifier damageMultiplier, StatModifier damageFlatAddition)
    {
        base.TakeDamage(effect, originObject, damageMultiplier, damageFlatAddition);
        Debug.LogFormat("Player took {0} damage from {1}", effect.value, originObject.name);

        UpdateHealthBar();
    }

    public override void TakeDamage(Attack attack, GameObject originObject, StatModifier damageMultiplier, StatModifier damageFlatAddition)
    {
        base.TakeDamage(attack, originObject, damageMultiplier, damageFlatAddition);
        Debug.LogFormat("Player took {0} damage from {1}", attack.damage, originObject.name);

        UpdateHealthBar();
    }

    public void SpawnObjectForPlayer(GameObject gameObject, Transform location, Transform parent)
    {
        Instantiate(gameObject, location.position, location.rotation, parent);
    }

    public PopupController SpawnPopupForPlayer(GameObject gameObject, Transform location, IInteractable source)
    {
        popup = Instantiate(gameObject, location.position, location.rotation).GetComponent<PopupController>();
        return popup;
    }

    public void SpawnPopupForPlayer(GameObject gameObject, Transform location, Item item)
    {
        popup = Instantiate(gameObject, location.position, location.rotation).GetComponent<PopupController>();
        popup.GetComponent<LootPopup>().SetItem(item);
        popup.SetPostText("to pick up");
        popup.SetButtonText(GameManager.instance.GetBinding("Interact"));
    }

    public void DestroyPopupForPlayer()
    {
        if (popup == null)
        {
            Debug.Log("Popup is null");
            return;
        }
        Debug.Log("Destroying popup");
        Destroy(popup.gameObject);
    }

    public void SpawnObjectForPlayer(GameObject gameObject)
    {
        Instantiate(gameObject);
    }

    [Command]
    protected override void CmdRevive()
    {
        Revive();
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(PlayerEntity))]
public class PlayerEntityEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        PlayerEntity playerEntity = (PlayerEntity)target;

        if (GUILayout.Button("Die"))
        {
            playerEntity.Die();
        }

        if (GUILayout.Button("Revive"))
        {
            playerEntity.Revive();
        }
    }
}
#endif