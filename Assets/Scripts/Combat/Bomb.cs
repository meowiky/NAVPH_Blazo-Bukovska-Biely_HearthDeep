using System.Collections.Generic;
using UnityEngine;

// Flies in an arc to a point, shows a warning circle, then explodes.
public class Bomb : MonoBehaviour
{
    [SerializeField] private float flightTime = 0.6f;
    [SerializeField] private float arcHeight = 1.5f;
    [SerializeField] private float fuseTime = 1f;
    [SerializeField] private float radius = 1.2f;
    [SerializeField] private GameObject warning;
    [SerializeField] private AudioClip explodeSound;

    private Vector3 start;
    private Vector3 target;
    private int damage;
    private Team team;
    private float age;

    public void Throw(Vector2 targetPosition, int damage, Team team)
    {
        start = transform.position;
        target = targetPosition;
        this.damage = damage;
        this.team = team;
        warning.SetActive(false);
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (age < flightTime)
        {
            float t = age / flightTime;
            transform.position = Vector3.Lerp(start, target, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * arcHeight);
            return;
        }

        transform.position = target;
        warning.SetActive(true);
        if (age >= flightTime + fuseTime)
            Explode();
    }

    private void Explode()
    {
        SoundEffects.Play(explodeSound);
        HashSet<Health> hitTargets = new();
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, radius))
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target != null && target.Team != team && hitTargets.Add(target))
                target.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
