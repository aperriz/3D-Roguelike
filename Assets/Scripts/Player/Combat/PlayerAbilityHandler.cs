using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAbilityHandler : NetworkBehaviour
{
    public List<string> friendlyTags = new(){ "Ally", "Player" };
    public List<string> enemyTags = new(){ "Enemy" };

    public PlayerController playerController;

    public void UseAbility(ActiveAbility ability)
    {
        if (ability == null)
        {
            Debug.LogError("Ability is null");
            return;
        }

        if (ability.aoe)
        {
            ActivateAOEAbility(ability);
        }
        else if (ability.isAura)
        {
            ActivateAuraAbility(ability);
        }
        else
        {
            ActivateSingleTargetAbility(ability);
        }
    }

    private void ActivateSingleTargetAbility(ActiveAbility ability)
    {

        if (ability == null)
        {
            Debug.LogError("Ability is null");
            return;
        }

        if (ability.aoe)
        {
            Debug.LogError("Ability is AOE, use ActivateAOEAbility instead");
            return;
        }

        if (!isServer)
        {
            CmdActivateSingleTargetAbility(ability);
            return;
        }

        // Applies effects to enemies if the ability targets enemies
        if (ability.targetEnemy)
        {
            Physics.Raycast(playerController.playerCamera.transform.position, playerController.playerCamera.transform.forward, out RaycastHit hit, ability.range, LayerMask.GetMask(enemyTags.ToArray()));
            
            if(hit.collider == null)
            {
                Debug.LogError("No enemy hit");
                return;
            }

            GameObject target = hit.collider.gameObject;

            if (target == null)
                return;

            GameManager.instance.levelManager.SpawnOnServer(Instantiate(ability.GetAbilityPrefab(), target.transform.position, Quaternion.identity));

            foreach (AbilityEffect effect in ability.effects)
            {
                effect.ApplyEffect(target, gameObject);
            }
        }

        // Applies effects to allies if the ability targets allies
        if (ability.targetAlly)
        {
            Physics.Raycast(playerController.playerCamera.transform.position, playerController.playerCamera.transform.forward, out RaycastHit hit, ability.range, LayerMask.GetMask(friendlyTags.ToArray()));
            GameObject target = hit.collider.gameObject;

            if (target == null)
                return;

            GameManager.instance.levelManager.SpawnOnServer(Instantiate(ability.GetAbilityPrefab(), target.transform.position, Quaternion.identity));

            foreach (AbilityEffect effect in ability.effects)
            {
                effect.ApplyEffect(target, gameObject);
            }

        }

        // Applies effects to self if the ability targets self
        if (ability.targetSelf)
        {
            GameManager.instance.levelManager.SpawnOnServer(Instantiate(ability.GetAbilityPrefab(), gameObject.transform.position, Quaternion.identity));

            foreach (AbilityEffect effect in ability.effects)
            {
                effect.ApplyEffect(gameObject, gameObject);
            }
        }

    }

    private void ActivateAOEAbility(ActiveAbility ability)
    {
        if (ability == null)
        {
            Debug.LogError("Ability is null");
            return;
        }

        if (!ability.aoe)
        {
            Debug.LogError("Ability is not AOE, use ActivateSingleTargetAbility instead");
            return;
        }

        if (!isServer)
        {
            CmdActivateAOEAbility(ability);
            return;
        }

        Physics.Raycast(playerController.playerCamera.transform.position, playerController.playerCamera.transform.forward, out RaycastHit hit, ability.range, ~LayerMask.GetMask("Weapon"));

        Vector3 target;

        if (hit.collider == null)
        {
            target = transform.position + (playerController.playerCamera.transform.forward * ability.range);
        }
        else
        {
            target = hit.point;
        }

        GameObject abilityObj = Instantiate(ability.GetAbilityPrefab(), target, Quaternion.identity);

        if (abilityObj == null)
        {
            Debug.LogError("Ability object is null");
            return;
        }

        GameManager.instance.levelManager.SpawnOnServer(abilityObj);
        abilityObj.GetComponent<PlayerAbilityObject>().SetUp(ability, this, friendlyTags, enemyTags);

    }

    private void ActivateAuraAbility(ActiveAbility ability)
    {
        if (ability == null)
        {
            Debug.LogError("Ability is null");
            return;
        }

        if (!ability.isAura)
        {
            Debug.LogError("Ability is not aura");
            return;
        }

        if (!isServer)
        {
            CmdActivateAuraAbility(ability);
            return;
        }

        if (ability.goesOnEnemy)
        {
            Physics.Raycast(playerController.playerCamera.transform.position, playerController.playerCamera.transform.forward, out RaycastHit hit, ability.range, LayerMask.GetMask(enemyTags.ToArray()));

            if (hit.collider == null)
            {
                Debug.LogError("No enemy hit");
                return;
            }

            GameObject target = hit.collider.gameObject;

            if (target == null)
                return;

            GameObject abilityObj = Instantiate(ability.GetAbilityPrefab(), target.transform.position, Quaternion.identity);
            if (abilityObj == null)
            {
                Debug.LogError("Ability object is null");
                return;
            }

            abilityObj.transform.SetParent(target.transform);
            abilityObj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            GameManager.instance.levelManager.SpawnOnServer(abilityObj);
            abilityObj.GetComponent<PlayerAbilityObject>().SetUp(ability, this, friendlyTags, enemyTags);

        }

        if (ability.goesOnAlly)
        {
            Physics.Raycast(playerController.playerCamera.transform.position, playerController.playerCamera.transform.forward, out RaycastHit hit, ability.range, LayerMask.GetMask(friendlyTags.ToArray()));
            GameObject target = hit.collider.gameObject;

            if (target == null)
                return;

            GameObject abilityObj = Instantiate(ability.GetAbilityPrefab(), target.transform.position, Quaternion.identity);
            if (abilityObj == null)
            {
                Debug.LogError("Ability object is null");
                return;
            }

            abilityObj.transform.SetParent(target.transform); 
            abilityObj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            GameManager.instance.levelManager.SpawnOnServer(abilityObj);
            abilityObj.GetComponent<PlayerAbilityObject>().SetUp(ability, this, friendlyTags, enemyTags);

        }

        if (ability.goesOnSelf)
        {
            GameObject abilityObj = Instantiate(ability.GetAbilityPrefab(), gameObject.transform.position, Quaternion.identity);
            if (abilityObj == null)
            {
                Debug.LogError("Ability object is null");
                return;
            }

            abilityObj.transform.SetParent(gameObject.transform);
            abilityObj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            GameManager.instance.levelManager.SpawnOnServer(abilityObj);
            abilityObj.GetComponent<PlayerAbilityObject>().SetUp(ability, this, friendlyTags, enemyTags);

        }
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
    private void CmdActivateSingleTargetAbility(ActiveAbility ability)
    {
        ActivateSingleTargetAbility(ability);
    }

    [Command(requiresAuthority = false)]
    private void CmdActivateAOEAbility(ActiveAbility ability)
    {
        ActivateAOEAbility(ability);
    }

    [Command(requiresAuthority = false)]
    private void CmdActivateAuraAbility(ActiveAbility ability)
    {
        ActivateAuraAbility(ability);
    }
}
