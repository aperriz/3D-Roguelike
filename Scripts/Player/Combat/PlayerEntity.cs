using UnityEngine;

public class PlayerEntity : Entity
{
    public override void TakeDamage(AbilityEffect effect, GameObject originObject)
    {
        base.TakeDamage(effect, originObject);
        Debug.LogFormat("Player took {0} damage from {1}", effect.value, originObject.name);
    }

    public override void TakeDamage(Attack attack, GameObject originObject)
    {
        base.TakeDamage(attack, originObject);
        Debug.LogFormat("Player took {0} damage from {1}", attack.damage, originObject.name);
    }
}
