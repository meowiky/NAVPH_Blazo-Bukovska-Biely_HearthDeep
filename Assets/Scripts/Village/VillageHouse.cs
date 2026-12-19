using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class VillageHouse : MonoBehaviour
{
    [SerializeField] private int restoredAtTownHallTier = 1;
    [SerializeField] private Sprite ruin;
    [SerializeField] private Sprite restored;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        VillageProgress.Changed += OnProgressChanged;
        Refresh();
    }

    private void OnDisable()
    {
        VillageProgress.Changed -= OnProgressChanged;
    }

    private void OnProgressChanged(BuildingType changed)
    {
        if (changed == BuildingType.TownHall)
            Refresh();
    }

    private void Refresh()
    {
        bool isRestored = VillageProgress.GetTier(BuildingType.TownHall) >= restoredAtTownHallTier;
        spriteRenderer.sprite = isRestored ? restored : ruin;
    }
}
