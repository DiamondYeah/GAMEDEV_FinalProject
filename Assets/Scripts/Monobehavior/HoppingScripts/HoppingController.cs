using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public interface IHoppable
{
    Renderer HighlightRenderer { get; }
    void SetPromptVisible(bool promptVisible);
}

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInput))]
public class HoppingController : MonoBehaviour, IHoppable
{
    public enum HopStates {InPlayerBody, Hopping, Controlling}

    [Header("References")]
    [SerializeField, Tooltip("Camera to project raycast forward to detect possessable entities")]
    private Camera cam;
    [SerializeField, Tooltip("UI Indicating Player is possessable")]
    private TextMeshProUGUI possessableText;
    [SerializeField, Tooltip("Gun position when possessing an entity with a gun")]
    private Transform gunHoldTransform;
    [SerializeField, Tooltip("Melee position when possessing an entity with a melee weapon")]
    private Transform meleeHoldTransform;

    [Space(10)]

    [Header("Hopping Settings")]
    [SerializeField, Tooltip("Material shader to highlight when an entity is hoppable")]
    private Material hoppingHighlightMaterial;

    [Space(10)]

    [Header("Debug Settings")]
    [SerializeField, Tooltip("Visualize maximum hopping radius around player")]
    private float hoppingRadius = 8f;

    // Scripts and components
    private PlayerController controller;
    private PlayerLook lookScript;
    private Rigidbody rb;
    private PlayerInput input;
    private CameraController camScript;
    private Renderer render;
    // Scriptable objects for player stats
    private PlayerStats defaultStats;
    private PlayerStats stats;

    // Values for determining current state
    private HopStates currentState;

    // Values for entity highlight
    private Renderer highlightedRenderer;
    private Material[] defaultMaterials;
    private IHoppable aimedTarget; // Current target aimed (Not controlled)

    // Values for current host
    private Possessable currentHost;

    // Values for tracking duration of control time
    private float controlTimeRemaining;

    public Renderer HighlightRenderer => render; // Return render when HighlightRenderer is called

    // Method from IHoppable Interface that enabled depending whether promptVisible's value
    public void SetPromptVisible(bool promptVisible)
    {
        possessableText.enabled = promptVisible;
    }

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();
        controller = GetComponent<PlayerController>();
        lookScript = GetComponent<PlayerLook>();
        camScript = cam.GetComponent<CameraController>();
        render = GetComponent<Renderer>();

        // Disable components
        SetPromptVisible(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create copies of stats
        stats = controller.runtimeStats;
        defaultStats = Instantiate(stats);

        // Set values
        hoppingRadius = stats.hoppingRadius;
        currentState = HopStates.InPlayerBody;
        controlTimeRemaining = stats.controlTimeDuration;
    }

