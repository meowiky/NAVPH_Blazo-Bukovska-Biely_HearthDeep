using System;
using UnityEngine;

public static class VillageProgress
{
    public const int MaxTier = 3;

    private static int[] tiers = new int[Enum.GetValues(typeof(BuildingType)).Length];

    public static event Action<BuildingType> Changed;

    public static int GetTier(BuildingType building) => tiers[(int)building];

    public static bool CanUpgrade(BuildingType building) => GetTier(building) < MaxTier;

    public static void Upgrade(BuildingType building)
    {
        if (!CanUpgrade(building))
            return;

        tiers[(int)building]++;
        Changed?.Invoke(building);
    }

    // Domain reload is disabled in this project, so statics survive between play sessions unless reset here.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetProgress()
    {
        tiers = new int[tiers.Length];
        Changed = null;
    }
}
