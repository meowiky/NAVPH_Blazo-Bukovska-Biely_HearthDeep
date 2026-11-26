using TMPro;
using UnityEngine.UI;

public static class MenuButtonExtensions
{
    private const float DisabledLabelAlpha = 0.35f;

    public static void SetAvailable(this Button button, bool available)
    {
        button.interactable = available;
        foreach (TMP_Text label in button.GetComponentsInChildren<TMP_Text>(true))
            label.alpha = available ? 1f : DisabledLabelAlpha;
    }
}
