using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("Look Sensitivity Settings")]
    [SerializeField]
    [Tooltip("Determines how sensitive first POV Camera controls for looking")]
    private float lookSensitivty;

    private Vector2 mouseInput;
    public float pitch { get; private set; }
    public float yaw { get; private set; }

    private void Start()
    {
        yaw = transform.eulerAngles.y;

        // Hides cursor and makes it unable to move postiion
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    private void Update()
    {
        mouseInput = Mouse.current.delta.ReadValue(); // Gets mouse's current values

        // Get the pitch (clamped) and yaw
        pitch -= mouseInput.y * lookSensitivty;
        pitch = Mathf.Clamp(pitch, -90f, 90f);
        yaw += mouseInput.x * lookSensitivty;
    }

    // Called by InputAction when input is performed. Gets the values of the input for moving mouse
    public void OnMouseMove(InputAction.CallbackContext context)
    {
        mouseInput = context.ReadValue<Vector2>();
    }
}
