using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CameraEffects))]
public class CameraController : MonoBehaviour
{
    [Header("Player Camera Settings")]
    [SerializeField, Tooltip("Transform that the camera will focus and follow")]
    private Transform transformFocus;
    [SerializeField, Tooltip("Script that contains pitch and yaw for camera position and rotation")]
    private PlayerLook playerLook;
    [SerializeField, Tooltip("Determines offset from player's position")]
    private Vector3 offset;

    // References
    private Camera cam;
    private CameraEffects effectsScript;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<Camera>();
        effectsScript = GetComponent<CameraEffects>();
    }

    // Setter for changing transformFocus
    public void SetTransformFocus(Transform focus)
    {
        transformFocus = focus;
    }

    // Type of Update that is called after Update(), used for camera movement
    private void LateUpdate()
    {
        // Return prematurely if game is paused
        if (PauseMenuUI.isPaused || EndScreenUI.isPaused)
        {
            return;
        }

        transform.position = transformFocus.position + offset; // Set the transform position to the player's position plus the offset
        transform.localRotation = Quaternion.Euler(playerLook.pitch, playerLook.yaw, effectsScript.getCurrentTilt()); // Set camera's rotation based on Player Look pitch and yaw
        cam.fieldOfView = effectsScript.getCurrentFOV();
    }
}
