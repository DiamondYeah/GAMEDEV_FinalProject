using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class Sliding : MonoBehaviour
{

    [Header("Camera Reference Settings")]
    [SerializeField, Tooltip("Transform used to reference for player's orientation for checking transform directions")]
    private Transform orientation;
    public Transform playerObj;
    private Rigidbody rb;
    private PlayerController controller;
    private PlayerLook lookScript;
    private PlayerMovementController movementScript;
    private PlayerStats stats;

    private float slideTimer;

    private float currentSlideSpeed;
    Vector3 slideDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get references
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<PlayerController>();
        lookScript = GetComponent<PlayerLook>();
        movementScript = GetComponent<PlayerMovementController>();
        stats = controller.runtimeStats;

        // Setup values
        movementScript.isSliding = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Type of Update that is called at regular, fixed intervals for physics updates
    void FixedUpdate()
    {
        if (movementScript.isSliding)
        {
            SlideMovement();
        }
    }

    private void StartSlide()
    {
        // Get the yaw rotation and raw player input to find the direction the player should move when sliding
        Quaternion yawRotation = Quaternion.Euler(0f, lookScript.yaw, 0f);
        Vector3 moveInput = new Vector3(movementScript.xMovement, 0f, movementScript.zMovement);
        slideDirection = (yawRotation * moveInput).normalized; // Find the normalized direction of player to move

        currentSlideSpeed = stats.slideForce;
        movementScript.isSliding = true;
        slideTimer = stats.maxSlideTime;
    }

    private void StopSlide()
    {
        movementScript.isSliding = false;

    }

    private void SlideMovement()
    {
        // Check whether we are on a slope or not
        Vector3 normal = movementScript.groundNormal;
        float angle = Vector3.Angle(Vector3.up, normal);
        bool onSlope = angle > 1f && angle < stats.maxSlopeAngle;

        // Find projected sliding direction along the plane so we follow its surface
        Vector3 slopeMoveDirection = Vector3.ProjectOnPlane(slideDirection, normal).normalized;

        // Check if player is on a downwards sope
        bool goingDownSlope = onSlope && slopeMoveDirection.y < -0.01f;
        float downhillAmount = onSlope ? -slopeMoveDirection.y : 0f;

        float slideSpeedChange = downhillAmount * stats.slopeAcceleration;
        if (!goingDownSlope) // Add friction when not going down slope
        {
            slideSpeedChange -= stats.slideFriction;
        }

        currentSlideSpeed = Mathf.Clamp(currentSlideSpeed + slideSpeedChange * Time.fixedDeltaTime, 0f, stats.maxVelocity); // Clamp speed

        // Add slide speed force and slide on the floor or slope depending if onSlope is true (for floor, set rb.linearVelicty.y to its own value)
        Vector3 slideVelocity = slopeMoveDirection * currentSlideSpeed;
        rb.linearVelocity = onSlope ? slideVelocity : new Vector3(slideVelocity.x, rb.linearVelocity.y, slideVelocity.z);

        Debug.Log($"onSlope?: {onSlope} rb.velocity.y?: {rb.linearVelocity.y}");
        if (!goingDownSlope)
        {
            slideTimer -= Time.deltaTime;
        }
        
        if(slideTimer <= 0 || currentSlideSpeed <= stats.minSpeedForSlide)
        {
            StopSlide();
        }
    }

    // Called by InputAction when input is performed. Gets the values of the input for sliding when pressed
    public void OnSlide(InputValue value)
    {
        if(value.isPressed && (movementScript.xMovement != 0 || movementScript.zMovement != 0) && movementScript.isGrounded)
        {
            StartSlide();
        }
        else if (movementScript.isSliding)
        {
            StopSlide();
        }
    }
}
