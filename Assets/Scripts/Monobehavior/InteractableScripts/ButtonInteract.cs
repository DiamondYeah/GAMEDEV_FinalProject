using TMPro;
using UnityEngine;

public class ButtonInteract : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField, Tooltip("UI Indicating Object is interactable")]
    private TextMeshProUGUI interactableText;

    [Space(10)]

    [Header("Interactable")]
    [SerializeField, Tooltip("Door connected to button to open/close")]
    private Door doorScript;

    private Renderer render;

    public Renderer HighlightRenderer => render; // Return render when HighlightRenderer is called

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        render = GetComponent<Renderer>();


        // Disable components
        SetPromptVisible(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Method from IHoppable Interface that enabled depending whether promptVisible's value
    public void SetPromptVisible(bool promptVisible)
    {
        interactableText.enabled = promptVisible;
    }

    public void Interact()
    {
        doorScript.Toggle();
    }
}
