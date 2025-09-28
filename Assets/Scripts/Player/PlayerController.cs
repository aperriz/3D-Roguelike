using Mirror;
using Player;
using RPGCharacterAnims;
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using PlayerClassEnum = Player.PlayerEnums.PlayerClassEnum;

// Controls player actions
[RequireComponent(typeof(PlayerInputController)), RequireComponent(typeof(PlayerAnimationController)),
    RequireComponent(typeof(InputHandler)), RequireComponent(typeof(CharacterController)), RequireComponent(typeof(PlayerInventory))]
public class PlayerController : NetworkBehaviour
{
    [SyncVar][ReadOnly] private bool readyToAttack = true;
    [SyncVar][ReadOnly] private bool weaponAbilityReady = true;
    [SyncVar][ReadOnly] private bool classAbilityReady = true;

    [SyncVar(hook = nameof(OnClassChanged))] private byte _playerClass = 32;

    [Header("Starter Weapons")]
    [SerializeField] private PlayerWeapon startingMageWeapon;
    [SerializeField] private PlayerWeapon startingWarriorWeapon;
    [SerializeField] private PlayerWeapon startingRogueWeapon;
    [SerializeField] private PlayerWeapon startingClericWeapon;
    [SerializeField] private PlayerWeapon startingPaladinWeapon;

    [Header("Class Abilities")]
    [SerializeField] private ActiveAbility mageAbility;
    [SerializeField] private ActiveAbility warriorAbility;
    [SerializeField] private ActiveAbility rogueAbility;
    [SerializeField] private ActiveAbility clericAbility;
    [SerializeField] private ActiveAbility paladinAbility;

    [Header("Class Abilities Animation Settings")]
    [SerializeField] private AnimatorTriggerSettings mageAbilityAnimationSettings;
    [SerializeField] private AnimatorTriggerSettings warriorAbilityAnimationSettings;
    [SerializeField] private AnimatorTriggerSettings rogueAbilityAnimationSettings;
    [SerializeField] private AnimatorTriggerSettings clericAbilityAnimationSettings;
    [SerializeField] private AnimatorTriggerSettings paladinAbilityAnimationSettings;

    [Header("Player Components")]
    [SerializeField] private GameObject startCamera;
    [SerializeField] public GameObject playerCamera;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject aim;
    [SerializeField] public PlayerInventory inventory;
    [SerializeField] private PlayerInputController inputController;
    [SerializeField] private IKHands ikHands;
    [SerializeField] public PlayerEntity playerEntity;
    [SerializeField] public CharacterCustomizationController ccc;
    [SerializeField] private PlayerAbilityHandler abilityHandler;
    [SerializeField] private SpectatorInputController spectatorController;

    [Header("Player Bodies")]
    [SerializeField] private GameObject headObject;

    private GameObject neckObject;

    [Header("Animation Settings")]
    [SerializeField] public PlayerAnimationController animationController;
    [SyncVar][ReadOnly] public string currentAction;

    [ReadOnly] public PlayerMeleeController pmc;

    private NetworkTransformReliable networkTransform;
    [ReadOnly] public ObservableValue<IInteractable> interactionTarget;

    public ActiveAbility currentAbility;
    private AnimatorTriggerSettings classAbilitySettings;

    public bool hasCharacter = false;

    public float weaponAbilityCooldown = 0;
    public float classAbilityCooldown = 0;

    public bool IsAttacking
    {
        get => !readyToAttack;
        set { }
    }

    private void Start()
    {
        networkTransform = GetComponent<NetworkTransformReliable>();
        playerCamera = ccc.fpvCam;
        abilityHandler.playerController = this;
        interactionTarget.OnValueChanged += OnInteractionChanged;
        DontDestroyOnLoad(this);
    }

    private void OnEnable()
    {
        neckObject = headObject.transform.parent.gameObject;

        if (GameManager.instance == null)
            return;
    }

    private async void OpenCCMenu()
    {
        Debug.Log("Opening CC Menu");
        GetComponent<CharacterCustomizationController>().MenuOpen = true;

        if (!isServer && isLocalPlayer)
        {
            Transform t = await GameManager.instance.levelManager.GetCCSpawn();
            Debug.Log("Moving player to CC spawn");
            CmdMovePlayer(t.position, t.rotation);
        }
        else if (isServer && isLocalPlayer)
        {
            Transform t = await GameManager.instance.levelManager.GetCCSpawn();
            if (t == null)
                return;
            Debug.Log("Moving player to CC spawn");
            transform.SetPositionAndRotation(t.position, t.rotation);
        }
    }

