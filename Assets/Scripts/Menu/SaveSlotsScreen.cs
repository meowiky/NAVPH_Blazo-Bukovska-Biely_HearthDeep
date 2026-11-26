using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlotsScreen : MonoBehaviour
{
    public enum Mode
    {
        NewGame,
        Load
    }

    [SerializeField] private MainMenu menu;
    [SerializeField] private Button[] slotButtons;
    [SerializeField] private TMP_Text[] slotDetails;
    [SerializeField] private Button backButton;
    [SerializeField] private GameObject overwriteNote;

    [Header("Overwrite confirm")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private TMP_Text confirmText;
    [SerializeField] private Button overwriteButton;
    [SerializeField] private Button cancelButton;

    private Mode mode;
    private int pendingSlot = -1;

    private void Awake()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i;
            slotButtons[i].onClick.AddListener(() => Pick(slot));
        }
        backButton.onClick.AddListener(Back);
        overwriteButton.onClick.AddListener(ConfirmOverwrite);
        cancelButton.onClick.AddListener(CloseConfirm);
    }

    public void Open(Mode newMode)
    {
        mode = newMode;
        overwriteNote.SetActive(mode == Mode.NewGame);
        CloseConfirm();

        for (int i = 0; i < slotButtons.Length; i++)
        {
            SaveData data = SaveSystem.Peek(i);
            slotDetails[i].text = data == null ? "Empty" : Describe(data);
            slotButtons[i].SetAvailable(mode == Mode.NewGame || data != null);
        }
    }

    public void Back()
    {
        if (confirmPanel.activeSelf)
            CloseConfirm();
        else
            menu.ShowMain();
    }

    private void Pick(int slot)
    {
        if (mode == Mode.Load)
        {
            if (SaveSystem.Load(slot))
                menu.StartGame();
            return;
        }

        if (SaveSystem.Peek(slot) == null)
        {
            menu.ShowDifficulty(slot);
            return;
        }

        pendingSlot = slot;
        confirmText.text = $"Overwrite Save File {slot + 1}?";
        confirmPanel.SetActive(true);
    }

    private void ConfirmOverwrite()
    {
        int slot = pendingSlot;
        CloseConfirm();
        menu.ShowDifficulty(slot);
    }

    private void CloseConfirm()
    {
        pendingSlot = -1;
        confirmPanel.SetActive(false);
    }

    private static string Describe(SaveData data)
    {
        string savedAt = data.SavedAt.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
        return $"{data.difficulty} · {data.gold} gold · last saved {savedAt}";
    }
}
