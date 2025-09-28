using Mirror;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class PlayerAnimationEventHandler : MonoBehaviour
{

    public AudioClip[] footstepSounds;

    private void Awake()
    {
        footstepSounds = Addressables.LoadAssetsAsync<AudioClip>("Footsteps", null).Result.ToArray();
    }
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
        }
    }

    public void Hit()
    {
        if(player.pmc != null)
        {
            player.pmc.ResetAttack();
        }
    }

    public void FootL()
    {
        AudioSource.PlayClipAtPoint(footstepSounds[Random.Range(0, footstepSounds.Length)], transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
    }

    public void FootR()
    {
        AudioSource.PlayClipAtPoint(footstepSounds[Random.Range(0, footstepSounds.Length)], transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
    }

    public void Land()
    {
        AudioSource.PlayClipAtPoint(footstepSounds[Random.Range(0, footstepSounds.Length)], transform.position, AudioManager.SfxVolume * AudioManager.MasterVolume);
    }

    private void OnAnimatorIK(int layerIndex)
    {
        player.AnimatorIKHandler(layerIndex);
    }
}
