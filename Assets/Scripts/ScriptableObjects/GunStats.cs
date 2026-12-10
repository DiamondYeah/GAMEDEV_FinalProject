using UnityEngine;

[CreateAssetMenu(fileName = "GunStats", menuName = "Scriptable Objects/GunStats")]
public class GunStats : ScriptableObject
{
    [Header("Bullet Reference")]
    [Tooltip("Bullet prefab that will be spawned when shooting")]
    public GameObject bulletPrefab;
    [Tooltip("Reference for the BulletStats scriptable object for bullet stats")]
    public BulletStats bulletStats;

    [Space(10)]

    [Header("Gun Settings")]
    [Tooltip("Determins the delay between shots")]
    public float timeBetweenShoots = 1.2f;
    [Tooltip("Damage of gun when bullet hits target")]
    public float gunDamage = 30f;
}
