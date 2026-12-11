using UnityEngine;
using UnityEngine.InputSystem.XR;
using static HoppingController;

public class EnemyMelee : MonoBehaviour
{
    [Header("References")]
    [SerializeField, Tooltip("Determines area where attackable targets will be checked")]
    private Transform rayPos;
    [SerializeField, Tooltip("Script for melee hit attcking")]
    private MeleeHit meleeScript;

    private EnemyController controller;
    private EnemyStats stats;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<EnemyController>();

        // Create copies of stats
        stats = controller.runtimeStats;
    }


    // Update is called once per frame
    void Update()
    {
        if (meleeScript == null)
        {
            return;
        }

        if (Physics.Raycast(rayPos.position, transform.forward, out RaycastHit hit, stats.meleeDistance, stats.meleeMask))
        {
            meleeScript.AttackTarget(hit.collider);
        }

    }
}
