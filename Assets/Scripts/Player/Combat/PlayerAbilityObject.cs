using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Mirror;

public class PlayerAbilityObject : NetworkBehaviour
{

    private ActiveAbility abilityObject;
    private GameObject originObject;

    private List<string> friendlyTags = new(){ "Ally", "Player" };
    private List<string> enemyTags = new(){ "Enemy" };

    public readonly List<GameObject> validTargets = new();

    private bool setUp = false;

    public void SetUp(ActiveAbility ability, PlayerAbilityHandler origin, List<string> fTags, List<string> eTags)
    {
        if(ability == null)
        {
            Debug.LogError("Ability is null");
            return;
        }

        if(origin == null)
        {
            Debug.LogError("Origin is null");
            return;
        }

        if (fTags == null || fTags.Count == 0)
        {
            Debug.LogError("Friendly tags are null or empty");
            return;
        }

        if (eTags == null || eTags.Count == 0)
        {
            Debug.LogError("Enemy tags are null or empty");
            return;
        }

        if (!isServer)
        {
            CmdSetUp(ability, origin, fTags, eTags);
            return;
        }

        abilityObject = ability;
        friendlyTags = fTags;
        enemyTags = eTags;
        originObject = origin.gameObject;
        setUp = true;
        StartCoroutine(DestroyAfterLifetime(abilityObject.lifetime));

    }

    private IEnumerator TickAbility(float tickRate, GameObject target)
    {
        foreach (AbilityEffect effect in abilityObject.effects)
        {
            effect.ApplyEffect(target, originObject);
            Debug.Log($"Applied {effect} to {target.name}");
        }
        yield return new WaitForSecondsRealtime(tickRate);
        if (validTargets.Contains(target))
        {
            StartCoroutine(TickAbility(tickRate, target));
        }
        else
        {
            yield break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!setUp)
        {
            Debug.LogError("Ability object is not set up");
            return;
        }

        if (!isServer)
        {
            Debug.LogError("Not server");
            return;
        }

        Debug.Log($"Trigger enter: {other.gameObject.name}");

        if (abilityObject.targetEnemy)
        {
            if (enemyTags.Contains(other.tag))
            {
                validTargets.Add(other.gameObject);
                StartCoroutine(TickAbility(abilityObject.tickRate, other.gameObject));
                Debug.Log($"Added {other.gameObject.name} to valid targets");
                return;
            }
        }

        if (abilityObject.targetAlly)
        {
            if (friendlyTags.Contains(other.tag))
            {
                validTargets.Add(other.gameObject);
                StartCoroutine(TickAbility(abilityObject.tickRate, other.gameObject));
                Debug.Log($"Added {other.gameObject.name} to valid targets");
                return;
            }
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (!setUp)
        {
            Debug.LogError("Ability object is not set up");
            return;
        }

        if (!isServer)
        {
            Debug.LogError("Not server");
            return;
        }

        Debug.Log($"Trigger exit: {other.gameObject.name}");

        if (abilityObject.targetEnemy)
        {
            if (enemyTags.Contains(other.tag))
            {
                validTargets.Remove(other.gameObject);
                StopCoroutine(TickAbility(abilityObject.tickRate, other.gameObject));
                Debug.Log($"Removed {other.gameObject.name} from valid targets");
            }
        }

        if (abilityObject.targetAlly)
        {
            if (friendlyTags.Contains(other.tag))
            {
                validTargets.Remove(other.gameObject);
                StopCoroutine(TickAbility(abilityObject.tickRate, other.gameObject));
                Debug.Log($"Removed {other.gameObject.name} from valid targets");
            }
        }
    }

    private IEnumerator DestroyAfterLifetime(float life)
    {
        yield return new WaitForSecondsRealtime(life);
        NetworkServer.Destroy(gameObject);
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
    private void CmdSetUp(ActiveAbility ability, PlayerAbilityHandler origin, List<string> fTags, List<string> eTags)
    {
        SetUp(ability, origin, fTags, eTags);
    }
}