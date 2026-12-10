using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class PossessedMovement : MonoBehaviour
{
    [Header("Reference Stats")]
    [SerializeField, Tooltip("Copy of Player Stats for Possession Movement")]
    private PlayerStats statsRef;

    // Scripts and components
    private Rigidbody rb;

    // Scriptable objects for player stats
    private PlayerStats defaultStats;
    private PlayerStats stats;

    // x and z movement values in Vector2 for horizontal movement and current speed
    public float xMovement { get; private set; }
    public float zMovement { get; private set; }

    // Values for sprinting and crouching
    private bool isCrouching = false;
    private bool hasAdjustedCrouchPos = false;
    private bool isSprinting = false;
    public bool isGrounded { get; private set; }

    // y movement and coyote values for vertical movement
    private bool pressedJump = false;
    private bool hasJumped = false;
    private float currentCoyoteTime = 0f;

    // Wallrunning values
    public bool isWallrunning { get; set; }
    public bool isExitingWall { get; set; }
    public bool isWallrunDisabled { get; set; }

    private float yaw;

    // Player inputs and input actions
    private PlayerInput input;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction crouchAction;


    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Create copies of stats
        stats = Instantiate(statsRef);
        defaultStats = Instantiate(stats);

        // Prevents rigidbody from rotating when moving
        rb.freezeRotation = true;

        // Set isGrounded to true at start
        isGrounded = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnDisable()
    {
        xMovement = 0f;
        zMovement = 0f;

        input = null;
    }

    // Method is called during start of possession to make sure
    public void SetupInput(PlayerInput playerInput)
    {
        input = playerInput;
        moveAction = input.actions["Move"];
        jumpAction = input.actions["Jump"];
        sprintAction = input.actions["Sprint"];
        crouchAction = input.actions["Crouch"];
    }

    // Update is called once per frame
    void Update()
    {
        // Guard case in the event PlayerInput was not given
        if(input == null)
        {
            return;
        }

        CheckForInputs(); // Check for Inputs

        // Call function that determine if player is grounded or not. If wallrunning was disabled and player is grounded, allow wallrunning
        isGrounded = CheckIfGrounded();
        if (isWallrunDisabled && CheckIfGrounded())
        {
            isWallrunDisabled = false;
        }

        bool hasLanded = isGrounded && rb.linearVelocity.y < stats.hasLandedVelocityCheck;
        if (hasLanded)
        {
            currentCoyoteTime = 0f;
            hasJumped = false;
        }
        // If is grounded, reset coyote time, else increment coyote time by time.deltaTime
        else if (!isGrounded)
        {
            currentCoyoteTime += Time.deltaTime;
        }

        // Call functions that determine player speed, and whether they crouched or not
        AdjustPlayerSpeed();
        UpdateSprintStamina();
        CrouchPlayer();
    }

    // Type of Update that is called at regular, fixed intervals for physics updates
    void FixedUpdate()
    {
        // Guard case in the event PlayerInput was not given
        if (input == null)
        {
            return;
        }

        // Call functions that determine horizontal and vertical movement
        MovePlayer();
        JumpPlayer();
    }

    private void CheckForInputs()
    {
        // For Movement
        Vector2 movementVector = moveAction.ReadValue<Vector2>();

        xMovement = movementVector.x;
        zMovement = movementVector.y;

        // For Jumping. Latch the input via an if condition so that it avoids input timing issues with FixedUpdate()
        if (jumpAction.WasPressedThisFrame())
        {
            pressedJump = true;
        }

        // For Sprinting
        isSprinting = sprintAction.IsPressed() && isGrounded && stats.sprintSpeedStamina > 0f;

        // For Crouching
        isCrouching = crouchAction.IsPressed() && isGrounded && !isSprinting; ;
    }

    // Method adds force to add horizontal directions for player movement.
    private void MovePlayer()
    {
        // Avoid MovePlayer overriding wall movement/wall jumping
        if (isExitingWall)
        {
            return;
        }

        // Get the yaw rotation and raw player input to find the direction the player should move
        Quaternion yawRotation = Quaternion.Euler(0f, yaw, 0f);
        Vector3 moveInput = new Vector3(xMovement, 0f, zMovement);
        Vector3 directionToMove = (yawRotation * moveInput).normalized; // Find the normalized direction of player to move

        // Add force or not if player is performing input
        if (directionToMove.magnitude > 0f)
        {
            rb.linearVelocity = new Vector3(directionToMove.x * stats.currentSpeed + stats.movementSpeedMultiplier,
                                            rb.linearVelocity.y,
                                            directionToMove.z * stats.currentSpeed + stats.movementSpeedMultiplier); // Set linear velocity directly to avoid acceleration
        }
        else
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f); // If no input, keep player still by setting linear velocity to 0
        }

        // Check linear velocity magnitude if it has exceeded the maxVelocity, if so, clamp it so that player doesn't continously get faster
        Vector3 rbVeloctiy = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (rbVeloctiy.magnitude >= stats.maxVelocity)
        {
            Vector3 clampedVelocty = rbVeloctiy.normalized * stats.maxVelocity;
            rb.linearVelocity = new Vector3(clampedVelocty.x, rb.linearVelocity.y, clampedVelocty.z); // Update linear velocity to clamped version
        }
    }

    // Method adds force to add horizontal directions for player movement.
    private void AdjustPlayerSpeed()
    {
        // Return sprint/crouch speed multipler if player is sprinting or crouching, else reuturn base speed
        if (isSprinting && stats.sprintSpeedStamina > 0f) // Also check current stamina
        {
            stats.currentSpeed = stats.sprintSpeedMultiplier;
        }
        else if (!isSprinting && isCrouching)
        {
            stats.currentSpeed = stats.crouchSpeedMultiplier;
        }
        else
        {
            stats.currentSpeed = stats.baseSpeedMultipler;
        }
    }

    // Method updates stamina based on whether player is sprinting or not. Also updates UI
    private void UpdateSprintStamina()
    {
        if (isSprinting)
        {
            stats.sprintSpeedStamina = Mathf.Max(0f, stats.sprintSpeedStamina - stats.sprintStaminaDrain * Time.deltaTime);
        }
        else
        {
            stats.sprintSpeedStamina = Mathf.Min(defaultStats.sprintSpeedStamina, stats.sprintSpeedStamina + stats.sprintStaminaGain * Time.deltaTime);
        }

    }

    // Method checks if player is grounded or not. If grounded allowe player to jump
    private bool CheckIfGrounded()
    {
        Debug.DrawRay(transform.position, Vector3.down * stats.groundDetectionDistance, Color.blue); // Debug draw ray for visualizaing detection distance

        RaycastHit hit; // Hit detection for raycast
        return Physics.Raycast(transform.position, Vector3.down, out hit, stats.groundDetectionDistance, stats.groundLayerMask);
    }

    // Method adds force that goes up to make the player jump. Also works when player is grounded
    private void JumpPlayer()
    {
        if (!pressedJump)
        {
            return;
        }
        pressedJump = false;

        // Check if player can jump by checking hasJumped and coyote time
        bool canJump = !hasJumped && currentCoyoteTime < stats.coyoteTimeDuration;
        if (canJump)
        {
            rb.AddForce(Vector3.up * stats.jumpHeight, ForceMode.Impulse); // Apply upwards force within one frame 

            currentCoyoteTime = stats.coyoteTimeDuration; // Set coyote time to player stats to avoid player jumping again
            hasJumped = true;
        }
    }

    // Method makes player crouch by making their y hitbox smaller if isCrouching is enabled
    // Kinda scuffed ngl, could be improved upon by changing the center so we dont have to adjust position when crouching
    private void CrouchPlayer()
    {
        if (isCrouching)
        {
            transform.localScale = new Vector3(transform.localScale.x, stats.crouchYScale, transform.localScale.z);

            if (!hasAdjustedCrouchPos)
            {
                rb.position -= new Vector3(0f, stats.crouchYOffset, 0f);
                hasAdjustedCrouchPos = true;
            }
        }
        else
        {
            transform.localScale = Vector3.one;

            if (hasAdjustedCrouchPos)
            {
                rb.position += new Vector3(0f, stats.crouchYOffset, 0f);
                hasAdjustedCrouchPos = false;
            }
        }
    }

    public void SetYaw(float value)
    {
        yaw = value;
    }
}
