using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField, Tooltip("Reference for the settings panel itself")]
    private GameObject settingsPanel;
    [SerializeField, Tooltip("Slider for adjusting volume")]
    private Slider volumeSlider;
    [SerializeField, Tooltip("Slider for adjusting look sensitivity")]
    private Slider lookSensitivitySlider;
    [SerializeField, Tooltip("Button for leaving settings panel")]
    private Button backSettingsButton;

    [Space(10)]

    [Header("Player Prefs Settings")]
    [SerializeField, Tooltip("Name for Saving Volume")]
    private string volumeSave = "Volume";
    [SerializeField, Tooltip("Name for Saving Look Sensitivity")]
    private string lookSensitivitySave = "LookSensitivity";


    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        volumeSlider.onValueChanged.AddListener(SetVolume);
        lookSensitivitySlider.onValueChanged.AddListener(SetLookSensitivity);
        backSettingsButton.onClick.AddListener(CloseSettings);
    }


    // Add events to be observed/performed when active
    private void OnEnable()
    {
        volumeSlider.value = PlayerPrefs.GetInt(volumeSave, 0);
        lookSensitivitySlider.value = PlayerPrefs.GetInt(lookSensitivitySave, 0);

        EventManager.OpenSettings += OpenSettings;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.OpenSettings -= OpenSettings;
    }


    // Method opens settings panel when called
    private void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    // Method closes settings panel when called
    private void CloseSettings()
    {
        PlayerPrefs.Save(); // Save settings
        settingsPanel.SetActive(false);
        EventManager.RaiseCloseSettings();
    }

    // Method closes settings panel when called
    private void SetVolume(float value)
    {
        PlayerPrefs.SetFloat(volumeSave, value);
    }

    // Method closes settings panel when called
    private void SetLookSensitivity(float value)
    {
        PlayerPrefs.SetFloat(lookSensitivitySave, value);
    }
}
