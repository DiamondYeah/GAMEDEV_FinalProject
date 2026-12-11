using UnityEngine;

public class WeaponLook : MonoBehaviour
{
    private Vector3 defaultPosition;
    private Quaternion defaultRotation;
    private Transform weaponHoldTranform; // Transform for gun when player is currently possessing entity

    [Space(14)]

    [Header("Gun Look Settings")]
    [SerializeField, Tooltip("Determines how fast gun moves towards its desired position")]
    private float posSpeed = 20f;
    [SerializeField, Tooltip("Determines how fast gun moves towards its desired rotation")]
    private float rotSpeed = 20f;
    [SerializeField, Tooltip("Determines rotation offset from weaponHoldTranform")]
    private Vector3 rotationOffset = Vector3.zero;

    private void OnEnable()
    {
        // Save position and rotation local to enemy rather than world space
        defaultPosition = transform.localPosition;
        defaultRotation = transform.localRotation;
    }

    private void OnDisable()
    {
        // Reset positions once entity is not possessed anymore
        transform.localPosition = defaultPosition;
        transform.localRotation = defaultRotation;
        weaponHoldTranform = null;
    }

    // Setter for gunHoldTransform
    public void SetGunHoldTransform(Transform weaponHoldTranform)
    {
        this.weaponHoldTranform = weaponHoldTranform;
    }

    // Type of Update that is called after Update(), used for monitor movement
    private void LateUpdate()
    {
        // Guard case when gunHoldTranform is null
        if(weaponHoldTranform == null)
        {
            return;
        }

        Quaternion weaponRotation = weaponHoldTranform.rotation * Quaternion.Euler(rotationOffset);

        // Use Lerp and Slerp to smoothly transition position and rotation towards monitorTransform
        transform.position = Vector3.Lerp(transform.position, weaponHoldTranform.position, posSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, weaponRotation, rotSpeed * Time.deltaTime);
    }
}
