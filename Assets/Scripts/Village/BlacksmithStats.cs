using UnityEngine;

public class BlacksmithStats : BuildingStatsView
{
    [SerializeField] private SwordData sword;

    protected override BuildingType Type => BuildingType.Blacksmith;

    protected override string Describe(int tier)
    {
        SwordTier swordTier = sword.GetTier(tier);
        return $"{swordTier.Name}\nDamage {swordTier.Damage}\nReach {swordTier.Reach}";
    }
}
