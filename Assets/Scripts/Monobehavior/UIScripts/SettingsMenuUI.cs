using UnityEngine;
using UnityEngine.Audio;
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

    [Space(10)]

    [Header("Audio")]
    [SerializeField, Tooltip("Audio Mixer that will have its volume adjusted when playing audio")]
    private AudioMixer mixer;
    [SerializeField, Tooltip("Must match the exposed parameter name in the mixer, and AudioManager's mixerMasterParam")]
    private string mixerVolumeParam = "MasterVolume";


    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        volumeSlider.onValueChanged.AddListener(SetVolume);
        lookSensitivitySlider.onValueChanged.AddListener(SetLookSensitivity);
        backSettingsButton.onClick.AddListener(CloseSettings);
    }

    private void Start()
    {
        // Apply the saved volume on scene load (Start, because SetFloat can be ignored in Awake)
        ApplyVolume(PlayerPrefs.GetFloat(volumeSave, 1f));
    }


    // Add events to be observed/performed when active
    private void OnEnable()
    {

        volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(volumeSave, 1f));
        lookSensitivitySlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(lookSensitivitySave, 0.8f));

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
        ApplyVolume(value);
        PlayerPrefs.SetFloat(volumeSave, value);
    }

    // Method closes settings panel when called
    private void SetLookSensitivity(float value)
    {
        PlayerPrefs.SetFloat(lookSensitivitySave, value);

        EventManager.RaiseLookSensitivityChanged(value); // Raise event for look sensitivity changed
    }

    private void ApplyVolume(float volume)
    {
        mixer.SetFloat(mixerVolumeParam, Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f); // Convert linear 0-1 scale to logarithmic decibels of -80db to 0db
    }
}
