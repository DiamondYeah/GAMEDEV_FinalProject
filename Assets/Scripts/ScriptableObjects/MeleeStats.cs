using UnityEngine;

[CreateAssetMenu(fileName = "MeleeStats", menuName = "Scriptable Objects/MeleeStats")]
public class MeleeStats : ScriptableObject
{
    [Header("Gun Settings")]
    [Tooltip("Determins the delay between shots")]
    public float timeBetweenAttacks = 0.8f;
    [Tooltip("Damage of gun when bullet hits target")]
    public float meleeDamage = 25f;
}
