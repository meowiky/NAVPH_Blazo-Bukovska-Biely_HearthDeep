using UnityEngine;

public class ProjectileAttack : CharacterAttack
{
    [Header("Projectile")]
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private int damage = 8;
    [SerializeField] private Vector2 origin = new Vector2(0f, 0.4f);

    protected override void Perform(Vector2 direction)
    {
        Projectile projectile = Instantiate(projectilePrefab, (Vector2)transform.position + origin, Quaternion.identity);
        projectile.Launch(direction, Mathf.RoundToInt(damage * OwnHealth.DamageMultiplier), OwnHealth.Team);
    }
}
