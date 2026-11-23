using UnityEngine;

public static class GameSettings
{
    public static Difficulty Difficulty { get; set; } = Difficulty.Medium;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSettings()
    {
        Difficulty = Difficulty.Medium;
    }
}
