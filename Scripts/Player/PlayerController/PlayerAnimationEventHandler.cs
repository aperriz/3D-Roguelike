using Mirror;
using UnityEngine;

public class PlayerAnimationEventHandler : MonoBehaviour
{
    private void OnEnable()
    {
        GetComponent<NetworkAnimator>().enabled = true;
    }

    private void OnDisable()
    {
        GetComponent<NetworkAnimator>().enabled = false;
    }

    [SerializeField] private PlayerController player;
    public void Shoot()
    {
        switch (player.currentAction)
        {
            case "Attack":
                player.SpawnAttack();
                break;
            case "Ability 1":
                player.SpawnAbility1();
                break;
            case "Ability 2":
                player.SpawnAbility2();
                break;
            case "Ability 3":
                player.SpawnAbility3();
                break;
        }
    }

    public void Hit()
    {
        switch (player.currentAction)
        {
            case "Attack":
                player.SpawnAttack();
                break;
            case "Ability 1":
                player.SpawnAbility1();
                break;
            case "Ability 2":
                player.SpawnAbility2();
                break;
            case "Ability 3":
                player.SpawnAbility3();
                break;
        }
    }

    public void FootL()
    {

    }

    public void FootR()
    {

    }

    public void Land()
    {

    }

    private void OnAnimatorIK(int layerIndex)
    {
        player.AnimatorIKHandler(layerIndex);
    }
}
