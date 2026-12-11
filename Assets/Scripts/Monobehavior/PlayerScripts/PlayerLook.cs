using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("Look Sensitivity Settings")]
    [SerializeField]
    [Tooltip("Determines how sensitive first POV Camera controls for looking")]
    private float lookSensitivity;
    [SerializeField, Tooltip("Name for Saving Look Sensitivity")]
    private string lookSensitivitySave = "LookSensitivity";

    private Vector2 mouseInput;
    public float pitch { get; private set; }
    public float yaw { get; private set; }

    private void Start()
    {
        yaw = transform.eulerAngles.y;

        // Hides cursor and makes it unable to move postiion
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Load PlayerPrefs for look sensitivity
        lookSensitivity = PlayerPrefs.GetFloat(lookSensitivitySave, lookSensitivity);
    }

    // Add events to be observed/performed when active
    private void OnEnable()
    {
        EventManager.LookSensitivityChanged += SetSensitivity;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.LookSensitivityChanged -= SetSensitivity;
    }

    // Method updated look sensitivity
    private void SetSensitivity(float value)
    {
        lookSensitivity = value;
    }

    // Update is called once per frame
    private void Update()
    {
        mouseInput = Mouse.current.delta.ReadValue(); // Gets mouse's current values

        // Get the pitch (clamped) and yaw
        pitch -= mouseInput.y * lookSensitivity;
        pitch = Mathf.Clamp(pitch, -90f, 90f);
        yaw += mouseInput.x * lookSensitivity;
    }

    // Called by InputAction when input is performed. Gets the values of the input for moving mouse
    public void OnMouseMove(InputAction.CallbackContext context)
    {
        mouseInput = context.ReadValue<Vector2>();
    }
}
