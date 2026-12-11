using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    [Header("Enemy Health")]
    [Tooltip("Gow much health enemy has before dying")]
    public float health = 100f;
    [Tooltip("Determines whether enemy can take damage or not")]
    public bool isVulnerable = false;

    [Space(10)]

    [Header("Enemy Detection")]
    [Tooltip("Determines layer mask for detection")]
    public LayerMask detectionMask;
    [Tooltip("Determines if enemy has unlimited detection range")]
    public bool hasUnlimitedDetection = true;
    [Tooltip("Radius of detection area around enemy for player")]
    public float detectionRadius = 12f;

    [Space(10)]

    [Header("Enemy Movement")]
    [Tooltip("Speed of enemy when moving")]
    public float movementSpeed = 5f;

    [Space(10)]

    [Header("Enemy Melee")]
    [Tooltip("Determins layer mask for hittable targets")]
    public LayerMask meleeMask;
    [Tooltip("Distance before being able to hit enemy")]
    public float meleeDistance = 1.5f;

    [Space(10)]

    [Header("Enemy Shooting")]
    [Tooltip("Determins layer mask for shootable targets")]
    public LayerMask shootMask;
    [Tooltip("Detectiond distance for shooting targets")]
    public float shootDistance = 8f;

}
