using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(SortingGroup))]
public class CharacterSpriteAnimator : MonoBehaviour
{
    [SerializeField] private CharacterMotor motor;

    [Header("Walk")]
    [SerializeField] private int walkFrameCount = 8;
    [SerializeField] private float walkFrameTime = 0.1f;

    private CharacterLayer[] layers;
    private float walkTime;

    private void Awake()
    {
        layers = GetComponentsInChildren<CharacterLayer>();
        if (motor == null)
            motor = GetComponentInParent<CharacterMotor>();
    }

    private void LateUpdate()
    {
        int frame = 0;
        if (motor.IsMoving)
        {
            walkTime += Time.deltaTime;
            frame = (int)(walkTime / walkFrameTime) % walkFrameCount;
        }
        else
        {
            walkTime = 0f;
        }

        foreach (CharacterLayer layer in layers)
            layer.Show(motor.Facing, frame);
    }
}
