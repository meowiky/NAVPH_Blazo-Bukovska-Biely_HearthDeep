using System;
using UnityEngine;

[Serializable]
public class SwordTier
{
    [SerializeField] private string name;
    [SerializeField] private CharacterPart look;
    [SerializeField] private int damage = 10;
    [SerializeField] private float reach = 1.5f;

    public string Name => name;
    public CharacterPart Look => look;
    public int Damage => damage;
    public float Reach => reach;
}
