using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Shieldmaster")]
public class ShieldmasterData : ScriptableObject
{
    [SerializeField] private int[] damageReduction = { 0, 10, 20, 30 };

    public int GetDamageReduction(int tier) => damageReduction[Mathf.Clamp(tier, 0, damageReduction.Length - 1)];
}
