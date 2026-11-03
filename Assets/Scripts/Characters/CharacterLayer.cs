using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterLayer : MonoBehaviour
{
    [SerializeField] private CharacterPart part;
    [SerializeField] private Color color = Color.white;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Refresh();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null)
                return;

            spriteRenderer = GetComponent<SpriteRenderer>();
            Refresh();
        };
    }
#endif

    public void Show(FacingDirection facing, int frame)
    {
        if (part == null)
            return;

        Sprite[] frames = part.GetWalk(facing);
        if (frames != null && frames.Length > 0)
            spriteRenderer.sprite = frames[frame % frames.Length];
    }

    private void Refresh()
    {
        spriteRenderer.enabled = part != null;
        spriteRenderer.color = color;
        if (part == null)
            return;

        spriteRenderer.sortingOrder = (int)part.Slot;
        Show(FacingDirection.Down, 0);
    }
}
