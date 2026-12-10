using UnityEngine;

public class GunLook : MonoBehaviour
{
    private Vector3 defaultPosition;
    private Quaternion defaultRotation;
    private Transform gunHoldTranform; // Transform for gun when player is currently possessing entity

    [Space(14)]

    [Header("Gun Look Settings")]
    [SerializeField, Tooltip("Determines how fast gun moves towards its desired position")]
    private float posSpeed = 20f;
    [SerializeField, Tooltip("Determines how fast gun moves towards its desired rotation")]
    private float rotSpeed = 20f;

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        // Save the default position of the gun when held by the enemy
        defaultPosition = transform.position;
        defaultRotation = transform.rotation;
    }

    private void OnDisable()
    {
        // Reset positions once entity is not possessed anymore
        transform.position = defaultPosition;
        transform.rotation = defaultRotation;
        gunHoldTranform = null;
    }

    // Setter for gunHoldTransform
    public void SetGunHoldTransform(Transform gunHoldTransform)
    {
        this.gunHoldTranform = gunHoldTransform;
    }

    // Type of Update that is called after Update(), used for monitor movement
    private void LateUpdate()
    {
        // Guard case when gunHoldTranform is null
        if(gunHoldTranform == null)
        {
            return;
        }

        // Use Lerp and Slerp to smoothly transition position and rotation towards monitorTransform
        transform.position = Vector3.Lerp(transform.position, gunHoldTranform.position, posSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Slerp(transform.rotation, gunHoldTranform.rotation, rotSpeed * Time.deltaTime);
    }
}
