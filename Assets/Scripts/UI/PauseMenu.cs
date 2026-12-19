using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ESC opens/closes the pause window and freezes the game.
public class PauseMenu : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private UnityEditor.SceneAsset mainMenuScene;
#endif
    [SerializeField, HideInInspector] private string mainMenuSceneName;

    [SerializeField] private GameObject window;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Controls")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button backButton;

    [Header("Settings")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private SettingsScreen settings;
    [SerializeField] private Button settingsButton;

    private bool paused;

    private void Awake()
    {
        resumeButton.onClick.AddListener(Resume);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        controlsButton.onClick.AddListener(() => ShowPanel(controlsPanel));
        backButton.onClick.AddListener(() => ShowPanel(pausePanel));
        settingsButton.onClick.AddListener(() => ShowPanel(settingsPanel));
        settings.Closed += () => ShowPanel(pausePanel);
        window.SetActive(false);
    }

    private void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (controlsPanel.activeSelf || settingsPanel.activeSelf)
            ShowPanel(pausePanel);
        else if (paused)
            Resume();
        // game is already frozen by something else (run summary or win screen),
        // or this Esc closes a building window in the village
        else if (Time.timeScale > 0f && !BuildingWindow.EscapeHandled)
            Pause();
    }

    public void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
        ShowPanel(pausePanel);
        window.SetActive(true);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        window.SetActive(false);
    }

    private void ShowPanel(GameObject panel)
    {
        pausePanel.SetActive(panel == pausePanel);
        controlsPanel.SetActive(panel == controlsPanel);
        settingsPanel.SetActive(panel == settingsPanel);
    }

    private void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        mainMenuSceneName = mainMenuScene != null ? mainMenuScene.name : "";
    }
#endif
}
