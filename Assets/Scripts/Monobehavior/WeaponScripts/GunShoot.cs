using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class GunShoot : MonoBehaviour
{
    [Header("Gun Stats")]
    [SerializeField, Tooltip("Scriptable objects for gun and bullet stats")]
    private GunStats stats;

    [Space(10)]
    [SerializeField, Tooltip("Transform location where bullet will spawn")]
    private Transform muzzle;

    private float shootTimer;

    private AudioSource source;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();

        shootTimer = stats.timeBetweenShoots;
    }

    // Update is called once per frame
    void Update()
    {
        if(shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
        }
    }

    // Method fires a bullet towards the target based on their aim location
    public void Fire(Vector3 aimPoint)
    {
        // Return prematurely if timer is not yet finished
        if(shootTimer > 0f)
        {
            return;
        }
        shootTimer = stats.timeBetweenShoots;

        // Find direction to shoot bullet in and instantiate bullet prefab 
        Vector3 shootDiection = (aimPoint - muzzle.position).normalized;
        GameObject bullet = Instantiate(stats.bulletPrefab, muzzle.position, Quaternion.LookRotation(shootDiection));

        // Attempt to get the bullet script from prefab and instantitate its stats
        if(bullet.TryGetComponent<Bullet>(out Bullet script))
        {
            script.SetupStats(stats.bulletStats, stats);
        }

        AudioManager.Instance.PlayAudioFromCustomSource(AudioManager.PossibleAudios.Shoot, source);
    }
}
