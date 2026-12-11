using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectUI : MonoBehaviour
{
    [Serializable]
    public class Level
    {
        public Button buttonLevel;
        public String levelName;
    }

    [Header("References")]
    [SerializeField, Tooltip("Reference for the level select panel itself")]
    private GameObject levelSelectPanel;
    [SerializeField, Tooltip("Button for leaving level selection")]
    private Button backButton;

    [Space(10)]

    [Header("Level Management")]
    [SerializeField, Tooltip("Array where each element contians a button and what level it loads when clicked")]
    private Level[] levels;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        backButton.onClick.AddListener(CloseLevelSelection);

        // For eacah element, add a on click listener to the button to attach a level that will load once cliked
        foreach (Level level in levels)
        {
            level.buttonLevel.onClick.AddListener(() => SetupLevelLoad(level.levelName));
        }
    }

    // Add events to be observed/performed when active
    private void OnEnable()
    {
        EventManager.OpenLevelSelect += OpenLevelSelect;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.OpenLevelSelect -= OpenLevelSelect;
    }

    // Method loads level dependin on passed string
    private void SetupLevelLoad(string levelName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(levelName);
    }

    // Method opens settings panel when called
    private void OpenLevelSelect()
    {
        levelSelectPanel.SetActive(true);
    }

    // Method closes settings panel when called
    private void CloseLevelSelection()
    {
        levelSelectPanel.SetActive(false);
        EventManager.RaiseCloseLevelSelect();
    }
}
