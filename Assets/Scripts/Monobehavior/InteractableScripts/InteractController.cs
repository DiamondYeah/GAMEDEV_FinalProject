using UnityEngine;
using UnityEngine.InputSystem;
using static HoppingController;

public interface IInteractable
{
    Renderer HighlightRenderer { get; }
    void Interact();
    void SetPromptVisible(bool promptVisible);
}


public class InteractController : MonoBehaviour
{

    [Header("References")]
    [SerializeField, Tooltip("Camera to project raycast forward to detect possessable entities")]
    private Camera cam;

    [Space(10)]

    [Header("Hopping Settings")]
    [SerializeField, Tooltip("Material shader to highlight when an object is interactable")]
    private Material interactableHighlightMaterial;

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

    // Values for interactable highlight
    private Renderer highlightedRenderer;
    private Material[] defaultMaterials;
    private IInteractable aimedTarget; // Current target aimed (Not controlled)

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();
        controller = GetComponent<PlayerController>();
        lookScript = GetComponent<PlayerLook>();
        camScript = cam.GetComponent<CameraController>();
        render = GetComponent<Renderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create copies of stats
        stats = controller.runtimeStats;
        defaultStats = Instantiate(stats);
    }

    // Update is called once per frame
    void Update()
    {
        // Visualize raycast in sceneye
        Debug.DrawRay(cam.transform.position + new Vector3(0f, 0.2f, 0f), cam.transform.forward * stats.interactableDistance, Color.yellow);

        HighlightInteractables();
    }

    // Method highlights any interactable object by giving highlight shader to object
    private void HighlightInteractables()
    {
        IInteractable target = null;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, stats.interactableDistance, stats.interactableMask) &&
            hit.collider.TryGetComponent(out IInteractable foundInteractable))
        {
            target = foundInteractable;
        }

        // If looking at same target, return to avoid clearing and rendering materials again
        if (target == aimedTarget)
        {
            return;
        }

        ClearHighlight(); // Clear any highlighted targets

        if (target != null && target.HighlightRenderer != null)
        {
            defaultMaterials = target.HighlightRenderer.sharedMaterials;

            // Make a new material array that includes highlighted materials
            Material[] materialsWithHighlight = new Material[defaultMaterials.Length + 1];
            defaultMaterials.CopyTo(materialsWithHighlight, 0);
            materialsWithHighlight[materialsWithHighlight.Length - 1] = interactableHighlightMaterial;

            target.HighlightRenderer.sharedMaterials = materialsWithHighlight; // Add list of materials with highlight included to target in scene
            highlightedRenderer = target.HighlightRenderer;
            target.SetPromptVisible(true); // Show prompt for interaction

            aimedTarget = target;
        }
    }

    // Method removes highlights from interactable object when disabled
    private void ClearHighlight()
    {
        // Remove highlighted material from target and hide hopping text from target in scene
        if (aimedTarget != null)
        {
            highlightedRenderer.sharedMaterials = defaultMaterials;
            aimedTarget.SetPromptVisible(false);
        }

        // Set values to null
        aimedTarget = null;
        highlightedRenderer = null;
        defaultMaterials = null;
    }

    // Called by InputAction when input is performed. Gets the values of the input for interacting with enemy
    public void OnInteract(InputValue value)
    {
        if (aimedTarget == null)
        {
            return;
        }

        Debug.Log("FOUND");

        aimedTarget.Interact(); // Interact with game object
    }
}
