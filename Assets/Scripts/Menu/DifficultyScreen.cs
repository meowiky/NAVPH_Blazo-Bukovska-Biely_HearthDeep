using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DifficultyScreen : MonoBehaviour
{
    [SerializeField] private MainMenu menu;
    [SerializeField] private DifficultyData difficultyData;
    [Tooltip("Ordered Easy, Medium, Hard")]
    [SerializeField] private Button[] difficultyButtons;
    [Tooltip("Ordered Easy, Medium, Hard")]
    [SerializeField] private TMP_Text[] descriptions;
    [SerializeField] private Button backButton;

    private int slot = -1;

    private void Awake()
    {
        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            Difficulty difficulty = (Difficulty)i;
            difficultyButtons[i].onClick.AddListener(() => Pick(difficulty));
        }
        backButton.onClick.AddListener(Back);
    }

    public void Open(int targetSlot)
    {
        slot = targetSlot;
        for (int i = 0; i < descriptions.Length; i++)
            descriptions[i].text = Describe((Difficulty)i);
    }

    public void Back()
    {
        menu.ShowSaveSlots(SaveSlotsScreen.Mode.NewGame);
    }

    private void Pick(Difficulty difficulty)
    {
        if (slot < 0)
            return;

        SaveSystem.StartNew(slot, difficulty);
        menu.StartGame();
    }

    private string Describe(Difficulty difficulty)
    {
        int lost = difficultyData.GetGoldLostOnDeath(difficulty);
        string gold = lost >= 100 ? "lose all carried gold on death" : $"lose {lost} % of carried gold on death";

        float health = difficultyData.GetHealthMultiplier(difficulty);
        string enemies = health < 1f ? "weaker enemies" : health > 1f ? "stronger enemies" : "normal enemies";

        return $"{gold} · {enemies}";
    }
}
