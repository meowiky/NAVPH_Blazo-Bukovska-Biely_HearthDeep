using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private UnityEditor.SceneAsset villageScene;
#endif
    [SerializeField, HideInInspector] private string villageSceneName;

    [Header("Screens")]
    [SerializeField] private GameObject mainScreen;
    [SerializeField] private SaveSlotsScreen saveSlotsScreen;
    [SerializeField] private DifficultyScreen difficultyScreen;
    [SerializeField] private SettingsScreen settingsScreen;

    [Header("Main buttons")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        continueButton.onClick.AddListener(ContinueGame);
        newGameButton.onClick.AddListener(() => ShowSaveSlots(SaveSlotsScreen.Mode.NewGame));
        loadButton.onClick.AddListener(() => ShowSaveSlots(SaveSlotsScreen.Mode.Load));
        settingsButton.onClick.AddListener(ShowSettings);
        quitButton.onClick.AddListener(Quit);
        settingsScreen.Closed += ShowMain;
    }

    private void Start()
    {
        ShowMain();
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (saveSlotsScreen.gameObject.activeSelf)
            saveSlotsScreen.Back();
        else if (difficultyScreen.gameObject.activeSelf)
            difficultyScreen.Back();
        else if (settingsScreen.gameObject.activeSelf)
            ShowMain();
    }

    public void ShowMain()
    {
        bool hasSave = SaveSystem.MostRecentSlot() >= 0;
        continueButton.SetAvailable(hasSave);
        loadButton.SetAvailable(hasSave);
        Show(mainScreen);
    }

    public void ShowSaveSlots(SaveSlotsScreen.Mode mode)
    {
        Show(saveSlotsScreen.gameObject);
        saveSlotsScreen.Open(mode);
    }

    public void ShowDifficulty(int slot)
    {
        Show(difficultyScreen.gameObject);
        difficultyScreen.Open(slot);
    }

    public void ShowSettings()
    {
        Show(settingsScreen.gameObject);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(villageSceneName);
    }

    private void ContinueGame()
    {
        int slot = SaveSystem.MostRecentSlot();
        if (slot >= 0 && SaveSystem.Load(slot))
            StartGame();
    }

    private void Show(GameObject screen)
    {
        mainScreen.SetActive(screen == mainScreen);
        saveSlotsScreen.gameObject.SetActive(screen == saveSlotsScreen.gameObject);
        difficultyScreen.gameObject.SetActive(screen == difficultyScreen.gameObject);
        settingsScreen.gameObject.SetActive(screen == settingsScreen.gameObject);
    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        villageSceneName = villageScene != null ? villageScene.name : "";
    }
#endif
}
