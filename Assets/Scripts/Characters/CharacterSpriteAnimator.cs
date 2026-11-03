using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterSpriteAnimator : MonoBehaviour
{
    [SerializeField] private CharacterMotor motor;

    [Header("Walk")]
    [SerializeField] private DirectionalSprites walk;
    [SerializeField] private float walkFrameTime = 0.1f;

    private SpriteRenderer spriteRenderer;
    private float walkTime;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (motor == null)
            motor = GetComponentInParent<CharacterMotor>();
    }

    private void LateUpdate()
    {
        Sprite[] walkFrames = walk.Get(motor.Facing);
        if (motor.IsMoving)
        {
            walkTime += Time.deltaTime;
            spriteRenderer.sprite = walkFrames[(int)(walkTime / walkFrameTime) % walkFrames.Length];
        }
        else
        {
            walkTime = 0f;
            spriteRenderer.sprite = walkFrames[0];
        }
    }
}
