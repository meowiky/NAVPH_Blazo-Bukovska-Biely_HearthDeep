using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Alchemist")]
public class AlchemistData : ScriptableObject
{
    [SerializeField] private string[] unlocks = { "", "Healing", "Speed", "Resistance" };

    public List<string> GetUnlocked(int tier)
    {
        List<string> unlocked = new();
        int last = Mathf.Clamp(tier, 0, unlocks.Length - 1);
        for (int i = 0; i <= last; i++)
        {
            if (!string.IsNullOrEmpty(unlocks[i]))
                unlocked.Add(unlocks[i]);
        }
        return unlocked;
    }
}
