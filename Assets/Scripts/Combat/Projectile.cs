using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifetime = 3f;

    private Rigidbody2D rb;
    private CircleCollider2D circle;
    private int damage;
    private Team team;
    private readonly List<Collider2D> startWalls = new();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        circle = GetComponent<CircleCollider2D>();
        circle.isTrigger = true;
    }

    public void Launch(Vector2 direction, int damage, Team team)
    {
        this.damage = damage;
        this.team = team;
        rb.linearVelocity = direction.normalized * speed;
        startWalls.AddRange(Physics2D.OverlapCircleAll(transform.position, circle.radius * transform.lossyScale.x));
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Health target = other.GetComponentInParent<Health>();
        if (target != null)
        {
            if (target.Team == team)
                return;

            target.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger && !startWalls.Contains(other))
            Destroy(gameObject);
    }
}
