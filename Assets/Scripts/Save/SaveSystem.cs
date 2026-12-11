using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    public const int SlotCount = 3;

    public static int ActiveSlot { get; private set; } = -1;

    private static int lastSavedGold;
    private static int lastSavedElixirs;

    public static SaveData Peek(int slot)
    {
        string path = PathFor(slot);
        if (!File.Exists(path))
            return null;

        try
        {
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Could not read save file {slot + 1}: {e.Message}");
            return null;
        }
    }

    public static int MostRecentSlot()
    {
        int best = -1;
        long bestTicks = long.MinValue;
        for (int slot = 0; slot < SlotCount; slot++)
        {
            SaveData data = Peek(slot);
            if (data != null && data.savedAtTicks > bestTicks)
            {
                best = slot;
                bestTicks = data.savedAtTicks;
            }
        }
        return best;
    }

    public static void StartNew(int slot, Difficulty difficulty)
    {
        Apply(difficulty, Wallet.StartingGold, null, 0);
        ActiveSlot = slot;
        Save();
    }

    public static bool Load(int slot)
    {
        SaveData data = Peek(slot);
        if (data == null)
            return false;

        Apply(data.difficulty, data.gold, data.tiers, data.elixirs);
        ActiveSlot = slot;
        return true;
    }

    public static void Save()
    {
        if (ActiveSlot < 0)
            return;

        var data = new SaveData
        {
            difficulty = GameSettings.Difficulty,
            gold = Wallet.Gold,
            elixirs = Elixirs.Banked,
            tiers = VillageProgress.GetTiers(),
            savedAtTicks = DateTime.Now.Ticks
        };

        try
        {
            File.WriteAllText(PathFor(ActiveSlot), JsonUtility.ToJson(data, true));
            lastSavedGold = data.gold;
            lastSavedElixirs = data.elixirs;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Could not write save file {ActiveSlot + 1}: {e.Message}");
        }
    }

    private static void Apply(Difficulty difficulty, int gold, int[] tiers, int elixirs)
    {
        ActiveSlot = -1;
        GameSettings.Difficulty = difficulty;
        Wallet.Restore(gold);
        VillageProgress.Restore(tiers);
        Elixirs.Restore(elixirs);
        lastSavedGold = Wallet.Gold;
        lastSavedElixirs = Elixirs.Banked;
    }

    private static string PathFor(int slot) => Path.Combine(Application.persistentDataPath, $"save{slot + 1}.json");

    // Wallet.Changed also fires for run gold, so only banked gold changes trigger a write.
    private static void OnWalletChanged()
    {
        if (Wallet.Gold != lastSavedGold)
            Save();
    }

    private static void OnElixirsChanged()
    {
        if (Elixirs.Banked != lastSavedElixirs)
            Save();
    }

    private static void OnProgressChanged(BuildingType building) => Save();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSaveSystem()
    {
        ActiveSlot = -1;
        lastSavedGold = 0;
        lastSavedElixirs = 0;
    }

    // Runs after the SubsystemRegistration resets in Wallet and VillageProgress have cleared their events.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void HookAutosave()
    {
        Wallet.Changed += OnWalletChanged;
        VillageProgress.Changed += OnProgressChanged;
        Elixirs.Changed += OnElixirsChanged;
    }
}
