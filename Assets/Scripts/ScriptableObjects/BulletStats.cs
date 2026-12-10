using UnityEngine;

[CreateAssetMenu(fileName = "BulletStats", menuName = "Scriptable Objects/BulletStats")]
public class BulletStats : ScriptableObject
{
    [Header("Bullet Settings")]
    [Tooltip("Layer Mask for objects that can be hit")]
    public LayerMask hitMask;
    [Tooltip("Determines how fast the bullet travels")]
    public float bulletSpeed = 5f;
    [Tooltip("Determines how long the bullet lasts")]
    public float bulletLifetime = 2.5f;
    [Tooltip("Size of the hit radius sphere")]
    public float hitRadius = 0.4f;
}
