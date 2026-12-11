using TMPro;
using Unity.AI.MCP.Editor.Tools;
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
    private WeaponLook weaponLookScript;

    // Refernces
    private Rigidbody rb;
    private NavMeshAgent agent;
    private EnemyMovement movementScript;
    private EnemyShoot shootScript;
    private EnemyMelee meleeScript;
    private PossessedMovement possessedMovementScript;
    private PossessedShoot possessedShootScript;
    private PossessableMelee possessedMeleeScript;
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
        possessedMovementScript = GetComponent<PossessedMovement>();
        render = GetComponent<Renderer>();

        if(GetComponent<PossessedShoot>() != null)
        {
            shootScript = GetComponent<EnemyShoot>();
            possessedShootScript = GetComponent<PossessedShoot>();
        }
        else if(GetComponent<PossessableMelee>() != null)
        {
            meleeScript = GetComponent<EnemyMelee>();
            possessedMeleeScript = GetComponent<PossessableMelee>();
        }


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

        if (possessedMeleeScript != null)
        {
            possessedMeleeScript.enabled = false;
        }

        if (weaponLookScript != null)
        {
            weaponLookScript.enabled = false;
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

    // Getter for PossessedMelee
    public PossessableMelee GetPossessedMelee()
    {
        return possessedMeleeScript;
    }

    // Getter for WeaponLook
    public WeaponLook GetWeaponLook()
    {
        return weaponLookScript;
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

        // Disable shoot script if given
        if(shootScript != null)
        {
            shootScript.enabled = false;
        }

        // Disable melee script if given
        if (meleeScript != null)
        {
            meleeScript.enabled = false;
        }

        // Enable possessing scripts
        if (possessedMovementScript != null)
        {
            possessedMovementScript.enabled = true;
        }

        if(possessedShootScript != null)
        {
            possessedShootScript.enabled = true;
        }

        if (possessedMeleeScript != null)
        {
            possessedMeleeScript.enabled = true;
        }

        if (weaponLookScript != null)
        {
            weaponLookScript.enabled = true;
        }
    }

    // Method adjusts values and enabled scripts for ending possessions
    public void EndPossession()
    {
        rb.isKinematic = true;
        agent.enabled = true;
        movementScript.enabled = true;

        // Enable shoot script if given
        if(shootScript != null)
        { 
            shootScript.enabled = true;
        }

        // Disable melee script if given
        if (meleeScript != null)
        {
            meleeScript.enabled = true;
        }

        // Disable possessing scripts
        if (possessedMovementScript != null)
        {
            possessedMovementScript.enabled = false;
        }

        if(possessedShootScript != null)
        {
            possessedShootScript.enabled = false;
        }

        if (possessedMeleeScript != null)
        {
            possessedMeleeScript.enabled = false;
        }

        if (weaponLookScript != null)
        {
            weaponLookScript.enabled = false;
        }
    }
}
