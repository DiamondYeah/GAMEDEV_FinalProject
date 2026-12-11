
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject pausePanel;
    [SerializeField]
    private EndScreenUI endScreen;
    [SerializeField]
    private SettingsMenuUI settingsScript;
    [SerializeField]
    private PlayerController script;

    [Space(10)]
    [Header("Button References")]
    [SerializeField]
    private Button resumeButton;
    [SerializeField]
    private Button settingsButton;
    [SerializeField]
    private Button restartButton;
    [SerializeField]
    private Button mainmenuButton;

    [Header("Scene Management")]
    [SerializeField]
    private string menuSceneName = "MainMenu";

    [SerializeField]
    private PlayerInput input;
    private InputAction pauseAction;

    public static bool isPaused { get; private set; } = false;
    private bool isOnTowerView = true;


    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        resumeButton.onClick.AddListener(OnPausePressed);
        settingsButton.onClick.AddListener(OpenSettings);
        restartButton.onClick.AddListener(RestartLevel);
        mainmenuButton.onClick.AddListener(ReturnToMenu);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pausePanel.SetActive(false);

        pauseAction = input.actions["Pause"];

        isPaused = false;
    }

    // Add events to be observed/performed when active
    private void OnEnable()
    {
        EventManager.CloseSettings += ShowPausePanel;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.CloseSettings -= ShowPausePanel;
    }

    // Update is called once per frame
    void Update()
    {
        if (pauseAction.WasPressedThisFrame())
        {
            OnPausePressed();
        }
    }

    // Method enabled pause panel when called
    private void ShowPausePanel()
    {
        pausePanel.SetActive(true);
    }

    // Method hides pause panel and raises event to activate settings menu
    private void OpenSettings()
    {
        pausePanel.SetActive(false);
        EventManager.RaiseOpenSettings();
    }

    // This method is called when the pause action is performed
    private void OnPausePressed()
    {
        // If the end screen is active, do not allow pausing
        if (endScreen != null && endScreen.isEndScreenActive()) return;

        if (isPaused) Resume();
        else Pause();
    }

    // Pauses the game
    private void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        //script.DisableActions();
    }

    // Resumes the game
    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        if (isOnTowerView)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void RestartLevel()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
