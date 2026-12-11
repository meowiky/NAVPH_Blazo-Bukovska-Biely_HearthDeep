using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ElixirCounter : MonoBehaviour
{
    [SerializeField] private string format = "{0}";

    private TextMeshProUGUI label;

    private void Awake()
    {
        label = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        Elixirs.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Elixirs.Changed -= Refresh;
    }

    private void Refresh()
    {
        label.text = string.Format(format, Elixirs.Total);
    }
}
