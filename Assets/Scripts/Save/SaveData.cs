using System;

[Serializable]
public class SaveData
{
    public Difficulty difficulty;
    public int gold;
    public int elixirs;
    public int[] tiers;
    public long savedAtTicks;

    public DateTime SavedAt => new DateTime(savedAtTicks, DateTimeKind.Local);
}
