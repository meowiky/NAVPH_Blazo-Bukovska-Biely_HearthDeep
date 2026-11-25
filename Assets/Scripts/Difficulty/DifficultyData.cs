using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Difficulty")]
public class DifficultyData : ScriptableObject
{
    [Header("Gold lost on death (%)")]
    [SerializeField, Range(0, 100)] private int easy = 50;
    [SerializeField, Range(0, 100)] private int medium = 75;
    [SerializeField, Range(0, 100)] private int hard = 100;

    // Pokracoval som v tejto skaredej semantike xD
    [Header("Enemy health (x)")]
    [SerializeField] private float easyHealth = 0.75f;
    [SerializeField] private float mediumHealth = 1f;
    [SerializeField] private float hardHealth = 1.25f;

    [Header("Enemy damage (x)")]
    [SerializeField] private float easyDamage = 0.75f;
    [SerializeField] private float mediumDamage = 1f;
    [SerializeField] private float hardDamage = 1.25f;

    [Header("Gold dropped (x)")]
    [SerializeField] private float easyGold = 1.25f;
    [SerializeField] private float mediumGold = 1f;
    [SerializeField] private float hardGold = 0.75f;

    public int GetGoldLostOnDeath(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => easy,
        Difficulty.Hard => hard,
        _ => medium
    };

    public float GetHealthMultiplier(Difficulty difficulty) => Pick(difficulty, easyHealth, mediumHealth, hardHealth);
    public float GetDamageMultiplier(Difficulty difficulty) => Pick(difficulty, easyDamage, mediumDamage, hardDamage);
    public float GetGoldMultiplier(Difficulty difficulty) => Pick(difficulty, easyGold, mediumGold, hardGold);

    private static float Pick(Difficulty difficulty, float easyValue, float mediumValue, float hardValue) => difficulty switch
    {
        Difficulty.Easy => easyValue,
        Difficulty.Hard => hardValue,
        _ => mediumValue
    };
}
