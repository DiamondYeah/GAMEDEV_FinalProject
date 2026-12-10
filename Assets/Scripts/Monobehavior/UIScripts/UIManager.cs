using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("UI Player References")]
    [SerializeField, Tooltip("Reference Slider for Player Heath Bar")]
    private Slider playerHealthBar;
    [SerializeField, Tooltip("Reference Slider for Player Stamina Bar")]
    private Slider playerStaminaBar;

    [Header("UI Hopping References")]
    [SerializeField, Tooltip("Reference Slider for Player Hopping Timer")]
    private Slider hoppingTimerBar;

    // Variables store information on timer
    private bool timerisRunning;
    private float timePassed = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set certain UI to false
        HideHoppingTimer();
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.UpdateHealth += UpdateHealthBar;
        EventManager.UpdateStamina += UpdateStaminaBar;
        EventManager.UpdateControlTime += UpdateControlTimerBar;
        EventManager.StartPossession += ShowHoppingTimer;
        EventManager.EndPossession += HideHoppingTimer;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {

        EventManager.UpdateHealth -= UpdateHealthBar;
        EventManager.UpdateStamina -= UpdateStaminaBar;
        EventManager.UpdateControlTime -= UpdateControlTimerBar;
        EventManager.StartPossession -= ShowHoppingTimer;
        EventManager.EndPossession -= HideHoppingTimer;
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Method updates player Health UI by calculating percentage with health and maxHealth
    private void UpdateHealthBar(float health, float maxHealth)
    {
        playerHealthBar.value = Mathf.Max(0f, health / maxHealth);
    }

    // Method updates player Stamina UI by calculating percentage with stamina and maxStamina
    private void UpdateStaminaBar(float stamina, float maxStamina)
    {
        playerStaminaBar.value = Mathf.Max(0f, stamina / maxStamina);
    }

    // Method updates player Control Timer UI by calculating percentage with controlTimeRemaining and maxControlTime
    private void UpdateControlTimerBar(float controlTimeRemaining, float maxControlTime)
    {
        hoppingTimerBar.value = Mathf.Max(0f, controlTimeRemaining / maxControlTime);
    }

    // Method shows the hopping timer bar when called
    private void ShowHoppingTimer()
    {
        hoppingTimerBar.gameObject.SetActive(true);
    }

    // Method hides the hopping timer bar when called
    private void HideHoppingTimer()
    {
        hoppingTimerBar.gameObject.SetActive(false);
    }
}
