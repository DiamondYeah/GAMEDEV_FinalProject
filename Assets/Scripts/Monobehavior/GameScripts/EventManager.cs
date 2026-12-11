using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    // Game Events
    public static event Action ResetGame;

    // Hopping Events
    public static event Action StartPossession;
    public static event Action EndPossession;

    // Player Events
    public static event Action<float, float> UpdateHealth;
    public static event Action<float, float> UpdateStamina;
    public static event Action<float, float> UpdateControlTime;
    public static event Action<float> DamagePlayer;
    public static event Action<string> LostAllHealth;

    // UI Events
    public static event Action OpenSettings;
    public static event Action CloseSettings;
    public static event Action OpenLevelSelect;
    public static event Action CloseLevelSelect;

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

    // UI Events Functions
    public static void RaiseOpenSettings() => OpenSettings?.Invoke();
    public static void RaiseCloseSettings() => CloseSettings?.Invoke();
    public static void RaiseOpenLevelSelect() => OpenLevelSelect?.Invoke();
    public static void RaiseCloseLevelSelect() => CloseLevelSelect?.Invoke();
}
