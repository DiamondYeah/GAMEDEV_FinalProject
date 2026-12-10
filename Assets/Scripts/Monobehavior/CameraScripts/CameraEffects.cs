using UnityEngine;


[RequireComponent(typeof(Camera))]
public class CameraEffects : MonoBehaviour
{
    // References
    [SerializeField]
    private PlayerMovementController movementScript;
    [SerializeField]
    private Wallrunning wallrunningScript;

    [Header("FOV Settings")]
    [SerializeField, Tooltip("Speed on how Camera FOV changes vakues")]
    private float fovChangeSpeed = 10f;
    [SerializeField, Tooltip("Normal FOV of Camera")]
    private float baseFOV = 65f;
    [SerializeField, Tooltip("Wallrun FOV of Camera")]
    private float wallrunFOV = 75f;

    [Header("Tilt Settings")]
    [SerializeField, Tooltip("Speed on how Camera Tilt changes vakues")]
    private float tiltChangeSpeed = 10f;
    [SerializeField, Tooltip("Normal Tilt of Camera")]
    private float baseTilt = 0f;
    [SerializeField, Tooltip("Wallrun Tilt of Camera")]
    private float wallrunTilt = 8f;


    // Current values for camera effects
    private float currentFOV;
    private float currentTilt;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentFOV = baseFOV;
        currentTilt = baseTilt;
    }

    // Getter method for currentFOV
    public float getCurrentFOV()
    {
        return currentFOV;
    }

    // Getter method for currentTilt
    public float getCurrentTilt()
    {
        return currentTilt;
    }

    // Update is called once per frame
    void Update()
    {
        if (movementScript.isWallrunning)
        {
            PerformWallrunEffect();
        }
        else
        {
            ResetCameraEffects();
        }
    }

    public void PerformWallrunEffect()
    {
        float targetTilt = wallrunningScript.GetIsNearLeftWall() ? -wallrunTilt : wallrunTilt;

        currentFOV = Mathf.Lerp(currentFOV, wallrunFOV, fovChangeSpeed * Time.deltaTime);
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, tiltChangeSpeed * Time.deltaTime);
    }

    public void ResetCameraEffects()
    {
        currentFOV = Mathf.Lerp(currentFOV, baseFOV, fovChangeSpeed * Time.deltaTime);
        currentTilt = Mathf.Lerp(currentTilt, baseTilt, tiltChangeSpeed * Time.deltaTime);
    }

}
