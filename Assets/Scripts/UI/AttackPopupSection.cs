using TMPro;
using UnityEngine;

public class AttackPopupSection : MonoBehaviour
{
    [SerializeField] private TMP_Text header;
    [SerializeField] private TMP_Text cooldown;
    [SerializeField] private TMP_Text element;
    [SerializeField] private TMP_Text description;

    public void SetAttack(Attack attack)
    {
        header.text = attack.attackName;
        cooldown.text = attack.attackCooldown.ToString() + "s";
        element.text = attack.elementalType.ToString();
        description.text = attack.description;
    }

    public void SetAbility(ActiveAbility ability)
    {
        header.text = ability.abilityName;
        cooldown.text = ability.cooldown.ToString() + "s";
        element.text = "";
        description.text = ability.abilityDescription;
    }
}
