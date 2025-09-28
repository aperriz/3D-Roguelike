using Mirror;
using RPGCharacterAnims;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using PlayerClassEnum = Player.PlayerEnums.PlayerClassEnum;

// Controls player actions
[RequireComponent(typeof(PlayerInputController)), RequireComponent(typeof(PlayerAnimationController)),
    RequireComponent(typeof(InputHandler)), RequireComponent(typeof(CharacterController))]
public class PlayerController : NetworkBehaviour
{
    [SyncVar] private bool readyToAttack = true;
    [SyncVar] private bool ability1Ready = true;
    [SyncVar] private bool ability2Ready = true;
    [SyncVar] private bool ability3Ready = true;

    [SyncVar(hook = nameof(OnClassChanged))] private byte _playerClass = 32;
    [SyncVar(hook = nameof(OnWeaponChanged))] public PlayerWeapon primaryWeapon;
    [SerializeField] private PlayerInputController inputController;
    [SerializeField] private IKHands ikHands;

    //[SyncVar] private GameObject syncedWeaponGameObject; 
    private GameObject weaponGameObject;
    private GameObject activeWeaponSpawnPoint;


    [Header("Human Attachment Objects")]
    [SerializeField] private GameObject humanHeadAttachment;
    [SerializeField] private GameObject humanWeaponSpawnPoint;
    [SerializeField] private GameObject humanLeftHand;

    [Header("Dwarf Attachment Objects")]
    [SerializeField] private GameObject dwarfHeadAttachment;
    [SerializeField] private GameObject dwarfWeaponSpawnPoint;
    [SerializeField] private GameObject dwarfLeftHand;

    [Header("Starter Weapons")]
    [SerializeField] private PlayerWeapon startingMageWeapon;
    [SerializeField] private PlayerWeapon startingWarriorWeapon;
    [SerializeField] private PlayerWeapon startingRogueWeapon;
    [SerializeField] private PlayerWeapon startingClericWeapon;
    [SerializeField] private PlayerWeapon startingPaladinWeapon;

    [Header("Player Components")]
    [SerializeField] private GameObject startCamera;
    [SerializeField] private Animator dwarfAnimator;
    [SerializeField] private Animator humanAnimator;
    [SerializeField] private GameObject dwarfAim;
    [SerializeField] private GameObject humanAim;
    [SerializeField] private GameObject activeAim;

    [Header("Player Bodies")]
    [SerializeField] private GameObject humanBodyObject;
    [SerializeField] private GameObject dwarfBodyObject;
    [SerializeField] private GameObject humanHeadObject;
    [SerializeField] private GameObject dwarfHeadObject;

    private GameObject neckObject;

    [Header("Animation Settings")]
    [SerializeField] private PlayerAnimationController animationController;
    [SyncVar] public string currentAction;

    private Player.AnimatorTriggerSettings lastSettings;
    private PlayerMeleeController pmc;

    [Header("Testing Parameters")]
    [SerializeField] private PlayerClassEnum startingClass = PlayerClassEnum.MAGE;

    private NetworkTransformReliable networkTransform;

    private void Start()
    {
        humanBodyObject.SetActive(false);
        dwarfBodyObject.SetActive(false);
        networkTransform = GetComponent<NetworkTransformReliable>();
    }

    private void OnEnable()
    {
        neckObject = humanHeadObject.transform.parent.gameObject;

    }

    /*
     * 
     * 
     * 
     *  Player Actions
     * 
     * 
     * 
     */

