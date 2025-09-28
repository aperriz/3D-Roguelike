using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAbilityHandler : NetworkBehaviour
{
    public Ability abilityObject;

    private HashSet<GameObject> affectedObjects = new HashSet<GameObject>();

    public GameObject target;

    public void ActivateAbility()
    {
        // Applies effects to enemies if the ability targets enemies
        if (abilityObject.targetEnemy)
        {
            if (!abilityObject.aoe)
            {
                if (target == null)
                    return;

                foreach (AbilityEffect effect in abilityObject.effects)
                {
                    effect.ApplyEffect(target, gameObject);
                }
            }
        }

        // Applies effects to allies if the ability targets allies
        if (abilityObject.targetAlly)
        {
            if (!abilityObject.aoe)
            {
                if (target == null)
                    return;

                foreach (AbilityEffect effect in abilityObject.effects)
                {
                    effect.ApplyEffect(target, gameObject);
                }
            }
        }

        // Applies effects to self if the ability targets self
        if (abilityObject.targetSelf)
        {
            foreach (AbilityEffect effect in abilityObject.effects)
            {
                effect.ApplyEffect(target, gameObject);
            }
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if(!abilityObject.aoe || affectedObjects.Contains(collision.gameObject))
            return;


        if (abilityObject.targetEnemy)
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                if (!affectedObjects.Contains(collision.gameObject))
                {
                    foreach (AbilityEffect effect in abilityObject.effects)
                    {
                        effect.ApplyEffect(collision.gameObject, gameObject);
                    }
                    affectedObjects.Add(collision.gameObject);
                }
            }
        }

        if (abilityObject.targetAlly)
        {
            if (collision.gameObject.CompareTag("Ally") || collision.gameObject.CompareTag("Player"))
            {
                if (!affectedObjects.Contains(collision.gameObject))
                {
                    foreach (AbilityEffect effect in abilityObject.effects)
                    {
                        effect.ApplyEffect(collision.gameObject, gameObject);
                    }
                    affectedObjects.Add(collision.gameObject);
                }
            }
        }

    }
}
