using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TierUpgrade : MonoBehaviour
{
    [SerializeField] private BuildingType type;
    [SerializeField] private TMP_Text tierText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text upgradeLabel;

    private void OnEnable()
    {
        VillageProgress.Changed += OnProgressChanged;
        upgradeButton.onClick.AddListener(Upgrade);
        Refresh();
    }

    private void OnDisable()
    {
        VillageProgress.Changed -= OnProgressChanged;
        upgradeButton.onClick.RemoveListener(Upgrade);
    }

    private void Upgrade()
    {
        VillageProgress.Upgrade(type);
    }

    private void OnProgressChanged(BuildingType changed)
    {
        if (changed == type)
            Refresh();
    }

    private void Refresh()
    {
        int tier = VillageProgress.GetTier(type);
        tierText.text = tier == 0 ? "Ruin" : $"Tier {tier} / {VillageProgress.MaxTier}";

        bool canUpgrade = VillageProgress.CanUpgrade(type);
        upgradeButton.interactable = canUpgrade;
        upgradeLabel.text = canUpgrade ? (tier == 0 ? "Rebuild" : "Upgrade") : "Max tier";
    }
}
