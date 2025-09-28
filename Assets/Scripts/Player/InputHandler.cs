using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{

    [SerializeField] private PlayerController playerController;

    [Header("Input Actions")]
    [SerializeField] private InputActionAsset playerControls;

    [Header("Action Map Name References")]
    [SerializeField] private string playerActionMap = "Player";

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction lookAction;
    private InputAction sprintAction;
    private InputAction attackAction;
    private InputAction interactAction;
    private InputAction potionAction;
    private InputAction pauseAction;
    private InputAction classAbilityAction;
    private InputAction weaponAbilityAction;

    public Vector2 movementInput, lookInput;
    public bool isSprinting = false;
    public bool isJumping = false;
    public bool attackInput = false;

    private void Awake()
    {
        moveAction = playerControls.FindActionMap(playerActionMap).FindAction("Move");
        jumpAction = playerControls.FindActionMap(playerActionMap).FindAction("Jump");
        lookAction = playerControls.FindActionMap(playerActionMap).FindAction("Look");
        sprintAction = playerControls.FindActionMap(playerActionMap).FindAction("Sprint");
        attackAction = playerControls.FindActionMap(playerActionMap).FindAction("Attack");
        interactAction = playerControls.FindActionMap(playerActionMap).FindAction("Interact");
        potionAction = playerControls.FindActionMap(playerActionMap).FindAction("Potion");
        classAbilityAction = playerControls.FindActionMap(playerActionMap).FindAction("Class Ability");
        weaponAbilityAction = playerControls.FindActionMap(playerActionMap).FindAction("Weapon Ability");
        pauseAction = playerControls.FindActionMap(playerActionMap).FindAction("Pause");

    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        lookAction.Enable();
        sprintAction.Enable();
        interactAction.Enable();
        attackAction.Enable();
        potionAction.Enable();
        classAbilityAction.Enable();
        weaponAbilityAction.Enable();
        pauseAction.Enable();
        RegisterInputs();
    }

    void RegisterInputs()
    {
        moveAction.performed += ctx => movementInput = moveAction.ReadValue<Vector2>();
        moveAction.canceled += ctx => movementInput = Vector2.zero;

        lookAction.performed += ctx => lookInput = lookAction.ReadValue<Vector2>();
        lookAction.canceled += ctx => lookInput = Vector2.zero;

        sprintAction.performed += ctx => isSprinting = true;
        sprintAction.canceled += ctx => isSprinting = false;

        jumpAction.performed += ctx => isJumping = true;
        jumpAction.canceled += ctx => isJumping = false;

        attackAction.performed += ctx => attackInput = true;
        attackAction.canceled += ctx => attackInput = false;

        interactAction.performed += ctx => playerController.Interact();

        potionAction.performed += ctx =>
        {
            if (playerController.inventory != null)
            {
                playerController.inventory.ConsumePotion();
            }
        };

        classAbilityAction.performed += ctx => playerController.UseClassAbility();
        weaponAbilityAction.performed += ctx => playerController.UseWeaponAbility();


    }

}
