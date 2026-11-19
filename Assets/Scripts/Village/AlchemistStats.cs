using System.Collections.Generic;
using UnityEngine;

public class AlchemistStats : BuildingStatsView
{
    [SerializeField] private AlchemistData alchemist;

    protected override BuildingType Type => BuildingType.Alchemist;

    protected override string Describe(int tier)
    {
        List<string> unlocked = alchemist.GetUnlocked(tier);
        return unlocked.Count == 0 ? "No potions" : "Potions\n" + string.Join("\n", unlocked);
    }
}
