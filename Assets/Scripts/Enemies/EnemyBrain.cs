using UnityEngine;

[RequireComponent(typeof(CharacterMotor))]
[RequireComponent(typeof(Health))]
public class EnemyBrain : MonoBehaviour
{
    [Header("Distance to player")]
    [SerializeField] private float detectRange = 7f;
    [SerializeField] private float keepMin = 0f;
    [SerializeField] private float keepMax = 0.8f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private float attackCooldown = 1f;

    private CharacterMotor motor;
    private Health health;
    private CharacterAttack attack;
    private Transform player;
    private Health playerHealth;
    private float nextAttackTime;

    private void Awake()
    {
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
            move = toPlayer;
        else if (distance < keepMin)
            move = -toPlayer;

        motor.SetMoveDirection(move.normalized);
        if (move == Vector2.zero)
            motor.Face(toPlayer);

        if (attack != null && distance <= attackRange && Time.time >= nextAttackTime)
        {
            attack.Attack(toPlayer);
            nextAttackTime = Time.time + attackCooldown;
        }
    }
}
