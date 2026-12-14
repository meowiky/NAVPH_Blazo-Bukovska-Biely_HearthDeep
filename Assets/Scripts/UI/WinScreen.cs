using UnityEngine;
using UnityEngine.UI;

// Shown after the final boss dies, CONTINUE opens the run summary
public class WinScreen : MonoBehaviour
{
    [SerializeField] private Button continueButton;

    private void Awake()
    {
        continueButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
            DungeonManager.Instance.ShowVictorySummary();
        });
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
}
