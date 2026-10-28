using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterSpriteAnimator : MonoBehaviour
{
    [SerializeField] private CharacterMotor motor;

    [Header("Walk")]
    [SerializeField] private DirectionalSprites walk;
    [SerializeField] private float walkFrameTime = 0.1f;

    [Header("Jump")]
    [SerializeField] private DirectionalSprites jump;
    [SerializeField] private float[] jumpFrameTimes = { 0.1f, 0.2f, 0.1f, 0.12f, 0.1f };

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
        if (motor.IsJumping)
        {
            walkTime = 0f;
            Sprite[] jumpFrames = jump.Get(motor.Facing);
            spriteRenderer.sprite = jumpFrames[GetJumpFrame(jumpFrames.Length)];
            return;
        }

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

    private int GetJumpFrame(int frameCount)
    {
        float totalTime = 0f;
        foreach (float frameTime in jumpFrameTimes)
            totalTime += frameTime;

        float time = motor.JumpProgress * totalTime;
        for (int i = 0; i < frameCount - 1 && i < jumpFrameTimes.Length; i++)
        {
            time -= jumpFrameTimes[i];
            if (time < 0f)
                return i;
        }

        return frameCount - 1;
    }
}
