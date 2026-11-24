using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum RunOutcome
{
    ReturnedSafely,
    Died,
    Victory
}

public class RunSummaryWindow : MonoBehaviour
{
    [SerializeField] private TMP_Text outcomeText;
    [SerializeField] private TMP_Text deepestFloorText;
    [SerializeField] private TMP_Text enemiesText;
    [SerializeField] private TMP_Text collectedText;
    [SerializeField] private TMP_Text lostText;
    [SerializeField] private TMP_Text bankedText;
    [SerializeField] private TMP_Text totalText;
    [SerializeField] private Button continueButton;

    private void Awake()
    {
        continueButton.onClick.AddListener(() => DungeonManager.Instance.LoadReturnScene());
    }

    public void Show(RunOutcome outcome, int deepestFloor, int enemies, int collected, int lost, int banked, int total)
    {
        if (outcome == RunOutcome.Died)
        {
            outcomeText.text = "DIED";
        }
        else if (outcome == RunOutcome.Victory)
        {
            outcomeText.text = "VICTORY";
        }
        else
        {
            outcomeText.text = "RETURNED SAFELY";
        }
        deepestFloorText.text = deepestFloor.ToString();
        enemiesText.text = enemies.ToString();
        collectedText.text = collected.ToString();
        lostText.text = lost.ToString();
        bankedText.text = banked.ToString();
        totalText.text = total.ToString();

        gameObject.SetActive(true);
    }
}
