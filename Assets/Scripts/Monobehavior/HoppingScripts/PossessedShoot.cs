using UnityEngine;
using UnityEngine.InputSystem;

public class PossessedShoot : MonoBehaviour
{
    [SerializeField]
    private Transform shootPos;
    [SerializeField]
    private GunShoot gunScript;

    private Camera cam;

    // Player inputs and input actions
    private PlayerInput input;
    private InputAction shootAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnEnable()
    {
        cam = Camera.main;
    }

    private void OnDisable()
    {
        input = null;
        cam = null;
    }

    // Method is called during start of possession to make sure
    public void SetupInput(PlayerInput playerInput)
    {
        input = playerInput;
        shootAction = input.actions["Shoot"];
    }

    // Update is called once per frame
    void Update()
    {
        // Guard case in the event gunScript was not given or action was not pressed yet
        if (gunScript == null || !shootAction.WasPressedThisFrame())
        {
            return;
        }

        Vector3 origin = shootPos.transform.position;
        Vector3 dir = cam.transform.forward;

        Vector3 aimPoint = origin + dir;

        gunScript.Fire(aimPoint);
    }
}