    // Provides visual of draw sphere in the scene
    private void OnDrawGizmos()
    {
        // Draw wireframe sphere around the posiiton
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, hoppingRadius);
    }

    // Getter method for currentState
    public HopStates GetCurrentState()
    {
        return currentState;
    }

    // Update is called once per frame
    void Update()
    {
        // Visualize raycast in scene
        Debug.DrawRay(cam.transform.position, cam.transform.forward * hoppingRadius, Color.blue);

        HighlightHoppables();

        // Update possessed movement yaw when currently possessing an entity
        if (currentHost != null)
        {
            currentHost.GetPossessedMovement().SetYaw(lookScript.yaw);

            controlTimeRemaining -= Time.deltaTime;
            EventManager.RaiseUpdateControlTime(controlTimeRemaining, stats.controlTimeDuration);

            // If controller reaches zero, forceably return and damage player
            if(controlTimeRemaining <= 0f)
            {
                ReturnToPlayer();
                controller.TakeDamage(20f);
            }
        }
    }

    // Method highlights any hoppable entities by giving highlight shader to entities
    private void HighlightHoppables()
    {
        IHoppable target = null;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, hoppingRadius, stats.possessableMask) &&
            hit.collider.TryGetComponent(out IHoppable foundHoppable) 
            && (foundHoppable is Possessable || (foundHoppable is HoppingController && currentState == HopStates.Controlling)))
        {
            target = foundHoppable;
        }

        // If looking at same target, return to avoid clearing and rendering materials again
        if(target == aimedTarget)
        {
            return;
        }

        ClearHighlight(); // Clear any highlighted targets

        if(target != null && target.HighlightRenderer != null)
        {
            defaultMaterials = target.HighlightRenderer.sharedMaterials;

            // Make a new material array that includes highlighted materials
            Material[] materialsWithHighlight = new Material[defaultMaterials.Length + 1];
            defaultMaterials.CopyTo(materialsWithHighlight, 0);
            materialsWithHighlight[materialsWithHighlight.Length - 1] = hoppingHighlightMaterial;

            target.HighlightRenderer.sharedMaterials = materialsWithHighlight; // Add list of materials with highlight included to target in scene
            highlightedRenderer = target.HighlightRenderer;
            target.SetPromptVisible(true); // Show prompt for hopping

            aimedTarget = target;
        }        
    }

    // Method removes highlights from hoppable entity when disabled
    private void ClearHighlight()
    {
        if(aimedTarget == null || highlightedRenderer == null)
        {
            return;
        }

        // Remove highlighted material from target and hide hopping text from target in scene
        if (aimedTarget != null && highlightedRenderer.sharedMaterials != null)
        {
            highlightedRenderer.sharedMaterials = defaultMaterials;
            aimedTarget.SetPromptVisible(false);
        }

        // Set values to null
        aimedTarget = null;
        highlightedRenderer = null;
        defaultMaterials = null;
    }

    // Called by InputAction when input is performed. Gets the values of the input for hopping to entity
    public void OnHop(InputValue value)
    {
        if(!value.isPressed || aimedTarget == null)
        {
            return;
        }

        if(aimedTarget is Possessable possess)
        {
            PossessTarget(possess);
        }
        else
        {
            ReturnToPlayer();
        }
    }

    private void PossessTarget(Possessable possessable)
    {
        if(possessable == null)
        {
            return;
        }

        // Call methods for possessing target
        controller.DisableActions();
        possessable.StartPossession();
        possessable.GetPossessedMovement().SetupInput(input);
        camScript.SetTransformFocus(possessable.gameObject.transform); // Set camera to follow posessable host

        // If not null, setup possession for targets with guns
        PossessedShoot shootScript = possessable.GetPossessedShoot();
        if(shootScript != null)
        {
            shootScript.SetupInput(input);
            possessable.GetWeaponLook().SetGunHoldTransform(gunHoldTransform);
        }

        // If not null, setup possession for targets with guns
        PossessableMelee meleeScript = possessable.GetPossessedMelee();
        if (meleeScript != null)
        {
            meleeScript.SetupInput(input);
            possessable.GetWeaponLook().SetGunHoldTransform(meleeHoldTransform);
        }

        

        // If possessing a target from a current host, end possesssion for current host before transferring to new one
        if (currentHost != null)
        {
            currentHost.EndPossession();
        }

        // Update currentHost and state of player
        currentHost = possessable;
        currentState = HopStates.Controlling;

        EventManager.RaiseStartPossession(); // Raise event for start possession
        AudioManager.Instance.PlayAudio(AudioManager.PossibleAudios.Possess, AudioManager.PossibleSources.Player);
    }

    private void ReturnToPlayer()
    {
        if(currentHost == null)
        {
            return;
        }

        currentHost.EndPossession();
        camScript.SetTransformFocus(gameObject.transform);
        controller.EnableActions();

        currentHost = null;
        currentState = HopStates.InPlayerBody;
        controlTimeRemaining = stats.controlTimeDuration; // Reset timer

        // Raise events for stopping possession
        EventManager.RaiseUpdateControlTime(controlTimeRemaining, stats.controlTimeDuration);
        EventManager.RaiseEndPossession();
        AudioManager.Instance.PlayAudio(AudioManager.PossibleAudios.Unpossess, AudioManager.PossibleSources.Player);
    }
}
