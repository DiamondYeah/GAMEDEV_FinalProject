using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{
   
    [Header("Player Health")]
    [Tooltip("Determines how much health player has before dying")]
    public float health = 100f;
    [Tooltip("Determines whether player can take damage or not")]
    public bool isVulnerable = false;

    [Space(10)]
    [Header("Player Gravity Settings")]
    [Tooltip("Determines if gravity is enabled for player")]
    public bool allowGravity = true;
    [Tooltip("Force counteracting gravity to weaken its effects (Used in wallrunning)")]
    public float gravityCounterForce = 5f;

    [Space(10)]

    [Header("Player Horizontal Movement Settings")]
    [Tooltip("Determines base movement speed of player")]
    public float baseSpeedMultipler = 4f;
    [Tooltip("Determines maximum speed of player")]
    public float maxVelocity = 12f;


    [Space(10)]

    [Header("Player Sprint Settings")]
    [Tooltip("Determines sprint movement speed of player")]
    public float sprintSpeedMultiplier = 7f;
    [Tooltip("Determines how much stamina player has for sprinting. Player can't sprint when it's 0")]
    public float sprintSpeedStamina = 10f;
    [Tooltip("Determines stamina gain of player when not sprinting")]
    public float sprintStaminaGain = 10f;
    [Tooltip("Determines stamina drain of player when sprinting")]
    public float sprintStaminaDrain = 20f;

    [Space(10)]

    [Header("Player Crouch Settings")]
    [Tooltip("Determines crouch movement speed of player")]
    public float crouchSpeedMultiplier = 2.5f;
    [Tooltip("Determines Y transform scale of player when performing crouch")]
    public float crouchYScale = 0.75f;
    [Tooltip("Determines Y adjustment of player when performing crouch")]
    public float crouchYOffset = 1f;

    [Space(10)]

    [Header("Player Vertical Movement")]
    [Tooltip("Determines layer mask for ground check")]
    public LayerMask groundLayerMask;
    [Tooltip("Determines jump force of player")]
    public float jumpHeight = 4f;
    [Tooltip("Determines detection distance of raycast pointing down towards ground")]
    public float groundDetectionDistance = 0.2f;
    [Tooltip("Determines time allowance of player to jump even if not grounded")]
    public float coyoteTimeDuration = 0.15f;
    [Tooltip("Determines if player has landed by checking if rigidbody's y linear velocity is below said attribute")]
    public float hasLandedVelocityCheck = 0.03f;


    [Space(10)]

    [Header("Player Wallrunning Movement")]
    [Tooltip("Determines layer mask for wall check")]
    public LayerMask wallLayerMask;
    [Tooltip("Determines detection distance of raycast pointing towards left and right of player for walls")]
    public float wallDetectionDistance = 2f;
    [Tooltip("Determines wallrunning movement speed of player")]
    public float wallrunningSpeedMultiplier = 10f;
    [Tooltip("Determines wallrunning movement speed of player when going up or down")]
    public float wallrunningClimbSpeed = 6f;
    [Tooltip("Determines wallrunning upwards force when wall jumping")]
    public float walljumpUpForce = 10f;
    [Tooltip("Determines wallrunning sidewards force when wall jumping")]
    public float walljumpSideForce = 6f;
    [Tooltip("Determines force applied to the reverse direction of wall normal so that player sticks to wall")]
    public float reverseNormalForce = 100f;
    [Tooltip("Timer for how long it takes for player to exit wall (Can't start another wallrun while exiting wall)")]
    public float exitWallTime = 0.3f;
    [Tooltip("Timer for how long player can wallrun before being dropped")]
    public float maxWallrunTime = 2f;

    [Space(10)]

    [Header("Player Sliding Movement")]
    [Tooltip("Timer for how long it takes for player to exit wall (Can't start another wallrun while exiting wall)")]
    public float maxSlideTime = 1.2f;
    [Tooltip("Minimum speed player has to be before being able to slide")]
    public float minSpeedForSlide = 8f;
    [Tooltip("Timer for how long it takes for player to exit wall (Can't start another wallrun while exiting wall)")]
    public float slideForce = 200f;


    public float maxSlopeAngle = 75f;

    public float slopeAcceleration = 1f;
    [Tooltip("Speed lost whenever player is not sliding down a slope")]
    public float slideFriction = 5f;

    [Space(10)]

    [Header("Player Hopping")]
    [Tooltip("Determines layer mask for possessable entities")]
    public LayerMask possessableMask;
    [Tooltip("Determines maximum hopping radius around player")]
    public float hoppingRadius = 8f;
    [Tooltip("Determines maximum duration of control")]
    public float controlTimeDuration = 8f;

    [Space(10)]
    [Header("Player Interaction")]
    [Tooltip("Determines layer mask for interactable objects")]
    public LayerMask interactableMask;
    [Tooltip("Determines maximum distance players can interact with interactble objects")]
    public float interactableDistance = 3f;

    [HideInInspector]
    public float movementSpeedMultiplier = 0f;
    [HideInInspector]
    public float currentSpeed = 0f;
}
