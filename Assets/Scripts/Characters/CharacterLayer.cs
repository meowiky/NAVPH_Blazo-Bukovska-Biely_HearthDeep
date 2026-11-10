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

    public void Show(CharacterAnimation animation, FacingDirection facing, int frame)
    {
        if (part == null)
            return;

        Sprite[] frames = part.Get(animation, facing);
        spriteRenderer.sprite = frames != null && frames.Length > 0 ? frames[frame % frames.Length] : null;
    }

    public void SetPart(CharacterPart newPart)
    {
        part = newPart;
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        Refresh();
    }

    public void SetAlpha(float alpha)
    {
        spriteRenderer.color = new Color(color.r, color.g, color.b, color.a * alpha);
    }

    private void Refresh()
    {
        spriteRenderer.enabled = part != null;
        spriteRenderer.color = color;
        if (part == null)
            return;

        spriteRenderer.sortingOrder = (int)part.Slot;
        Show(CharacterAnimation.Walk, FacingDirection.Down, 0);
    }
}
