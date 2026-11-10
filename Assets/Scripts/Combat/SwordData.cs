using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Sword")]
public class SwordData : ScriptableObject
{
    [SerializeField] private SwordTier[] tiers;

    public int TierCount => tiers.Length;

    public SwordTier GetTier(int tier) => tiers[Mathf.Clamp(tier, 0, tiers.Length - 1)];
}
