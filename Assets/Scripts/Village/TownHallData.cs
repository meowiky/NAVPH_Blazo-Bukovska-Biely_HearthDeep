using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Town Hall")]
public class TownHallData : ScriptableObject
{
    [SerializeField] private int[] maxHealth = { 100, 120, 140, 170 };

    public int GetMaxHealth(int tier) => maxHealth[Mathf.Clamp(tier, 0, maxHealth.Length - 1)];
}
