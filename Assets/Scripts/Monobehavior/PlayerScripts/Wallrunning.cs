using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerMovementController))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInput))]
public class Wallrunning : MonoBehaviour
{
    [Header("Camera Reference Settings")]
    [SerializeField, Tooltip("Transform used to reference for player's orientation for checking transform directions")]
    private Transform orientation;

    [Space(10)]

    [Header("Wallrunning Implementation Settings")]

    // References
    private Rigidbody rb;
    private PlayerController controller;
    private PlayerMovementController movementScript;
    private PlayerStats stats;

    // Values for detecting walls via raycast
    RaycastHit leftWallHit; // Hit detection for raycast
    RaycastHit rightWallHit; // Hit detection for raycast
    private bool isNearLeftWall;
    private bool isNearRightWall;

    // Values for wallrunning up and down 
    private bool isUpwardsRunning;
    private bool isDownwardsRunning;

    // Values for exiting (Needed for walljump to work)
    private float exitWallTimer;
    private float wallrunTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<PlayerController>();
        movementScript = GetComponent<PlayerMovementController>();
        stats = controller.runtimeStats;
    }

    // Update is called once per frame
    void Update()
    {

        //Debug.Log(movementScript.xMovement);

        CheckForWalls();
        CheckPossibleWallrun();
    }

    // Getter method for isNearLeftWall
    public bool GetIsNearLeftWall()
    {
        return isNearLeftWall;
    }

    // Getter method for isNearRightWall
    public bool GetIsNearRightWall()
    {
        return isNearRightWall;
    }

    private void CheckPossibleWallrun()
    { 
        if((isNearLeftWall || isNearRightWall) && !movementScript.isGrounded && Mathf.Abs(movementScript.xMovement) > 0f && !movementScript.isExitingWall 
            && !movementScript.isWallrunDisabled)
        {

            // Reset wallrunning timer if player has just began to wallrun
            if(!movementScript.isWallrunning)
            {
                StartWallrun();
            }

            PlayerWallrunMovement(); // Call to perform wallrunning

            // Countdown timer for wallrunning, and exit when timer reaches zero while in wallrunning staate
            if (wallrunTimer > 0f)
            {
                wallrunTimer -= Time.deltaTime;
            }
            else if(wallrunTimer <= 0f && movementScript.isWallrunning)
            {
                movementScript.isExitingWall = true;
                exitWallTimer = stats.exitWallTime;

                movementScript.isWallrunDisabled = true;
            }
        }
        else if (movementScript.isExitingWall) // State when exiting wall
        {
            // Prematurely end wallrunning if exiting wall
            if (movementScript.isWallrunning)
            {
                StopWallrun();
            }

            // Start countdown for exit wall timer when exiting wall, and set exitingWall to false when timer ends (player has already exited wall)
            if (exitWallTimer > 0f)
            {
                exitWallTimer -= Time.deltaTime;
            }
            else
            {
                movementScript.isExitingWall = false;
            }
        }
        else
        {
            StopWallrun();
        }

    }

    private void CheckForWalls()
    {
        // Debug draw ray for visualizaing detection distances
        Debug.DrawRay(transform.position, -orientation.right * stats.wallDetectionDistance, Color.red); 
        Debug.DrawRay(transform.position, orientation.right * stats.wallDetectionDistance, Color.red);

        // Check via raycast if there's wall in the left and right direction of transfromWallCheck and store their hits on leftWallHit/rightWallHit
        isNearLeftWall = Physics.Raycast(transform.position, -orientation.right, out leftWallHit, stats.wallDetectionDistance, stats.wallLayerMask);
        isNearRightWall = Physics.Raycast(transform.position, orientation.right, out rightWallHit, stats.wallDetectionDistance, stats.wallLayerMask);

        //Debug.Log($"Left Check?: {isNearLeftWall} RightCheck?: {isNearRightWall}");
    }

    private void StartWallrun()
    {
        movementScript.isWallrunning = true;

        wallrunTimer = stats.maxWallrunTime;

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
    }

    private void PlayerWallrunMovement()
    {
        // Set gravity to false and override linear velocity so that previous y velocity doesnt affect wallrunning
        rb.useGravity = stats.allowGravity;

        // Find forward direction of wall via Vector3.Cross no matter the rotation and add force towards the wall forward's direction 
        Vector3 wallNormal = isNearLeftWall ? leftWallHit.normal : rightWallHit.normal; // Find direction perpendicular from wall
        Vector3 wallForward = Vector3.Cross(wallNormal, transform.up);

        // Change wallForward values to negative if facing the negative direction so that direction is always in the forward facing direction of player
        if((orientation.forward - wallForward).magnitude > (orientation.forward - -wallForward).magnitude)
        {
            wallForward = -wallForward;
        }

        // Perform wallrunning by adding force to wallForward
        Vector3 totalWallrunForce = wallForward * stats.wallrunningSpeedMultiplier;
        rb.AddForce(totalWallrunForce, ForceMode.Acceleration);

        // Performs upward and downwards wallrunning when presing specfici keybinds
        if(isUpwardsRunning)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, stats.wallrunningClimbSpeed, rb.linearVelocity.z);
        }
        else if(isDownwardsRunning)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -stats.wallrunningClimbSpeed, rb.linearVelocity.z);
        }

        // Add force towards face of wall to keep the sticking 
        if (!(isNearLeftWall && movementScript.xMovement < 0f) && !(isNearRightWall && movementScript.xMovement > 0f))
        {
            rb.AddForce(-wallNormal * stats.reverseNormalForce, ForceMode.Acceleration);
        }

        // If using gravity, add a counterforce so that gravity isn't as strong
        if(stats.allowGravity)
        {
            rb.AddForce(transform.up * stats.gravityCounterForce, ForceMode.Acceleration);
        }
    }

    private void StopWallrun()
    {
        rb.useGravity = true;
        movementScript.isWallrunning = false;
    }

    // Method performs walljump when player is wallrunning
    private void Walljump()
    {
        movementScript.isExitingWall = true;
        exitWallTimer = stats.exitWallTime; // Reset timer

        // Find wallNormal and calculate jumpForce for walljumping
        Vector3 wallNormal = isNearLeftWall ? leftWallHit.normal : rightWallHit.normal; // Find direction perpendicular from wall
        Vector3 jumpForce = transform.up * stats.walljumpUpForce + wallNormal * stats.walljumpSideForce;

        // Reset y linear velocity then add force for wall jumping
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(jumpForce, ForceMode.VelocityChange);

        AudioManager.Instance.PlayAudio(AudioManager.PossibleAudios.Jump, AudioManager.PossibleSources.Player);
    }

    // Called by InputAction when input is performed. Gets the values of the input for wallrunning up if player is currently wallrunning and not going down
    public void OnWallrunUp(InputValue value)
    {
        isUpwardsRunning = value.isPressed && movementScript.isWallrunning && !isDownwardsRunning;
    }

    // Called by InputAction when input is performed. Gets the values of the input for wallrunning up if player is currently wallrunning and not going up
    public void OnWallrunDown(InputValue value)
    {
        isDownwardsRunning = value.isPressed && movementScript.isWallrunning && !isUpwardsRunning;
    }

    // Called by InputAction when input is performed. Gets the values of the input for wallrunning up if player is currently wallrunning and not going up
    public void OnWalljump(InputValue value)
    {
        if(value.isPressed && movementScript.isWallrunning)
        {
            Walljump();
        }
    }
}
