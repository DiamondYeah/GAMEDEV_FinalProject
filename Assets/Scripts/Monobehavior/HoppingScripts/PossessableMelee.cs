using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class PossessableMelee : MonoBehaviour
{
    [SerializeField, Tooltip("Determines area where attackable targets will be checked")]
    private Transform rayPos;
    [SerializeField, Tooltip("Script for melee hit attcking")]
    private MeleeHit meleeScript;

    private Camera cam;
    private EnemyController controller;
    private EnemyStats stats;

    // Player inputs and input actions
    private PlayerInput input;
    private InputAction meleeAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<EnemyController>();

        // Create copies of stats
        stats = controller.runtimeStats;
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
        meleeAction = input.actions["Melee"];
    }

    // Update is called once per frame
    void Update()
    {
        // Guard case in the event gunScript was not given or action was not pressed yet
        if (meleeAction == null || !meleeAction.WasPressedThisFrame())
        {
            return;
        }

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, stats.meleeDistance, stats.meleeMask))
        {
            meleeScript.AttackTarget(hit.collider);
        }
        else
        {
            meleeScript.AttackTarget(null);
        }
    }
}
