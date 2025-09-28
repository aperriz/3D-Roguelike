using Mirror;
using UnityEngine;
using System.Collections;
using EnemyHelpers;
using UnityEngine.AddressableAssets;
using System.Linq;

[RequireComponent(typeof(Enemy), typeof(Animator))]
public class EnemyAnimationController : NetworkBehaviour
{
    Enemy enemy;
    public Animator anim;

    private float attackAnimLength = 0;
    public int weaponID;

    public AudioClip[] footSteps;

    private void Start()
    {
        anim = GetComponent<Animator>();
        enemy = GetComponent<Enemy>();
        footSteps = Addressables.LoadAssetsAsync<AudioClip>("Footsteps", null).WaitForCompletion().ToArray();
    }

    public void SetSpeed(Vector3 dir)
    {
        Vector3 normalized = dir.normalized;

        anim.SetFloat("Velocity X", normalized.x);
        anim.SetFloat("Velocity Z", normalized.z);

        anim.SetBool("Moving", Mathf.Abs(normalized.x) >= 0.05 || Mathf.Abs(normalized.z) >= 0.05);

    }

    public void FootL()
    {
        AudioSource.PlayClipAtPoint(footSteps[Random.Range(0, footSteps.Length)], transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
    }

    public void FootR()
    {
        AudioSource.PlayClipAtPoint(footSteps[Random.Range(0, footSteps.Length)], transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
    }

    public void Attack()
    {
        SetAnimatorParameters(enemy.attackAnimSettings);

    }

    private void SetAnimatorParameters(EnemyAnimationSettings settings)
    {
        anim.SetInteger("Action", settings.needsActionID ? settings.actionID : 0);
        anim.SetInteger("RightWeapon", settings.rightSide);
        anim.SetInteger("LeftWeapon", settings.leftSide);
        anim.SetInteger("Side", settings.needsSide ? settings.side : 0);
        anim.SetInteger("TriggerNumber", settings.triggerID);
        anim.SetInteger("Weapon", weaponID);

        if (settings != enemy.idleAnimSettings)
        {
            TriggerAnimator();
            StartCoroutine(CheckIfAnimationBroke(settings, settings.looping ? settings.GetLoopingAnimationLength() : settings.GetAnimationLength(), enemy.idleAnimSettings));
        }
    }

    public EnemyAnimationSettings GetAnimatorSettings()
    {
        return new EnemyAnimationSettings
        {
            actionID = anim.GetInteger("Action"),
            rightSide = anim.GetInteger("RightWeapon"),
            leftSide = anim.GetInteger("LeftWeapon"),
            side = anim.GetInteger("Side"),
            triggerID = anim.GetInteger("TriggerNumber"),
        };
    }

    private void TriggerAnimator()
    {
        anim.SetTrigger("Trigger");
    }

    public float GetAttackAnimationLength()
    {
        return attackAnimLength;
    }

    public void PlayHit()
    {
        SetAnimatorParameters(enemy.hitAnimSettings);
    }

    public void PlayIdle()
    {
        SetAnimatorParameters(enemy.idleAnimSettings);
    }

    public void PlayDeath()
    {
        SetAnimatorParameters(enemy.deathAnimSettings);
        StopAllCoroutines();

    }

    private void Update()
    {
        if (enemy.isDead)
        {
            if (GetAnimatorSettings().triggerID != enemy.deathAnimSettings.triggerID && !anim.GetCurrentAnimatorClipInfo(0)[0].clip.name.Contains("Death"))
            {
                SetAnimatorParameters(enemy.deathAnimSettings);
                return;
            }
        }

        if ((anim.GetCurrentAnimatorStateInfo(0).IsName("Attacks") || anim.GetCurrentAnimatorStateInfo(0).IsName("Left") || anim.GetCurrentAnimatorStateInfo(0).IsName("Right")) 
            && anim.GetInteger("Action") != enemy.attackAnimSettings.actionID)
        {
            PlayIdle();
        }
    }

    private void StopLoopingAction()
    {
        anim.SetInteger("TriggerNumber", 11);
    }

    /*
     * 
     * 
     * 
     * Coroutines
     * 
     * 
     * 
     */

    private IEnumerator CheckIfAnimationBroke(EnemyAnimationSettings inputSettings, float delay, EnemyAnimationSettings expectedSettings)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (inputSettings.looping)
        {
            StopLoopingAction();
            yield return new WaitForSecondsRealtime(inputSettings.GetAnimationLength() - inputSettings.GetLoopingAnimationLength());
        }

        if (GetAnimatorSettings() != expectedSettings)
        {
            Debug.Log("Animation broke, setting back to idle");
            SetAnimatorParameters(enemy.idleAnimSettings);
            enemy.ResetAnimation();
        }
    }

}
