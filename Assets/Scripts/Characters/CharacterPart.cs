using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Character Part")]
public class CharacterPart : ScriptableObject
{
    [SerializeField] private CharacterSlot slot;
    [SerializeField] private DirectionalSprites walk;
    [SerializeField] private DirectionalSprites attack;

    public CharacterSlot Slot => slot;

    public Sprite[] Get(CharacterAnimation animation, FacingDirection facing) => animation switch
    {
        CharacterAnimation.Attack => attack.Get(facing),
        _ => walk.Get(facing)
    };
}
