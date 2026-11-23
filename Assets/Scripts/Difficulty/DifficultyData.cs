using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Difficulty")]
public class DifficultyData : ScriptableObject
{
    [Header("Gold lost on death (%)")]
    [SerializeField, Range(0, 100)] private int easy = 50;
    [SerializeField, Range(0, 100)] private int medium = 75;
    [SerializeField, Range(0, 100)] private int hard = 100;

    public int GetGoldLostOnDeath(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => easy,
        Difficulty.Hard => hard,
        _ => medium
    };
}
