
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public GameObject anchorPrefab;
    public Transform AnchorFire;

    [Header("Normal Movement")]
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;

    [Header("Dash")]
    public float dashSpeed = 25f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    [Header("Anchor Settings")]
    public float anchorSpeed = 25f;
    public float anchorDuration = 5f;
    public float anchorMoveSpeed = 12f;
    public float anchorMaxDistance = 100f;

    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    private Vector3 dashDirection = Vector3.zero;

    private float rotationX;
    private float dashTimer;
    private float dashCooldownTimer;
    private float anchorTimer;

    private bool canMove = true;
    private bool isDashing;
    private bool anchorActive;

    private GameObject currentAnchor;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Mouse look
        if (canMove)
        {
            rotationX -= Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(
                rotationX, -lookXLimit, lookXLimit
            );

            playerCamera.transform.localRotation =
                Quaternion.Euler(rotationX, 0f, 0f);

            transform.Rotate(
                0f, Input.GetAxis("Mouse X") * lookSpeed, 0f
            );
        }

        // Right-click to fire or cancel the anchor
        if (Input.GetMouseButtonDown(1) && canMove)
        {
            if (currentAnchor != null)
            {
                // Cancel the active or flying anchor
                EndAnchor();
            }
            else
            {
                // Fire a new anchor
                FireAnchor();
            }
        }

        // Anchor duration starts after impact
        if (anchorActive)
        {
            anchorTimer -= Time.deltaTime;

            if (anchorTimer <= 0f)
            {
                EndAnchor();
            }
        }

        // Dash cooldown
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        // Dash with Q
        if (Input.GetKeyDown(KeyCode.Q) &&
            canMove &&
            !isDashing &&
            !anchorActive &&
            dashCooldownTimer <= 0f)
        {
            Vector3 inputDirection =
                transform.forward * Input.GetAxis("Vertical") +
                transform.right * Input.GetAxis("Horizontal");

            dashDirection = inputDirection.normalized;

            if (dashDirection == Vector3.zero)
                dashDirection = transform.forward;

            isDashing = true;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
        }

        // Select movement mode
        if (anchorActive)
        {
            AnchorMovement();
        }
        else
        {
            NormalMovement();
        }
    }

    void NormalMovement()
    {
        bool running = Input.GetKey(KeyCode.LeftShift);
        bool crouching = Input.GetKey(KeyCode.R);

        controller.height = crouching
            ? crouchHeight : defaultHeight;

        float speed = crouching
            ? crouchSpeed
            : (running ? runSpeed : walkSpeed);

        float verticalVelocity = moveDirection.y;

        Vector3 horizontalMovement =
            transform.forward * Input.GetAxis("Vertical") +
            transform.right * Input.GetAxis("Horizontal");

        horizontalMovement =
            Vector3.ClampMagnitude(horizontalMovement, 1f);

        moveDirection = horizontalMovement * speed;

        // Dash movement
        if (isDashing)
        {
            moveDirection = dashDirection * dashSpeed;
            dashTimer -= Time.deltaTime;

            if (dashTimer <= 0f)
                isDashing = false;
        }

        // Jump
        if (Input.GetButtonDown("Jump") &&
            controller.isGrounded &&
            !isDashing)
        {
            verticalVelocity = jumpPower;
        }

        // Gravity
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        moveDirection.y = verticalVelocity;

        controller.Move(moveDirection * Time.deltaTime);
    }

    void AnchorMovement()
    {
        controller.height = defaultHeight;

        // Movement follows the camera's viewing direction
        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        float verticalInput = 0f;

        if (Input.GetKey(KeyCode.Space))
            verticalInput += 1f;

        if (Input.GetKey(KeyCode.LeftControl))
            verticalInput -= 1f;

        Vector3 movement =
            forward * vertical +
            right * horizontal +
            Vector3.up * verticalInput;

        movement = Vector3.ClampMagnitude(movement, 1f);

        // Free 3D movement without gravity
        controller.Move(
            movement * anchorMoveSpeed * Time.deltaTime
        );

        moveDirection = Vector3.zero;
        isDashing = false;
    }

    void FireAnchor()
    {
        if (anchorPrefab == null || AnchorFire == null)
        {
            Debug.LogWarning(
                "Assign Anchor Prefab and AnchorFire in the Inspector."
            );
            return;
        }

        // Spawn exactly at AnchorFire's position and rotation
        currentAnchor = Instantiate(
            anchorPrefab,
            AnchorFire.position,
            AnchorFire.rotation
        );

        AnchorProjectile projectile =
            currentAnchor.GetComponent<AnchorProjectile>();

        if (projectile == null)
        {
            Debug.LogError(
                "Anchor prefab is missing the AnchorProjectile script."
            );

            Destroy(currentAnchor);
            currentAnchor = null;
            return;
        }

        // Launch the projectile in a straight line
        projectile.Launch(
            this,
            anchorSpeed,
            anchorMaxDistance
        );
    }

    // Called by the projectile when it hits a surface
    public void ActivateAnchor(GameObject anchor)
    {
        if (anchor != currentAnchor)
            return;

        anchorActive = true;
        anchorTimer = anchorDuration;

        moveDirection = Vector3.zero;
        isDashing = false;
        dashTimer = 0f;
    }

    void EndAnchor()
    {
        anchorActive = false;

        if (currentAnchor != null)
            Destroy(currentAnchor);

        currentAnchor = null;
        moveDirection = Vector3.zero;
    }
}
