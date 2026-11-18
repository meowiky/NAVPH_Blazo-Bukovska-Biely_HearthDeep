using TMPro;
using UnityEngine;

public abstract class BuildingStatsView : MonoBehaviour
{
    [SerializeField] private TMP_Text currentStats;
    [SerializeField] private TMP_Text nextStats;

    protected abstract BuildingType Type { get; }

    protected abstract string Describe(int tier);

    private void OnEnable()
    {
        VillageProgress.Changed += OnProgressChanged;
        Refresh();
    }

    private void OnDisable()
    {
        VillageProgress.Changed -= OnProgressChanged;
    }

    private void OnProgressChanged(BuildingType changed)
    {
        if (changed == Type)
            Refresh();
    }

    private void Refresh()
    {
        int tier = VillageProgress.GetTier(Type);
        currentStats.text = "Current\n\n" + Describe(tier);
        nextStats.text = VillageProgress.CanUpgrade(Type)
            ? "Next\n\n" + Describe(tier + 1)
            : "Next\n\nMax tier";
    }
}