    public void SetPlayerClass(PlayerClassEnum playerClass)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSetPlayerClass(playerClass);
            return;
        }

        _playerClass = (byte)playerClass;
    }

    public PlayerClassEnum GetPlayerClass()
    {
        return (PlayerClassEnum)_playerClass;
    }


    public void SetPrimaryWeapon(PlayerWeapon weapon)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSetPrimaryWeapon(weapon);
            return;
        }

        if (weapon.classes.Contains(GetPlayerClass()))
        {
            primaryWeapon = weapon;
        }
        else
        {
            Debug.LogErrorFormat($"Player class {GetPlayerClass()} cannot use weapon {weapon.weaponName}");
        }
    }

    public PlayerWeapon GetPrimaryWeapon()
    {
        return primaryWeapon;
    }

    public void TriggerAnimator()
    {
        if (!isServer && isLocalPlayer)
        {
            animationController.TriggerAnimator();
            return;
        }

        animationController.SetMoving(false);
        animationController.TriggerAnimator();
    }

    /*
     * 
     * 
     * 
     *  Attacks and Abilities
     * 
     * 
     * 
     */

    public void PrimaryAttack()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdPrimaryAttack();
            return;
        }

        if (readyToAttack && !animationController.animator.GetBool("Moving"))
        {
            readyToAttack = false;
            animationController.SetAnimatorSettings(primaryWeapon.attackTrigger, true);
            animationController.TriggerAnimator();
            currentAction = "Attack";

            StartCoroutine(Attack());

        }
    }

    public void UseAbillity1()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdUseAbillity1();
            return;
        }

        if (ability1Ready)
        {
            animationController.SetAnimatorSettings(primaryWeapon.ability1Trigger, true);
            animationController.TriggerAnimator();
            ability1Ready = false;

            currentAction = "Ability 1";

            StartCoroutine(Ability1Cooldown());
        }
    }

    public void UseAbillity2()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdUseAbillity2();
            return;
        }

        if (ability2Ready)
        {
            animationController.SetAnimatorSettings(primaryWeapon.ability2Trigger, true);
            animationController.TriggerAnimator();
            ability2Ready = false;

            currentAction = "Ability 2";

            StartCoroutine(Ability2Cooldown());
        }
    }

    public void UseAbillity3()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdUseAbillity3();
            return;
        }

        if (ability3Ready)
        {
            animationController.SetAnimatorSettings(primaryWeapon.ability3Trigger, true);
            animationController.TriggerAnimator();
            ability3Ready = false;

            currentAction = "Ability 3";

            StartCoroutine(Ability3Cooldown());
        }
    }

    public void SpawnAttack()
    {

        if (!isServer && isLocalPlayer)
        {
            CmdSpawnAttack();
            return;
        }

        //Debug.Log("Spawning Attack");
        //Debug.Log(weaponGameObject);

        if (primaryWeapon.attack.attackType == Weapons.AttackType.Ranged)
        {
            GameObject projectile = Instantiate(primaryWeapon.attack.projectilePrefab, new Vector3(0, -100000, 0), Quaternion.identity, weaponGameObject.transform);
            projectile.GetComponent<PlayerProjectile>().playerObject = gameObject;
            projectile.transform.localPosition = primaryWeapon.attack.projectileSpawnPoint;
            projectile.transform.LookAt(activeAim.transform);


            projectile.transform.parent = null;
            NetworkServer.Spawn(projectile);
        }
        else
        {
            if (pmc != null)
                pmc.PlayAttackSound();
        }
    }

    public void SpawnAbility1()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSpawnAbility1();
            return;
        }

        Debug.Log("Spawning Ability 1");
    }

    public void SpawnAbility2()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSpawnAbility2();
            return;
        }

        Debug.Log("Spawning Ability 2");
    }

    public void SpawnAbility3()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdSpawnAbility3();
            return;
        }

        Debug.Log("Spawning Ability 3");
    }

    public void SetRace(string race)
    {
        if (!isServer && isLocalPlayer)
            return;

        if (race == "Human")
        {
            humanBodyObject.SetActive(true);
            dwarfBodyObject.SetActive(false);

            activeAim = humanAim;
            animationController.animator = humanAnimator;
            inputController.anim = humanAnimator;
            activeWeaponSpawnPoint = humanWeaponSpawnPoint;

            ikHands.animator = humanAnimator;
            ikHands.leftHandObj = humanLeftHand.transform;

        }
        else if (race == "Dwarf")
        {
            humanBodyObject.SetActive(false);
            dwarfBodyObject.SetActive(true);

            activeAim = dwarfAim;
            animationController.animator = dwarfAnimator;
            inputController.anim = dwarfAnimator;
            activeWeaponSpawnPoint = dwarfWeaponSpawnPoint;

            ikHands.animator = dwarfAnimator;
            ikHands.leftHandObj = dwarfLeftHand.transform;
        }
        else
        {
            Debug.LogErrorFormat($"Invalid race {race}");
        }
    }

    /*
     * 
     * 
     * 
     *  Cooldowns
     * 
     * 
     * 
     */

    private IEnumerator Attack()
    {
        if(primaryWeapon.attack.attackType == Weapons.AttackType.Melee)
        {
            pmc.PlaySwing();
        }

        float delay;

        if (primaryWeapon.attackTrigger.looping)
            delay = primaryWeapon.attack.attackCooldown + primaryWeapon.attackTrigger.GetLoopingAnimationLength();
        else
            delay = primaryWeapon.attack.attackCooldown + primaryWeapon.attackTrigger.GetAnimationLength();

        yield return new WaitForSecondsRealtime(delay);

        if (primaryWeapon.attackTrigger.looping)
        {
            animationController.StopLoopingAction();
            yield return new WaitForSecondsRealtime(primaryWeapon.attackTrigger.GetAnimationLength() - primaryWeapon.attackTrigger.GetLoopingAnimationLength());
        }

        if (primaryWeapon.attack.attackType == Weapons.AttackType.Melee)
            pmc.ResetAttack();

        readyToAttack = true;
    }

    public IEnumerator Ability1Cooldown()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdAbility1Cooldown();
            yield return null;
        }
        else
        {
            lastSettings = animationController.GetCurrentAnimatorSettings();

            float delay = 0;

            if (primaryWeapon.ability1Trigger.looping)
                delay = primaryWeapon.Ability1.cooldown + primaryWeapon.ability1Trigger.GetLoopingAnimationLength();
            else
                delay = primaryWeapon.Ability1.cooldown + primaryWeapon.ability1Trigger.GetAnimationLength();

            delay = delay >= 0 ? delay : 0;
            yield return new WaitForSeconds(delay);
            ability1Ready = true;

            if (primaryWeapon.ability1Trigger.looping)
                animationController.StopLoopingAction();

            //if (lastSettings != null)
            //    animationController.SetSettingsToLastSettings();
        }
    }

    public IEnumerator Ability2Cooldown()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdAbility2Cooldown();
            yield return null;
        }
        else
        {
            lastSettings = animationController.GetCurrentAnimatorSettings();
            float delay = 0;

            if (primaryWeapon.ability2Trigger.looping)
                delay = primaryWeapon.Ability2.cooldown >= primaryWeapon.ability2Trigger.GetLoopingAnimationLength()
                    ? primaryWeapon.Ability2.cooldown : primaryWeapon.ability2Trigger.GetLoopingAnimationLength();
            else
                delay = primaryWeapon.Ability2.cooldown >= primaryWeapon.ability2Trigger.GetAnimationLength()
                    ? primaryWeapon.Ability2.cooldown : primaryWeapon.ability2Trigger.GetAnimationLength();

            delay = delay >= 0 ? delay : 0;
            yield return new WaitForSeconds(delay);
            ability2Ready = true;

            if (primaryWeapon.ability2Trigger.looping)
                animationController.StopLoopingAction();
        }
    }

    public IEnumerator Ability3Cooldown()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdAbility3Cooldown();
            yield return null;
        }
        else
        {
            float delay = 0;

            if (primaryWeapon.ability3Trigger.looping)
                delay = primaryWeapon.Ability3.cooldown >= primaryWeapon.ability3Trigger.GetLoopingAnimationLength()
                    ? primaryWeapon.Ability3.cooldown : primaryWeapon.ability3Trigger.GetLoopingAnimationLength();
            else
                delay = primaryWeapon.Ability3.cooldown >= primaryWeapon.ability3Trigger.GetAnimationLength()
                    ? primaryWeapon.Ability3.cooldown : primaryWeapon.ability3Trigger.GetAnimationLength();
            delay = delay >= 0 ? delay : 0;
            yield return new WaitForSeconds(delay);
            ability3Ready = true;

            if (primaryWeapon.ability3Trigger.looping)
                animationController.StopLoopingAction();
        }

    }

    /*
     * 
     * 
     * 
     *  General Functions
     * 
     * 
     * 
     */


    public void EnableComponentsFromButton()
    {
        if (!isServer)
        {
            CmdEnableComponents();
            return;
        }

        //EnableComponents();
        RPCEnableComponents();
    }

    private void EnableComponents()
    {
        if (startCamera)
            startCamera.SetActive(false);

        if (!isLocalPlayer)
        {
            if (humanBodyObject)
                humanBodyObject.transform.GetChild(0).gameObject.SetActive(false);
            return;
        }
        else
        {
            SpawnPoints sp = FindAnyObjectByType<SpawnPoints>();
            if(sp != null)
            {
                if (!isServer)
                    CmdMovePlayer(sp.GetSpawnPoint().position);

                transform.position = sp.GetSpawnPoint().position;
            }
            else
            {
                Debug.LogError("Failed to find spawn points!");
            }
        }
        

        humanHeadObject.transform.localScale = Vector3.zero;
        dwarfHeadObject.transform.localScale = Vector3.zero;
        neckObject.transform.localScale = Vector3.zero;

        Debug.Log("Player enabled");

        SetPlayerClass(startingClass);

        GetComponent<CharacterController>().enabled = true;
        GetComponent<InputHandler>().enabled = true;
        inputController.enabled = true;
        animationController.enabled = true;

        startCamera.SetActive(false);

        animationController.SetAnimatorEnabled(true);

        StartCoroutine(RebindAnimator());

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void SetupIK(PlayerWeapon weapon)
    {
        ikHands.leftHandPositionWeight = weapon.isTwoHanded ? 1 : 0;
        ikHands.leftHandRotationWeight = weapon.isTwoHanded ? 1 : 0;

        ikHands.canBeUsed = weapon.isTwoHanded;

        ikHands.GetCurrentWeaponAttachPoint(weaponGameObject);

        ikHands.BlendIK(true, 0, 0.1f, weapon);
    }

    /*
     * 
     * 
     * 
     *  Event Listeners
     * 
     * 
     * 
     */

    public void AnimatorIKHandler(int layerIndex)
    {
        ikHands.AnimatorIK(layerIndex);
    }

    /*
     * 
     * 
     *  Commands
     * 
     * 
     */

    [Command(requiresAuthority = false)]
    public void CmdSetPrimaryWeapon(PlayerWeapon weapon)
    {
        Debug.Log("Setting weapon from command");
        primaryWeapon = weapon;
    }

    [Command(requiresAuthority = false)]
    public void CmdSetPlayerClass(PlayerClassEnum playerClass)
    {
        SetPlayerClass(playerClass);
    }

    [Command(requiresAuthority = false)]
    public void CmdPrimaryAttack()
    {
        PrimaryAttack();
    }

    [Command(requiresAuthority = false)]
    public void CmdUseAbillity1()
    {
        UseAbillity1();
    }

    [Command(requiresAuthority = false)]
    public void CmdUseAbillity2()
    {
        UseAbillity2();
    }

    [Command(requiresAuthority = false)]
    public void CmdUseAbillity3()
    {
        UseAbillity3();
    }

    [Command(requiresAuthority = false)]
    public void CmdSpawnAttack()
    {
        SpawnAttack();
    }

    [Command(requiresAuthority = false)]
    public void CmdSpawnAbility1()
    {
        SpawnAbility1();
    }

    [Command(requiresAuthority = false)]
    public void CmdSpawnAbility2()
    {
        SpawnAbility2();
    }

    [Command(requiresAuthority = false)]
    public void CmdSpawnAbility3()
    {
        SpawnAbility3();
    }

    [Command(requiresAuthority = false)]
    public void CmdAbility1Cooldown()
    {
        StartCoroutine(Ability1Cooldown());
    }

    [Command(requiresAuthority = false)]
    public void CmdAbility2Cooldown()
    {
        StartCoroutine(Ability2Cooldown());
    }

    [Command(requiresAuthority = false)]
    public void CmdAbility3Cooldown()
    {
        StartCoroutine(Ability3Cooldown());
    }

    [Command(requiresAuthority = false)]
    public void CmdTriggerAnimator()
    {
        animationController.TriggerAnimator();
    }

    [Command(requiresAuthority = false)]
    public void CmdEnableComponents()
    {
        EnableComponents();
        RPCEnableComponents();
    }

    [Command]
    private void CmdOnWeaponChanged(PlayerWeapon oldWeapon, PlayerWeapon newWeapon)
    {
        OnWeaponChanged(oldWeapon, newWeapon);
    }

    [Command]
    private void CmdMovePlayer(Vector3 newPos)
    {
        transform.position = newPos;
    }


    /*
     * 
     * 
     * 
     * RPCs
     * 
     * 
     * 
     */

    [ClientRpc]
    private void RPCEnableComponents()
    {
        EnableComponents();
    }

    [ClientRpc]
    private void RPCDestroyWeapon()
    {
        Destroy(weaponGameObject);
    }

    /*
     * 
     * 
     * 
     *  Coroutines
     * 
     * 
     * 
     */

    private IEnumerator RebindAnimator()
    {
        yield return new WaitForSeconds(0.1f);
        animationController.animator.Rebind();
        animationController.animator.Update(0);
    }

    private IEnumerator SwapWeapons(PlayerWeapon newWeapon)
    {
        yield return new WaitForSeconds(0.25f);

        yield return new WaitUntil(() => animationController.animator != null && animationController.animator.enabled);

        Debug.Log("Swapping weapons");

        animationController.animator.SetInteger("Weapon", newWeapon.weaponId);
        animationController.animator.SetInteger("TriggerNumber", 25);
        animationController.animator.SetTrigger("Trigger");

        Debug.Log("Weapon swapped");
    }

    /*
     * 
     * 
     * 
     *  Hooks
     * 
     * 
     * 
     */

    private void OnWeaponChanged(PlayerWeapon oldWeapon, PlayerWeapon newWeapon)
    {
        if (!isServer && isLocalPlayer)
        {
            CmdOnWeaponChanged(oldWeapon, newWeapon);
            return;
        }

        if (oldWeapon == newWeapon)
        {
            return;
        }

        if (oldWeapon != null)
        {
            NetworkServer.Destroy(weaponGameObject);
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

            weaponGameObject = Instantiate(weaponPrefab, activeWeaponSpawnPoint.transform);
            weaponGameObject.transform.localPosition = Vector3.zero;
            weaponGameObject.layer = LayerMask.NameToLayer("Player");

            SetupIK(newWeapon);

            if (newWeapon.attack.attackType == Weapons.AttackType.Melee)
            {
                pmc = weaponGameObject.GetComponent<PlayerMeleeController>();
                pmc.playerObject = gameObject;
                pmc.stats = newWeapon.attack;
            }

            StartCoroutine(SwapWeapons(newWeapon));
        }


    }

    private void OnClassChanged(byte oldClass, byte newClass)
    {

        if (oldClass == newClass)
        {
            return;
        }

        switch ((PlayerClassEnum)newClass)
        {
            case PlayerClassEnum.MAGE:
                SetRace("Human");

                if (!isServer && isLocalPlayer)
                    return;

                SetPrimaryWeapon(startingMageWeapon);
                break;
            case PlayerClassEnum.WARRIOR:
                SetRace("Human");

                if (!isServer && isLocalPlayer)
                    return;

                SetPrimaryWeapon(startingWarriorWeapon);
                break;
            case PlayerClassEnum.ROGUE:
                SetRace("Human");

                if (!isServer && isLocalPlayer)
                    return;

                SetPrimaryWeapon(startingRogueWeapon);
                break;
            case PlayerClassEnum.CLERIC:
                SetRace("Dwarf");

                if (!isServer && isLocalPlayer)
                    return;

                SetPrimaryWeapon(startingClericWeapon);
                break;
            case PlayerClassEnum.PALADIN:
                SetRace("Dwarf");

                if (!isServer && isLocalPlayer)
                    return;

                SetPrimaryWeapon(startingPaladinWeapon);
                break;
        }

    }
}