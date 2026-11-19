using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Casino")]
public class CasinoData : ScriptableObject
{
    [SerializeField] private int[] maxBet = { 0, 50, 100, 250 };

    public int GetMaxBet(int tier) => maxBet[Mathf.Clamp(tier, 0, maxBet.Length - 1)];
}
