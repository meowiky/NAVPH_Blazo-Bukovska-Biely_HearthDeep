using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TierUpgrade : MonoBehaviour
{
    [SerializeField] private BuildingType type;
    [SerializeField] private int[] costs = { 60, 200, 450 };
    [SerializeField] private TMP_Text tierText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text upgradeLabel;

    private int Cost => costs[Mathf.Clamp(VillageProgress.GetTier(type), 0, costs.Length - 1)];

    private void OnEnable()
    {
        VillageProgress.Changed += OnProgressChanged;
        Wallet.Changed += Refresh;
        upgradeButton.onClick.AddListener(Upgrade);
        Refresh();
    }

    private void OnDisable()
    {
        VillageProgress.Changed -= OnProgressChanged;
        Wallet.Changed -= Refresh;
        upgradeButton.onClick.RemoveListener(Upgrade);
    }

    private void Upgrade()
    {
        int cost = Cost;
        if (!VillageProgress.CanUpgrade(type) || Wallet.Gold < cost)
            return;

        Wallet.TrySpend(cost);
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
        upgradeButton.interactable = canUpgrade && Wallet.Gold >= Cost;
        upgradeLabel.text = canUpgrade ? $"{(tier == 0 ? "Rebuild" : "Upgrade")} {Cost}g" : "Max tier";
    }
}
