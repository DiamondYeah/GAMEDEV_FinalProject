using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Debug Settings")]
    [SerializeField, Tooltip("Visualize hit radius of bullet")]
    private float hitRadius = 3f;

    // Scriptble object stats
    GunStats gunStats;
    BulletStats bulletStats;

    // Timer for bullet duration
    private float bulletLifetimeTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bulletLifetimeTimer = 1f; // Set so that bullet doesn't immediately destroy itself
    }

    // Provides visual of draw sphere in the scene
    private void OnDrawGizmos()
    {
        // Draw wireframe sphere around the posiiton
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }

    // Update is called once per frame
    void Update()
    {
        // Perform SphereCast to check for any hittable objects while it is travelling
        if(Physics.SphereCast(transform.position, bulletStats.hitRadius, transform.forward, out RaycastHit hit, bulletStats.bulletSpeed * Time.deltaTime, bulletStats.hitMask) 
           && hit.collider.TryGetComponent<IDamagable>(out IDamagable foundDamageable))
        {
            Debug.Log(hit.collider.name);

            foundDamageable.TakeDamage(gunStats.gunDamage);
            Destroy(gameObject);
        }

        transform.position += transform.forward * bulletStats.bulletSpeed * Time.deltaTime; // Continously travel forward

        // Continously decrease lifetime, and destroy bullet once it runs out
        bulletLifetimeTimer -= Time.deltaTime;
        if (bulletLifetimeTimer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    // Method setups bullet stats for script functions by accepting passed BulletStats scriptable object
    public void SetupStats(BulletStats bulletStats, GunStats gunStats)
    {
        this.bulletStats = bulletStats;
        this.gunStats = gunStats;

        hitRadius = bulletStats.hitRadius;
        bulletLifetimeTimer = bulletStats.bulletLifetime;
    }
}
