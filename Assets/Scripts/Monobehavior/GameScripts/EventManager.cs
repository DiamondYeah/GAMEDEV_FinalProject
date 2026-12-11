using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    // Game Events
    public static event Action ResetGame;
    public static event Action<string> PlayerIsAtEnd;
    public static event Action<string> PlayerLostAllHealth;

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

    // Setting Events Functions
    public static event Action<float> LookSensitivityChanged;

    // Game Events Functions
    public static void RaiseResetGame() => ResetGame?.Invoke();
    public static void RaisePlayerReachedEnd(string message) => PlayerIsAtEnd?.Invoke(message);
    public static void RaisePlayerLostAllHealth(string message) => PlayerLostAllHealth?.Invoke(message);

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

    // Setting Events Functions
    public static void RaiseLookSensitivityChanged(float value) => LookSensitivityChanged?.Invoke(value);
}
