using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class MeleeHit : MonoBehaviour
{
    [Header("Melee Stats")]
    [SerializeField, Tooltip("Scriptable objects for melee stats")]
    private MeleeStats stats;

    private float attackTimer;

    // Values for attacking
    private Animator anim;

    private AudioSource source;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get references
        anim = GetComponent<Animator>();
        source = GetComponent<AudioSource>();

        // Setup values
        attackTimer = stats.timeBetweenAttacks;
    }

    // Update is called once per frame
    void Update()
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }
    }

    // Method attacks target if they have IDamagable with meleeDamage from Melee Stats
    public void AttackTarget(Collider target = null)
    {
        // Return prematurely if timer is not yet finished
        if (attackTimer > 0f)
        {
            return;
        }
        attackTimer = stats.timeBetweenAttacks;

        anim.SetBool("IsAttacking", true);

        // Get IDamagable from target if possible and call function that makes target take damage
        if(target != null && target.TryGetComponent<IDamagable>(out IDamagable foundDamagable))
        {
            foundDamagable.TakeDamage(stats.meleeDamage);
        }

        AudioManager.Instance.PlayAudioFromCustomSource(AudioManager.PossibleAudios.Melee, source);

    }

    // Called as an animation event to return back to idle
    public void ReturnAnimToIdle()
    {
        anim.SetBool("IsAttacking", false);
    }
}
