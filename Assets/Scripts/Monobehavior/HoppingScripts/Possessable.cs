using TMPro;
using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PossessedMovement))]
public class Possessable : MonoBehaviour, IHoppable
{
    [Header("References")]
    [SerializeField, Tooltip("UI Indicating Enemy is possessable")]
    private TextMeshProUGUI possessableText;
    [SerializeField, Tooltip("Reference for Gun Look script for held gun")]
    private GunLook gunLookScript;

    // Refernces
    private Rigidbody rb;
    private NavMeshAgent agent;
    private EnemyMovement movementScript;
    private EnemyShoot shootScript;
    private PossessedMovement possessedMovementScript;
    private PossessedShoot possessedShootScript;
    private Renderer render;

    public Renderer HighlightRenderer => render; // Return render when HighlightRenderer is called

    // Method from IHoppable Interface that enabled depending whether promptVisible's value
    public void SetPromptVisible(bool promptVisible)
    {
        possessableText.enabled = promptVisible;
    }

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        // References
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
        movementScript = GetComponent<EnemyMovement>();
        shootScript = GetComponent<EnemyShoot>();
        possessedMovementScript = GetComponent<PossessedMovement>();
        possessedShootScript = GetComponent<PossessedShoot>();
        render = GetComponent<Renderer>();


        // Disable components
        SetPromptVisible(false);
        possessedMovementScript.enabled = false;

        // Set possessable scripts to false
        if (possessedMovementScript != null)
        {
            possessedMovementScript.enabled = false;
        }

        if (possessedShootScript != null)
        {
            possessedShootScript.enabled = false;
        }

        if (gunLookScript != null)
        {
            gunLookScript.enabled = false;
        }
    }

    // Getter for PossessedMovement
    public PossessedMovement GetPossessedMovement()
    {
        return possessedMovementScript;
    }

    // Getter for PossessedShoot
    public PossessedShoot GetPossessedShoot()
    {
        return possessedShootScript;
    }

    // Getter for PossessedShoot
    public GunLook GetGunLook()
    {
        return gunLookScript;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Method adjusts values and enabled scripts for starting possessions
    public void StartPossession()
    {
        rb.isKinematic = false;
        movementScript.enabled = false;
        agent.enabled = false;

        if (shootScript != null)
        {
            shootScript.enabled = false;
        }


        if (possessedMovementScript != null)
        {
            possessedMovementScript.enabled = true;
        }

        if(possessedShootScript != null)
        {
            possessedShootScript.enabled = true;
        }

        if(gunLookScript != null)
        {
            gunLookScript.enabled = true;
        }
    }

    // Method adjusts values and enabled scripts for ending possessions
    public void EndPossession()
    {
        rb.isKinematic = true;
        agent.enabled = true;
        movementScript.enabled = true;

        if (shootScript != null)
        {
            shootScript.enabled = true;
        }


        if (possessedMovementScript != null)
        {
            possessedMovementScript.enabled = false;
        }

        if(possessedShootScript != null)
        {
            possessedShootScript.enabled = false;
        }

        if (gunLookScript != null)
        {
            gunLookScript.enabled = false;
        }
    }
}