    private void Update()
    {
        if (isServer && GameManager.instance != null)
        {
            if (GameManager.instance.levelManager == null)
            {
                NetworkServer.Spawn(GameManager.instance.GetLevelManager());
            }
        }

        weaponAbilityCooldown = Mathf.Clamp(weaponAbilityCooldown - Time.deltaTime, 0, 100000);
        classAbilityCooldown = Mathf.Clamp(classAbilityCooldown - Time.deltaTime, 0, 100000);
    }

    private void LateUpdate()
    {
        if(!isLocalPlayer)
            return;

        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, 1000, ~LayerMask.GetMask("Player", "Weapon", "Ally")))
        {
            Debug.DrawLine(playerCamera.transform.position, hit.point, Color.green);
            if (hit.collider != null && hit.collider.gameObject != null)
            {
                if (hit.collider.gameObject.TryGetComponent(out IInteractable interactable))
                {
                    if (Vector3.Distance(hit.collider.gameObject.transform.position, transform.position) <= interactable.interactionRange)
                    {
                        if (interactable != interactionTarget.Value)
                        {
                            interactable.SetInteraction(playerEntity);
                        }
                        else
                        {
                            //Debug.Log("Already targeted to " + hit.collider.gameObject.name);
                        }
                    }
                    else
                    {
                        //Debug.Log("Too far to interact with " + hit.collider.gameObject.name);
                        interactionTarget.SetValue(null);
                    }
                }
                else
                {
                    //Debug.Log("No interactable component found on " + hit.collider.gameObject.name);
                    interactionTarget.SetValue(null);
                }
            }
            else
            {
                //Debug.Log("No hit detected");
                interactionTarget.SetValue(null);
            }
        }
        else
        {
            //Debug.Log("No hit detected");
            interactionTarget.SetValue(null);
        }

        if (GameManager.instance != null && ccc != null && !hasCharacter)
        {
            if (GameManager.instance.levelManager == null)
            {
                GameManager.instance.levelManager = FindFirstObjectByType<LevelManager>();
                if (GameManager.instance.levelManager == null)
                {
                    Debug.LogError("[PlayerController] LevelManager is null");
                    return;
                }
                return;
            }

            if (GameManager.instance.levelManager.level != 1)
                return;

            hasCharacter = true;
            OpenCCMenu();
        }
        else if(GameManager.instance == null)
        {
            Debug.Log("[PlayerController] GameManager is null");
        }
        else if (ccc == null)
        {
            Debug.Log("[PlayerController] CharacterCustomizationController is null");
        }
        //else if (hasCharacter)
        //{
        //    Debug.Log("[PlayerController] Player has character");
        //}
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

    public void Interact()
    {
        if (interactionTarget.Value == null)
        {
            Debug.Log("No interaction target");
            return;
        }

        interactionTarget.Value.Interact(playerEntity);
        Debug.Log("Interacting with " + interactionTarget);
    }

    private void OnInteractionChanged(IInteractable oldValue, IInteractable newTarget)
    {
        if (oldValue == newTarget)
            return;

        Debug.Log("Interaction target changed to " + newTarget);
        if (oldValue != null)
        {
            playerEntity.DestroyPopupForPlayer();
            Debug.Log("Destroying popup for " + interactionTarget.Value);
        }

        if (newTarget != null)
        {
            newTarget.SpawnPopup(playerEntity);
            Debug.Log("Spawning popup for " + newTarget);
        }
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


        if (readyToAttack)
        {
            AnimatorTriggerSettings attack = inventory.GetWeaponAttackAnimationSettings();

            if (animationController.IsMoving)
            {
                Debug.Log("Moving attack");
                attack.actionID = 1;
            }
            float newAS = inventory.GetPrimaryWeapon().animationSpeedMultiplier / playerEntity.AttackSpeedModifierPercent - playerEntity.AttackSpeedModifierFlat;
            animationController.animator.SetFloat("AnimationSpeed", newAS);
            Debug.Log("Animation speed: " + newAS);

            readyToAttack = false;
            animationController.SetAnimatorSettings(attack, true);
            animationController.TriggerAnimator();
            currentAction = "Attack";

            StartCoroutine(Attack());
        }

    }

    public void UseWeaponAbility()
    {
        if (inventory.GetWeaponAbility() == null)
        {
            Debug.LogError("No weapon ability set");
            return;
        }

        if (!isServer && isLocalPlayer)
        {
            CmdUseWeaponAbility();
            return;
        }

        if (weaponAbilityReady)
        {
            weaponAbilityReady = false;
            animationController.SetAnimatorSettings(inventory.GetWeaponAbilityAnimationSettings(), true);
            animationController.TriggerAnimator();

            currentAction = "Weapon Ability";

            abilityHandler.UseAbility(inventory.GetWeaponAbility());

            StartCoroutine(WeaponAbilityCooldown());
        }
    }

    public void UseClassAbility()
    {
        if (currentAbility == null)
        {
            Debug.LogError("No class ability set");
            return;
        }

        if (!isServer && isLocalPlayer)
        {
            CmdUseClassAbility();
            return;
        }

        if (classAbilityReady)
        {
            classAbilityReady = false;
            animationController.SetAnimatorSettings(classAbilitySettings, true);
            animationController.TriggerAnimator();

            currentAction = "Class Ability";

            abilityHandler.UseAbility(currentAbility);

            StartCoroutine(ClassAbilityCooldown());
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
        //Debug.Log(inventory.weaponGameObject);

        if (inventory.GetWeaponAttackType() == Weapons.AttackType.Ranged)
        {
            GameObject projectile = Instantiate(inventory.GetProjectilePrefab(), new Vector3(0, -100000, 0), Quaternion.identity, inventory.weaponGameObject.transform);
            projectile.GetComponent<PlayerProjectile>().playerObject = gameObject;
            projectile.GetComponent<PlayerProjectile>().player = playerEntity;
            projectile.GetComponent<PlayerProjectile>().stats = inventory.GetWeaponAttack();
            projectile.transform.localPosition = inventory.GetProjectileSpawnPoint();
            projectile.transform.LookAt(aim.transform);


            projectile.transform.parent = null;
            NetworkServer.Spawn(projectile);
        }
        else
        {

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
        if (inventory.GetWeaponAttackType() == Weapons.AttackType.Melee)
        {
            pmc.PlaySwing();
        }

        float delay;

        if (inventory.GetWeaponAttackAnimationSettings().looping)
            delay = inventory.GetWeaponAttackAnimationSettings().GetLoopingAnimationLength();
        else
            delay = inventory.GetWeaponAttackAnimationSettings().GetAnimationLength();

        delay /= playerEntity.AttackSpeedModifierPercent;
        delay -= playerEntity.AttackSpeedModifierFlat;

        yield return new WaitForSecondsRealtime(delay);

        if (inventory.GetWeaponAttackAnimationSettings().looping)
        {
            animationController.StopLoopingAction();
            yield return new WaitForSecondsRealtime(inventory.GetWeaponAttackAnimationSettings().animationClips[^1].length);
        }

        if (inventory.GetWeaponAttackType() == Weapons.AttackType.Melee)
            pmc.ResetAttack();

        yield return new WaitForSecondsRealtime(inventory.GetWeaponAttack().attackCooldown);

        animationController.animator.SetFloat("AnimationSpeed", 1);

        readyToAttack = true;
        Debug.Log("Ready to attack");
    }

    public IEnumerator WeaponAbilityCooldown()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdWeaponAbilityCooldown();
            yield return null;
        }
        else
        {
            if (inventory.GetWeaponAbility() == null)
            {
                yield break;
            }

            float delay = 0;

            if (inventory.GetWeaponAbilityAnimationSettings().looping)
                delay = inventory.GetWeaponAbilityAnimationSettings().GetLoopingAnimationLength();
            else
                delay = inventory.GetWeaponAbilityAnimationSettings().GetAnimationLength();

            delay = delay >= 0 ? delay : 0;
            yield return new WaitForSecondsRealtime(delay);

            if (inventory.GetWeaponAbilityAnimationSettings().looping)
                animationController.StopLoopingAction();

            weaponAbilityCooldown = inventory.GetWeaponAbility().cooldown;
            yield return new WaitForSecondsRealtime(inventory.GetWeaponAbility().cooldown);

            weaponAbilityReady = true;
            Debug.Log("Weapon ability ready");
        }
    }

    public IEnumerator ClassAbilityCooldown()
    {
        if (!isServer && isLocalPlayer)
        {
            CmdClassAbilityCooldown();
            yield return null;
        }
        else
        {
            float delay = 0;

            if (inventory.GetWeaponAbilityAnimationSettings().looping)
                delay = classAbilitySettings.GetLoopingAnimationLength();
            else
                delay = classAbilitySettings.GetAnimationLength();

            delay = delay >= 0 ? delay : 0;

            yield return new WaitForSecondsRealtime(delay);

            if (classAbilitySettings.looping)
                animationController.StopLoopingAction();

            classAbilityCooldown = currentAbility.cooldown;
            yield return new WaitForSecondsRealtime(currentAbility.cooldown);
            classAbilityReady = true;
            Debug.Log("Class ability ready");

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

    public void EnableComponents()
    {
        if (startCamera)
            startCamera.SetActive(false);

        if (!isLocalPlayer)
        {
            return;
        }
        else
        {
            SpawnPoints sp = FindAnyObjectByType<SpawnPoints>();
            if (sp != null)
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


        headObject.transform.localScale = Vector3.zero;
        neckObject.transform.localScale = Vector3.zero;

        Debug.Log("Player enabled");

        //SetPlayerClass(startingClass);

        GetComponent<CharacterController>().enabled = true;
        GetComponent<InputHandler>().enabled = true;
        inputController.enabled = true;
        animationController.enabled = true;

        startCamera.SetActive(false);

        animationController.SetAnimatorEnabled(true);

        StartCoroutine(RebindAnimator());

        StartCoroutine(SwapWeapons(inventory.GetPrimaryWeapon()));

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void SetupIK(PlayerWeapon weapon)
    {
        if (isServer)
            RPCSetupIK(weapon);
        else
            CmdSetupIK(weapon);
    }

    private IEnumerator IKDelay(PlayerWeapon weapon)
    {
        yield return new WaitUntil(() => inventory.GetPrimaryWeapon() != null);

        ikHands.animator = animator;

        ikHands.leftHandPositionWeight = weapon.isTwoHanded ? 1 : 0;
        ikHands.leftHandRotationWeight = weapon.isTwoHanded ? 1 : 0;

        ikHands.leftHandObj = weapon.isTwoHanded ? inventory.weaponGameObject.transform : null;

        ikHands.canBeUsed = weapon.isTwoHanded;

        ikHands.SetCurrentWeaponAttachPoint(inventory.weaponGameObject);

        ikHands.BlendIK(true, 0, 0.1f, weapon);
    }

    public void Die()
    {
        if (isLocalPlayer)
        {
            neckObject.transform.localScale = Vector3.one;
            headObject.transform.localScale = Vector3.one;
        }

        if (!isServer)
        {
            if (isLocalPlayer)
            {
                CmdDie();
                return;
            }
            return;
        }

        animationController.animator.SetInteger("TriggerNumber", 20);
        animationController.animator.SetTrigger("Trigger");

        ikHands.leftHandPositionWeight = 0;
        ikHands.leftHandRotationWeight = 0;
        ikHands.canBeUsed = false;

        readyToAttack = false;
        weaponAbilityReady = false;
        classAbilityReady = false;

        inputController.enabled = false;

        playerCamera.SetActive(false);
        spectatorController.Enable();

    }

    public void Revive()
    {

        if (isLocalPlayer)
        {
            neckObject.transform.localScale = Vector3.zero;
            headObject.transform.localScale = Vector3.zero;
        }

        if (!isServer)
        {
            if (isLocalPlayer)
            {

                CmdRevive();
                return;
            }
            return;
        }

        Debug.Log("Reviving player");

        spectatorController.Disable();

        SetupIK(inventory.GetPrimaryWeapon());
        playerCamera.SetActive(true);
        inputController.enabled = true;

        StartCoroutine(Attack());
        StartCoroutine(WeaponAbilityCooldown());
        StartCoroutine(ClassAbilityCooldown());

        StartCoroutine(SwapWeapons(inventory.GetPrimaryWeapon()));

        animationController.animator.SetInteger("TriggerNumber", 21);
    }

    public void MovePlayer(Transform t)
    {
        if (!isServer)
        {
            CmdMovePlayer(t.position, t.rotation);
            return;
        }
        transform.position = t.position;
        transform.rotation = t.rotation;
        Debug.Log("Moving player to " + t.position);
        RPCDisableLoadingScreen();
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
    public void CmdDie()
    {
        Die();
    }

    [Command(requiresAuthority = false)]
    public void CmdRevive()
    {
        Revive();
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
    public void CmdUseWeaponAbility()
    {
        UseWeaponAbility();
    }

    [Command(requiresAuthority = false)]
    public void CmdUseClassAbility()
    {
        UseClassAbility();
    }

    [Command(requiresAuthority = false)]
    public void CmdSpawnAttack()
    {
        SpawnAttack();
    }

    [Command(requiresAuthority = false)]
    public void CmdWeaponAbilityCooldown()
    {
        StartCoroutine(WeaponAbilityCooldown());
    }

    [Command(requiresAuthority = false)]
    public void CmdClassAbilityCooldown()
    {
        StartCoroutine(ClassAbilityCooldown());
    }

    [Command(requiresAuthority = false)]
    public void CmdTriggerAnimator()
    {
        animationController.TriggerAnimator();
    }

    [Command(requiresAuthority = false)]
    public void CmdEnableComponents()
    {
        RPCEnableComponents();
    }

    [Command(requiresAuthority = false)]
    private void CmdMovePlayer(Vector3 newPos)
    {
        transform.position = newPos;
    }

    [Command(requiresAuthority = false)]
    private void CmdMovePlayer(Vector3 newPos, Quaternion newRotation)
    {
        transform.SetPositionAndRotation(newPos, newRotation);
        Debug.Log("Moving player to " + newPos);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetupIK(PlayerWeapon weapon)
    {
        SetupIK(weapon);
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
        Destroy(inventory.weaponGameObject);
    }

    [ClientRpc]
    private void RPCSetupIK(PlayerWeapon weapon)
    {
        StartCoroutine(IKDelay(weapon));
    }

    [ClientRpc]
    private void RPCDisableLoadingScreen()
    {
        if (LoadingScreenController.Instance == null || !isLocalPlayer)
            return;

        LoadingScreenController.Instance.gameObject.SetActive(false);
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
        yield return new WaitForSecondsRealtime(0.1f);
        animationController.animator.Rebind();
        animationController.animator.Update(0);
    }

    public IEnumerator SwapWeapons(PlayerWeapon newWeapon)
    {
        yield return new WaitForSecondsRealtime(0.25f);

        yield return new WaitUntil(() => animationController.animator != null && animationController.animator.enabled);

        Debug.Log("Swapping weapons");

        animationController.animator.SetInteger("Weapon", newWeapon.weaponId);
        animationController.animator.SetInteger("TriggerNumber", 25);
        animationController.animator.SetTrigger("Trigger");

        Debug.Log("Weapon swapped");

        animationController.animator.SetFloat("AnimationSpeed", newWeapon.animationSpeedMultiplier);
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

    private void OnClassChanged(byte oldClass, byte newClass)
    {

        if (oldClass == newClass)
        {
            return;
        }

        switch ((PlayerClassEnum)newClass)
        {
            case PlayerClassEnum.MAGE:

                if (!isServer)
                {
                    return;
                }

                inventory.SetPrimaryWeapon(startingMageWeapon);
                currentAbility = mageAbility;
                classAbilitySettings = mageAbilityAnimationSettings;

                playerEntity.armor = 0;
                break;
            case PlayerClassEnum.WARRIOR:

                if (!isServer)
                    return;

                inventory.SetPrimaryWeapon(startingWarriorWeapon);
                currentAbility = warriorAbility;
                classAbilitySettings = warriorAbilityAnimationSettings;

                playerEntity.armor = 1;
                break;
            case PlayerClassEnum.ROGUE:

                if (!isServer)
                    return;

                inventory.SetPrimaryWeapon(startingRogueWeapon);
                currentAbility = rogueAbility;
                classAbilitySettings = rogueAbilityAnimationSettings;

                playerEntity.armor = 0;
                break;
            case PlayerClassEnum.CLERIC:

                if (!isServer)
                    return;

                inventory.SetPrimaryWeapon(startingClericWeapon);
                currentAbility = clericAbility;
                classAbilitySettings = clericAbilityAnimationSettings;

                playerEntity.armor = 0;
                break;
            case PlayerClassEnum.PALADIN:

                if (!isServer)
                    return;

                inventory.SetPrimaryWeapon(startingPaladinWeapon);
                currentAbility = paladinAbility;
                classAbilitySettings = paladinAbilityAnimationSettings;

                playerEntity.armor = 2;
                break;
        }

    }
}