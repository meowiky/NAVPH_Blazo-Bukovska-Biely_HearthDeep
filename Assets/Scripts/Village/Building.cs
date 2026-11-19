using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class Building : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private BuildingType type;
    [SerializeField] private string displayName;
    [SerializeField] private GameObject[] tierLooks;
    [SerializeField] private TextMesh label;
    [SerializeField] private BuildingWindow window;

    private void OnEnable()
    {
        VillageProgress.Changed += OnProgressChanged;
        Refresh();
    }

    private void OnDisable()
    {
        VillageProgress.Changed -= OnProgressChanged;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && window != null)
            window.Open();
    }

    private void OnProgressChanged(BuildingType changed)
    {
        if (changed == type)
            Refresh();
    }

    private void Refresh()
    {
        int tier = VillageProgress.GetTier(type);
        for (int i = 0; i < tierLooks.Length; i++)
            tierLooks[i].SetActive(i == tier);

        if (label != null)
            label.text = tier == 0 ? $"Ruin: {displayName}" : $"{displayName} T{tier}";
    }
}
