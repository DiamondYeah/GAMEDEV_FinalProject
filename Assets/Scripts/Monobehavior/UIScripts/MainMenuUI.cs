using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject mainmenuPanel;

    [Space(10)]

    [Header("Button References")]
    [SerializeField]
    private Button selectLevelButton;
    [SerializeField]
    private Button tutorialButton;
    [SerializeField]
    private Button settingsButton;
    [SerializeField]
    private Button quitButton;

    [Header("Scene Names")]
    [SerializeField, Tooltip("Scene name for tutorial")] 
    private string tutorialSceneName = "Tutorial";

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        selectLevelButton.onClick.AddListener(OpenLevelSelect);
        tutorialButton.onClick.AddListener(StartTutorial);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);
    }


    // Add events to be observed/performed when active
    private void OnEnable()
    {
        EventManager.CloseSettings += ShowMainMenuPanel;
        EventManager.CloseLevelSelect += ShowMainMenuPanel;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.CloseSettings -= ShowMainMenuPanel;
        EventManager.CloseLevelSelect -= ShowMainMenuPanel;
    }

    // Method enabled main menu panel when called
    private void ShowMainMenuPanel()
    {
        mainmenuPanel.SetActive(true);
    }

    // Method hides main menu panel and raises event to activate settings menu
    private void OpenSettings()
    {
        mainmenuPanel.SetActive(false);
        EventManager.RaiseOpenSettings();
    }

    // Method hides main menu panel and raises event to activate settings menu
    private void OpenLevelSelect()
    {
        mainmenuPanel.SetActive(false);
        EventManager.RaiseOpenLevelSelect();
    }

    public void StartTutorial()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(tutorialSceneName);
    }

    public void QuitGame()
    {
        Application.Quit(); // Quit the built application
    }
}
