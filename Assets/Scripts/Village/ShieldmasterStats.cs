using UnityEngine;

public class ShieldmasterStats : BuildingStatsView
{
    [SerializeField] private ShieldmasterData shieldmaster;

    protected override BuildingType Type => BuildingType.Shieldmaster;

    protected override string Describe(int tier) => $"Damage reduction {shieldmaster.GetDamageReduction(tier)}%";
}
