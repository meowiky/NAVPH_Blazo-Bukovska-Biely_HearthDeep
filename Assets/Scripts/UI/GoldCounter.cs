using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class GoldCounter : MonoBehaviour
{
    public enum Source
    {
        Run,
        Village
    }

    [SerializeField] private Source source;
    [SerializeField] private string format = "{0}";

    private TextMeshProUGUI label;

    private void Awake()
    {
        label = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        Wallet.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Wallet.Changed -= Refresh;
    }

    private void Refresh()
    {
        label.text = string.Format(format, source == Source.Run ? Wallet.RunGold : Wallet.Gold);
    }
}
