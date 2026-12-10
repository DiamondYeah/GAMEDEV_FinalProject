using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Debug Settings")]
    [SerializeField, Tooltip("Visualize maximum detection radius around enemy")]
    private float detectionRadius = 10f;

    // Scripts and components
    private EnemyController controller;
    private Rigidbody rb;
    private NavMeshAgent agent;

    // Scriptable objects for player stats
    private EnemyStats defaultStats;
    private EnemyStats stats;

    private Vector3 detectionArea;
    private List<Collider> hitColliders = new List<Collider>();

    private Transform entityTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<EnemyController>();
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();


        // Create copies of stats
        stats = controller.runtimeStats;
        defaultStats = Instantiate(stats);

        // Adjust stats
        rb.isKinematic = true;
        agent.speed = stats.movementSpeed;
        // Make detection radius extremly large if hasUnlimitedDetection is true
        if (stats.hasUnlimitedDetection)
        {
            detectionRadius = 999f;
        }
        else
        {
            detectionRadius = stats.detectionRadius;
        }
    }

    // Provides visual of draw sphere in the scene
    private void OnDrawGizmos()
    {
        // Draw wireframe sphere around the posiiton
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

    // Update is called once per frame
    void Update()
    {
        if (controller.HasDetectedEntity())
        {
            MoveTowardsPlayer();
        }
    }

    // Method moves towards enemy's location
    private void MoveTowardsPlayer()
    {
        agent.SetDestination(controller.GetEntityTransform().position);
    }
}
