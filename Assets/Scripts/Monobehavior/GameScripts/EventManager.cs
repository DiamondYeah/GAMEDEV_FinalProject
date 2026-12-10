using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    // Game Events
    public static event Action ResetGame;

    // Player Events
    public static event Action<float, float> UpdateHealth;
    public static event Action<float, float> UpdateStamina;
    public static event Action<float, float> UpdateControlTime;
    public static event Action<float> DamagePlayer;
    public static event Action<string> LostAllHealth;

    // Hopping Events
    public static event Action StartPossession;
    public static event Action EndPossession;

    // Game Events Functions
    public static void RaiseResetGame() => ResetGame?.Invoke();

    // Hopping Events Functions
    public static void RaiseStartPossession() => StartPossession.Invoke();
    public static void RaiseEndPossession() => EndPossession?.Invoke();

    // Player Events Functions
    public static void RaiseUpdateHealth(float health, float maxHealth) => UpdateHealth.Invoke(health, maxHealth);
    public static void RaiseUpdateStamina(float stamina, float maxStamina) => UpdateStamina?.Invoke(stamina, maxStamina);
    public static void RaiseUpdateControlTime(float controlTimeRemaining, float maxControlTime) => UpdateControlTime?.Invoke(controlTimeRemaining, maxControlTime);
    public static void RaiseLostAllHealth(string message) => LostAllHealth?.Invoke(message);
    public static void RaiseDamagePlayer(float damage) => DamagePlayer?.Invoke(damage);
}
