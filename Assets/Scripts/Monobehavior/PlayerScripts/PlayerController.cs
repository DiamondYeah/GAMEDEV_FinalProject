using UnityEngine;
using static Unity.VisualScripting.Member;

public interface IDamagable
{
    void TakeDamage(float damage);
}

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerLook))]
public class PlayerController : MonoBehaviour, IDamagable
{
    [Header("Player Stats")]
    [SerializeField]
    [Tooltip("Holds Scriptable Object for player stats (e.g., Health, Stamina, Speed)")]
    private PlayerStats playerStats;

    [Space(10)]

    [Header("Player Scripts")]
    [SerializeField]
    [Tooltip("Holds player movement scripts and functions")]
    private PlayerMovementController movementScript;
    [SerializeField]
    [Tooltip("Holds scripts that can be toggled on or off by the controller")]
    private MonoBehaviour[] toggleablePlayerScripts;

    // Copy of player stats for adjusting values at runtime
    [HideInInspector]
    public PlayerStats runtimeStats { get; private set; }

    // Reference for audio
    private AudioSource source;

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        // Get references
        source = GetComponent<AudioSource>();

        // Create a copy of player stats that will be edited on runtime and be referenced against
        runtimeStats = Instantiate(playerStats); 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Method enables player scripts
    public void EnableActions()
    {
        foreach(MonoBehaviour script in toggleablePlayerScripts)
        {
            script.enabled = true;
        }
    }

    // Method disables player scripts
    public void DisableActions()
    {
        foreach (MonoBehaviour script in toggleablePlayerScripts)
        {
            script.enabled = false;
        }
    }

    // Method reduces health of player depending on damage passed
    public void TakeDamage(float damage)
    {
        runtimeStats.health = Mathf.Max(0f, runtimeStats.health - damage); // Avoid health going below 0

        AudioManager.Instance.PlayAudioFromCustomSource(AudioManager.PossibleAudios.Hit, source);

        if (runtimeStats.health <= 0f)
        {
            EventManager.RaisePlayerLostAllHealth("Game Over!");
            Destroy(gameObject);
        }

        EventManager.RaiseUpdateHealth(runtimeStats.health, playerStats.health);
    }

}
