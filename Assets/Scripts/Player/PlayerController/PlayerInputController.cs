using Mirror;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInputController : NetworkBehaviour
{
    [Header("Move Speeds")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float sprintMult = 2f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float gravity = 9.81f;

    [Header("Look Sensitivity")]
    [SerializeField] private float maxLookUpX = 75f;
    [SerializeField] private float maxLookDownX = 65f;

    private CharacterController controller;
    private InputHandler inputHandler;
    public Animator anim;
    private PlayerController playerController;
    private Camera activeCam;

    Vector3 currentMovement;
    private float verticalLookRotation;

    bool falling = false;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputHandler = GetComponent<InputHandler>();
        playerController = GetComponent<PlayerController>();
    }

    void Start()
    {
        activeCam = Camera.main;
    }

    void Update()
    {
        if (!isLocalPlayer || PauseMenu.isPaused) return;

        VerifyComponents();

        HandleMovement();
        HandleLook();
        HandleAttack();
    }

    void HandleMovement()
    {
        float speed = walkSpeed * (inputHandler.isSprinting ? sprintMult : 1);
        speed *= playerController.playerEntity.MovementSpeedModifierPercent;
        speed += playerController.playerEntity.MovementSpeedModifierFlat;

        Vector3 dir = new(inputHandler.movementInput.x, 0, inputHandler.movementInput.y);
        Vector3 worldDir = transform.TransformDirection(dir);
        worldDir.Normalize();

        currentMovement.x = worldDir.x * speed;
        currentMovement.z = worldDir.z * speed;

        HandleJump();

        if (!isServer)
        {
            CmdMove(currentMovement);
            return;
        }

        controller.Move(currentMovement * Time.deltaTime);

        anim.SetFloat("Velocity X", controller.velocity.x);
        anim.SetFloat("Velocity Z", controller.velocity.z);

        anim.SetBool("Moving", inputHandler.movementInput != Vector2.zero);
        anim.SetBool("Sprint", inputHandler.isSprinting);
    }

    [Command]
    void CmdMove(Vector3 movement)
    {
        controller.Move(movement * Time.deltaTime);

        anim.SetFloat("Velocity X", controller.velocity.x);
        anim.SetFloat("Velocity Z", controller.velocity.z);

        anim.SetBool("Moving", inputHandler.movementInput != Vector2.zero);
        anim.SetBool("Sprint", inputHandler.isSprinting);
    }

    void HandleLook()
    {
        float mouseX = inputHandler.lookInput.x * SettingsController.mouseSensitivity;
        float mouseY = inputHandler.lookInput.y * SettingsController.mouseSensitivity;

        if (!isServer)
        {
            CmdLook(mouseX, mouseY);
            return;
        }

        transform.Rotate(Vector3.up * mouseX);

        verticalLookRotation -= mouseY;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -maxLookUpX, maxLookDownX);

        anim.SetFloat("AimVertical", verticalLookRotation);

        if (activeCam == null)
        {
            activeCam = transform.GetComponentInChildren<Camera>();
        }

        try
        {
            activeCam.transform.localRotation = Quaternion.Euler(verticalLookRotation, 0, 0);
        }
        catch
        {
            Debug.LogWarning("No Camera Found");
        }
        
    }

    [Command]
    void CmdLook(float mouseX, float mouseY)
    {
        transform.Rotate(Vector3.up * mouseX);

        verticalLookRotation -= mouseY;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -maxLookUpX, maxLookDownX);

        anim.SetFloat("Aim Vertical", verticalLookRotation);

        if (activeCam == null)
        {
            activeCam = transform.GetComponentInChildren<Camera>();
        }

        try
        {
            activeCam.transform.localRotation = Quaternion.Euler(verticalLookRotation, 0, 0);
        }
        catch
        {
            Debug.LogWarning("No Camera Found");
        }

    }

    void HandleJump()
    {
        if (!isServer)
        {
            CmdJump();
            return;
        }

        UpdateJumpState();
    }

    [Command]
    void CmdJump()
    {
        UpdateJumpState();
        RpcUpdateJumpState(currentMovement.y, falling);
    }

    [ClientRpc]
    void RpcUpdateJumpState(float currentY, bool isFalling)
    {
        currentMovement.y = currentY;
        falling = isFalling;
        UpdateAnimatorJumpState();
    }

    void UpdateJumpState()
    {
        if (controller.isGrounded)
        {
            currentMovement.y = 0;

            if (falling)
            {
                falling = false;
                UpdateAnimatorJumpState();
            }

            if (inputHandler.isJumping)
            {
                currentMovement.y = jumpForce;
                falling = true;
                UpdateAnimatorJumpState();
            }
        }
        else
        {
            currentMovement.y -= gravity * Time.deltaTime;

            if (!falling && currentMovement.y > 0.05f)
            {
                falling = true;
                UpdateAnimatorJumpState();
            }
        }
    }

    void UpdateAnimatorJumpState()
    {
        if (falling)
        {
            anim.SetInteger("Jumping", 2);
        }
        else if (controller.isGrounded)
        {
            anim.SetInteger("Jumping", 0);
        }
        else
        {
            anim.SetInteger("Jumping", 1);
        }
        anim.SetInteger("TriggerNumber", 18);
        anim.SetTrigger("Trigger");
    }

    void HandleAttack()
    {
        if (inputHandler.attackInput && !playerController.IsAttacking)
        {
            if (!isServer)
            {
                CmdAttack();
                return;
            }

            playerController.PrimaryAttack();
        }
    }

    [Command]
    void CmdAttack()
    {
        playerController.PrimaryAttack();
    }

    void VerifyComponents()
    {
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
        }

        if (inputHandler == null)
        {
            inputHandler = GetComponent<InputHandler>();
        }

        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
    }
}