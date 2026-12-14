using UnityEngine;

// Smoke effect left behind a dash, plays once
[RequireComponent(typeof(SpriteRenderer))]
public class DashTrail : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float frameTime = 0.05f;

    private SpriteRenderer spriteRenderer;
    private float age;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = frames[0];
    }

    private void Update()
    {
        age += Time.deltaTime;
        int frame = (int)(age / frameTime);
        if (frame >= frames.Length)
        {
            Destroy(gameObject);
            return;
        }

        spriteRenderer.sprite = frames[frame];
    }
}
