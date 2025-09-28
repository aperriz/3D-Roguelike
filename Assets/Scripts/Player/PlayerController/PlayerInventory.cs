using UnityEngine;
using Mirror;
using System.Linq;
using Player;
using Weapons;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using System.Collections;

[RequireComponent(typeof(PlayerController))]
public class PlayerInventory : NetworkBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject weaponSpawnPoint;

    [Header("Items")]
    [SyncVar(hook = nameof(OnPrimaryWeaponChanged))][SerializeField][ReadOnly] string primaryWeaponId;
    [SyncVar(hook = nameof(OnPotionChanged))][SerializeField][ReadOnly] string potionId;

    Potion potion;
    PlayerWeapon primaryWeapon;

    public GameObject weaponGameObject;
    [SerializeField] PlayerController playerController;

#if UNITY_EDITOR
    [Header("Debug")]
    [SerializeField] private PlayerWeapon weaponToSwitchTo;
    [SerializeField] private Potion potionToSwitchTo;
#endif

    private bool pendingWeaponChange = false;
    private PlayerWeapon pendingOldWeapon;
    private PlayerWeapon pendingNewWeapon;


    private bool CanSpawnItems => !playerController.ccc.MenuOpen;

    public void ConsumePotion()
    {
        if (potion == null)
        {
            return;
        }

        if (potion.Consume(playerController.playerEntity))
        {
            potion = null;
            potionId = null;
        }

    }

    /*
     * 
     * 
     * 
     * Setters
     * 
     *
     *
     */

    public void SetPrimaryWeapon(PlayerWeapon newValue, bool canBeNull = false)
    {
        if (newValue != null)
        {
            if (newValue.classes == null)
            {
                Debug.LogError("New weapon classes are null");
                return;
            }
        }
        else
        {
            if (canBeNull)
            {
                primaryWeapon = null;
                Debug.Log("Weapon set to null");
                return;
            }
            else
            {
                Debug.LogError("New weapon is null and canBeNull is false");
                return;
            }
        }

        if (!isServer && isLocalPlayer)
        {
            CmdSetPrimaryWeapon(newValue.weaponName, canBeNull);
            return;
        }

        if (newValue.classes.Contains(playerController.GetPlayerClass()))
        {
            primaryWeaponId = newValue.weaponName;
            primaryWeapon = newValue;
            Debug.Log("Setting weapon to " + newValue.weaponName);
        }
        else
        {
            Debug.LogErrorFormat($"Player class {playerController.GetPlayerClass()} cannot use weapon {newValue.weaponName}");
        }
    }

    public void SetPotion(Potion newValue)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSetPotion(newValue.potionName);
            return;
        }

        potionId = newValue?.potionName;
        potion = newValue;
    }

    private void Start()
    {
        if (pendingWeaponChange)
        {
            Debug.Log("Processing deferred weapon change.");
            HandlePrimaryWeaponChanged(pendingOldWeapon, pendingNewWeapon);
            pendingWeaponChange = false;
        }
    }

    /*
     * 
     * 
     * 
     * Getters
     * 
     *
     *
     */

    public PlayerWeapon GetPrimaryWeapon()
    {
        return primaryWeapon;
    }

    public Attack GetWeaponAttack()
    {
        return primaryWeapon.attack;
    }

    public ActiveAbility GetWeaponAbility()
    {
        return primaryWeapon.activeAbility;
    }

    public AnimatorTriggerSettings GetWeaponAttackAnimationSettings()
    {
        return primaryWeapon.attackTrigger;
    }

    public AnimatorTriggerSettings GetWeaponAbilityAnimationSettings()
    {
        return primaryWeapon.weaponAbilityTrigger;
    }

    public AttackType GetWeaponAttackType()
    {
        return primaryWeapon.attack.attackType;
    }

    public GameObject GetProjectilePrefab()
    {
        return GetWeaponAttackType() == AttackType.Ranged ? primaryWeapon.attack.projectilePrefab : null;
    }

    public Vector3 GetProjectileSpawnPoint()
    {
        return GetWeaponAttackType() == AttackType.Ranged ? primaryWeapon.attack.projectileSpawnPoint : Vector3.zero;
    }


    /*
     * 
     * 
     * 
     * Commands
     * 
     *
     *
     */

    [Command(requiresAuthority = false)]
    public void CmdSetPrimaryWeapon(string weaponName, bool canBeNull)
    {
        var newWeapon = WeaponDatabase.GetWeaponByName(weaponName); // YOU must create this lookup
        SetPrimaryWeapon(newWeapon, canBeNull);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetPotion(string potionName)
    {
        var newPotion = PotionDatabase.GetPotionByName(potionName); // YOU must create this lookup
        SetPotion(newPotion);
    }


    [Command(requiresAuthority = false)]
    private void CmdOnPrimaryWeaponChanged(string oldWeapon, string newWeapon)
    {
        OnPrimaryWeaponChanged(oldWeapon, newWeapon);
    }

    [Command(requiresAuthority = false)]
    private void CmdOnPotionChanged(string oldValue, string newValue)
    {
        OnPotionChanged(oldValue, newValue);
    }

    [Command(requiresAuthority = false)]
    private void CmdHandlePrimaryWeaponChanged(string oldWeapon, string newWeapon)
    {
        HandlePrimaryWeaponChanged(
            WeaponDatabase.GetWeaponByName(oldWeapon),
            WeaponDatabase.GetWeaponByName(newWeapon)
        );
    }

    [ClientRpc]
    private void RpcSetupMeleeComponents(string weaponName)
    {
        StartCoroutine(MeleeComponentDelay(weaponName));
    }

    private IEnumerator MeleeComponentDelay(string weaponName)
    {
        yield return new WaitUntil(() => weaponGameObject != null);

        var newWeapon = WeaponDatabase.GetWeaponByName(weaponName);
        if (newWeapon.attack.attackType == AttackType.Melee)
        {
            if (playerController == null || weaponSpawnPoint == null)
                yield break;

            playerController.pmc = weaponGameObject.GetComponent<PlayerMeleeController>();
            if (playerController.pmc == null)
            {
                yield break;
            }

            playerController.pmc.playerObject = gameObject;
            playerController.pmc.stats = newWeapon.attack;
            playerController.pmc.player = playerController.playerEntity;
        }
    }

    /*
     * 
     * 
     * 
     * Hooks
     * 
     *
     *
     */

    private void OnPrimaryWeaponChanged(string oldWeaponId, string newWeaponId)
    {
        if(!isServer)
            return;

        if (string.IsNullOrEmpty(newWeaponId))
        {
            primaryWeapon = null;
        }
        else
        {
            primaryWeapon = WeaponDatabase.GetWeaponByName(newWeaponId);
        }

        if (playerController == null || weaponSpawnPoint == null)
        {
            pendingWeaponChange = true;
            pendingOldWeapon = WeaponDatabase.GetWeaponByName(oldWeaponId);
            pendingNewWeapon = WeaponDatabase.GetWeaponByName(newWeaponId);
            return;
        }

        HandlePrimaryWeaponChanged(
            WeaponDatabase.GetWeaponByName(oldWeaponId),
            WeaponDatabase.GetWeaponByName(newWeaponId)
        );
    }


    private void HandlePrimaryWeaponChanged(PlayerWeapon oldWeapon, PlayerWeapon newWeapon)
    {
        if (!playerController.hasCharacter && !playerController.ccc.MenuOpen)
            return;

        if(!isServer)
        {
            CmdHandlePrimaryWeaponChanged(oldWeapon?.weaponName, newWeapon?.weaponName);
            return;
        }


        Debug.Log("Weapon changed from " + oldWeapon + " to " + newWeapon);

        if (oldWeapon != null)
        {
            if (weaponGameObject != null)
                NetworkServer.Destroy(weaponGameObject);

            if (CanSpawnItems)
                NetworkServer.Spawn(LootManager.SpawnLootItem(oldWeapon, transform.position + Vector3.up, Quaternion.identity, transform.forward, 5f));
        }

        if (newWeapon != null)
        {
            GameObject weaponPrefab = newWeapon.GetWeaponPrefab();

            if (weaponPrefab == null)
            {
                Debug.LogError("New weapon prefab is null");
                return;
            }

            Debug.Log("Instantiating new weapon: " + weaponPrefab.name);

            weaponGameObject = Instantiate(weaponPrefab, weaponSpawnPoint.transform);
            weaponGameObject.transform.parent = weaponSpawnPoint.transform;
            weaponGameObject.transform.localPosition = new Vector3(0, newWeapon.verticalOffset, 0);
            weaponGameObject.layer = LayerMask.NameToLayer("Weapon");
            NetworkServer.Spawn(weaponGameObject);

            playerController.SetupIK(newWeapon);

            RpcSetupMeleeComponents(newWeapon.weaponName);

            StartCoroutine(playerController.SwapWeapons(newWeapon));
        }
    }


    private void OnPotionChanged(string oldPotionId, string newPotionId)
    {
        if (string.IsNullOrEmpty(newPotionId))
        {
            potion = null;
        }
        else
        {
            potion = PotionDatabase.GetPotionByName(newPotionId);
        }
    }


    /*
     * 
     * 
     * 
     * Debug
     * 
     * 
     * 
     */
#if UNITY_EDITOR
    public void DebugSetWeapon()
    {
        if (!weaponToSwitchTo.classes.Contains(playerController.GetPlayerClass()))
            playerController.SetPlayerClass(weaponToSwitchTo.classes[0]);

        SetPrimaryWeapon(weaponToSwitchTo);
    }

    public void DebugSetPotion()
    {
        SetPotion(potionToSwitchTo);
    }

#endif
}

public static class WeaponDatabase
{
    private static List<PlayerWeapon> allWeapons;

    static WeaponDatabase()
    {
        // Load weapons from Addressables tag

        allWeapons = Addressables.LoadAssetsAsync<PlayerWeapon>("playerWeapon").WaitForCompletion().ToList();
    }

    public static PlayerWeapon GetWeaponByName(string name)
    {
        return allWeapons.FirstOrDefault(w => w.weaponName == name);
    }
}

public static class PotionDatabase
{
    private static List<Potion> allPotions;

    static PotionDatabase()
    {
        allPotions = Addressables.LoadAssetsAsync<Potion>("PotionSO").WaitForCompletion().ToList();
    }

    public static Potion GetPotionByName(string name)
    {
        return allPotions.FirstOrDefault(p => p.name == name);
    }
}
