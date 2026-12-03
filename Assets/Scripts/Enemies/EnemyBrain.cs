using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterMotor))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBrain : MonoBehaviour
{
    private static readonly float[] SteerAngles = { 45f, 90f };

    [Header("Distance to player")]
    [SerializeField] private float detectRange = 7f;
    [SerializeField] private float keepMin = 0f;
    [SerializeField] private float keepMax = 0.8f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Walls")]
    [SerializeField] private float wallDistance = 0.6f;

    private CharacterMotor motor;
    private Health health;
    private CharacterAttack attack;
    private Rigidbody2D body;
    private Transform player;
    private Health playerHealth;
    private float nextAttackTime;
    private float steerSide = 1f;
    private readonly List<RaycastHit2D> hits = new();
    private ContactFilter2D wallFilter;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        wallFilter = new ContactFilter2D { useTriggers = false };
        motor = GetComponent<CharacterMotor>();
        health = GetComponent<Health>();
        attack = GetComponent<CharacterAttack>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<Health>();
        }
    }

    private void Update()
    {
        if (player == null || health.IsDead || (playerHealth != null && playerHealth.IsDead))
        {
            motor.SetMoveDirection(Vector2.zero);
            return;
        }

        Vector2 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;
        if (distance > detectRange)
        {
            motor.SetMoveDirection(Vector2.zero);
            return;
        }

        Vector2 move = Vector2.zero;
        if (distance > keepMax)
            move = toPlayer.normalized;
        else if (distance < keepMin)
            move = AvoidWalls(-toPlayer.normalized);

        motor.SetMoveDirection(move);
        if (move == Vector2.zero)
            motor.Face(toPlayer);

        if (attack != null && distance <= attackRange && Time.time >= nextAttackTime)
        {
            attack.Attack(toPlayer);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private Vector2 AvoidWalls(Vector2 direction)
    {
        if (IsFree(direction))
            return direction;

        foreach (float angle in SteerAngles)
        {
            for (int side = 0; side < 2; side++)
            {
                Vector2 turned = Quaternion.Euler(0f, 0f, angle * steerSide) * direction;
                if (IsFree(turned))
                    return turned;

                steerSide = -steerSide;
            }
        }

        return Vector2.zero;
    }

    private bool IsFree(Vector2 direction)
    {
        int count = body.Cast(direction, wallFilter, hits, wallDistance);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].collider.GetComponentInParent<Health>() == null && Vector2.Dot(hits[i].normal, direction) < -0.1f)
                return false;
        }

        return true;
    }
}
