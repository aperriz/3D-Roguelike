using Mirror;
using UnityEngine;
using Player;

public class PlayerAnimationController : NetworkBehaviour
{
    const int STOP_TRIGGER = 11;

    public Animator animator;

    private AnimatorTriggerSettings lastSettings;

    public bool IsMoving
    {
        get => animator.GetBool("Moving");
        set => SetMoving(value);
    }

    public bool Jumping
    {
        get => animator.GetInteger("Jumping") != 0 ;
        set { }
    }

    // Setters

    public void SetAnimatorEnabled(bool value)
    {
        animator.enabled = value;
    }

    public void SetTriggerNumber(int num)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSetTriggerNumber(num);
            return;
        }

        animator.SetInteger("TriggerNumber", num);
    }

    public void TriggerAnimator()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdTriggerAnimator();
            return;
        }

        animator.SetTrigger("Trigger");
    }

    public void StopLoopingAction()
    {
        if (!isServer)
        {
            CmdStopAttack();
            return;
        }

        animator.SetInteger("TriggerNumber", 9);
        animator.SetInteger("TriggerNumber", 11);
        animator.SetTrigger("Trigger");
    }

    public void SetMoving(bool value)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSetMoving(value);
            return;
        }
        animator.SetBool("Moving", value);
    }

    public void SetAnimatorSettings(AnimatorTriggerSettings settings, bool saveCurrent)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSetAnimatorSettings(settings, saveCurrent);
            return;
        }

        if (saveCurrent)
            lastSettings = GetCurrentAnimatorSettings();

        //Debug.Log("Setting animator settings");

        animator.SetInteger("Action", settings.actionID);
        animator.SetInteger("Weapon", settings.weaponID);
        animator.SetInteger("RightWeapon", settings.rightSide);
        animator.SetInteger("LeftWeapon", settings.leftSide);
        animator.SetInteger("Side", settings.side);
        animator.SetInteger("TriggerNumber", settings.triggerID);

    }

    public void SetSettingsToLastSettings()
    {
        SetAnimatorSettings(lastSettings, false);
    }

    // Getters

    public AnimatorTriggerSettings GetCurrentAnimatorSettings()
    {
        AnimatorTriggerSettings settings = new()
        {
            actionID = animator.GetInteger("Action"),
            weaponID = animator.GetInteger("Weapon"),
            rightSide = animator.GetInteger("RightWeapon"),
            leftSide = animator.GetInteger("LeftWeapon"),
            side = animator.GetInteger("Side"),
            triggerID = animator.GetInteger("TriggerNumber")
        };

        return settings;
    }

    // Network Command(requiresAuthority = false)s

    [Command(requiresAuthority = false)]
    private void CmdSetTriggerNumber(int num)
    {
        SetTriggerNumber(STOP_TRIGGER);
    }

    [Command(requiresAuthority = false)]
    private void CmdTriggerAnimator()
    {
        animator.SetTrigger("Trigger");
    }

    [Command(requiresAuthority = false)]
    private void CmdStopAttack()
    {
        SetTriggerNumber(STOP_TRIGGER);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetMoving(bool value)
    {
        animator.SetBool("Moving", value);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetAnimatorSettings(AnimatorTriggerSettings settings, bool saveCurrent)
    {
        SetAnimatorSettings(settings, saveCurrent);
    }

}
