using UnityEngine;

public class TownHallStats : BuildingStatsView
{
    [SerializeField] private TownHallData townHall;

    protected override BuildingType Type => BuildingType.TownHall;

    protected override string Describe(int tier) => $"Max HP {townHall.GetMaxHealth(tier)}";
}
