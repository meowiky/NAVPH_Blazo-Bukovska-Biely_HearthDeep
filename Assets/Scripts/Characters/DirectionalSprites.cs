using System;
using UnityEngine;

[Serializable]
public class DirectionalSprites
{
    [SerializeField] private Sprite[] down;
    [SerializeField] private Sprite[] up;
    [SerializeField] private Sprite[] right;
    [SerializeField] private Sprite[] left;

    public Sprite[] Get(FacingDirection facing) => facing switch
    {
        FacingDirection.Up => up,
        FacingDirection.Right => right,
        FacingDirection.Left => left,
        _ => down
    };
}
