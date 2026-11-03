using UnityEngine;

[CreateAssetMenu(menuName = "Hearthdeep/Character Part")]
public class CharacterPart : ScriptableObject
{
    [SerializeField] private CharacterSlot slot;
    [SerializeField] private DirectionalSprites walk;

    public CharacterSlot Slot => slot;

    public Sprite[] GetWalk(FacingDirection facing) => walk.Get(facing);
}
