using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class EnemyController : MonoBehaviour, IDamagable
{
    [Header("Enemy Stats")]
    [SerializeField]
    [Tooltip("Holds Scriptable Object for enemy stats")]
    private EnemyStats enemyStats;

    [Space(10)]

    [Header("Enemy Scripts")]
    [SerializeField, Tooltip("Holds enemy possessable script")]
    private Possessable possessableScript;
    [SerializeField, Tooltip("Holds enemy possessable movement script")]
    private PossessedMovement possessMovementScript;
    [SerializeField, Tooltip("Holds scripts that can be toggled on or off by the controller")]
    private MonoBehaviour[] toggleableEnemyScripts;

    // Copy of enemy stats for adjusting values at runtime
    [HideInInspector]
    public EnemyStats runtimeStats { get; private set; }

    // Values for entity detection
    private List<Collider> hitColliders = new List<Collider>();
    private Transform entityTransform;

    // Reference for audio
    private AudioSource source;

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        // Get references
        source = GetComponent<AudioSource>();

        // Create a copy of enemy stats that will be edited on runtime and be referenced against
        runtimeStats = Instantiate(enemyStats);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Getter for entityTransform
    public Transform GetEntityTransform()
    {
        return entityTransform;
    }

    // Method enables player script
    public void EnableActions()
    {
        foreach (MonoBehaviour script in toggleableEnemyScripts)
        {
            script.enabled = true;
        }
    }

    // Method disables player script
    public void DisableActions()
    {
        foreach (MonoBehaviour script in toggleableEnemyScripts)
        {
            script.enabled = false;
        }
    }

    // Method checks for any detectable layer mask inside of its radius via CheckSphere
    public bool HasDetectedEntity()
    {
        hitColliders = new List<Collider>(Physics.OverlapSphere(transform.position, runtimeStats.detectionRadius, runtimeStats.detectionMask));

        if (hitColliders.Count > 0)
        {
            entityTransform = hitColliders[0].gameObject.transform;

            return true;
        }

        return false;
    }

    // Method reduces health of enemy depending on damage passed
    public void TakeDamage(float damage)
    {
        runtimeStats.health = Mathf.Max(0f, runtimeStats.health - damage); // Avoid health going below 0

        AudioManager.Instance.PlayAudioFromCustomSource(AudioManager.PossibleAudios.Hit, source);

        if (runtimeStats.health <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
