using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreenUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject EndScreenPanel;
    [SerializeField]
    private TMP_Text EndScreenMessage;

    [Space(10)]
    [Header("Button References")]
    [SerializeField]
    private Button restartButton;
    [SerializeField]
    private Button mainmenuButton;

    [SerializeField] string menuSceneName = "MainMenu";

    public static bool isPaused { get; private set; } = false;

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        restartButton.onClick.AddListener(RestartLevel);
        mainmenuButton.onClick.AddListener(ReturnToMenu);

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EndScreenPanel.SetActive(false);

        isPaused = false;
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.PlayerIsAtEnd += ShowEndScreen;
        EventManager.PlayerLostAllHealth += ShowEndScreen;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.PlayerIsAtEnd -= ShowEndScreen;
        EventManager.PlayerLostAllHealth -= ShowEndScreen;
    }

    public void ShowEndScreen(string message)
    {
        EndScreenMessage.text = message;
        
        EndScreenPanel.SetActive(true);

        // Pause the game
        Time.timeScale = 0f;

        // Unlock the cursor and make it visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isPaused = true;
    }

    public void RestartLevel()
    {
        // Resume the game
        Time.timeScale = 1f;

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        // Resume the game
        Time.timeScale = 1f;

        // Load the main menu scene
        SceneManager.LoadScene(menuSceneName);
    }

    public bool isEndScreenActive()
    {
        return EndScreenPanel.activeSelf;
    }
}
