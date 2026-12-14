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

    private bool paused;

    private void Awake()
    {
        resumeButton.onClick.AddListener(Resume);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        controlsButton.onClick.AddListener(() => ShowControls(true));
        backButton.onClick.AddListener(() => ShowControls(false));
        window.SetActive(false);
    }

    private void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (controlsPanel.activeSelf)
            ShowControls(false);
        else if (paused)
            Resume();
        // game is already frozen by something else (run summary or win screen)
        else if (Time.timeScale > 0f)
            Pause();
    }

    public void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
        ShowControls(false);
        window.SetActive(true);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        window.SetActive(false);
    }

    private void ShowControls(bool show)
    {
        pausePanel.SetActive(!show);
        controlsPanel.SetActive(show);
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
