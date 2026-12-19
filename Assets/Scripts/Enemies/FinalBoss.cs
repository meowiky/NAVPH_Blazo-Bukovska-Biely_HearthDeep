using UnityEngine;

// Phase 1 (above 50 % HP): walks to the player, charges and summons enemies.
// Phase 2 (below 50 % HP): swaps visual, keeps distance, throws bombs and fires projectile rings.
[RequireComponent(typeof(CharacterMotor))]
[RequireComponent(typeof(Health))]
public class FinalBoss : MonoBehaviour
{
    private enum ChargeState
    {
        None,
        Windup,
        Dash
    }

    [Header("Visuals")]
    [SerializeField] private GameObject phase1Visual;
    [SerializeField] private GameObject phase2Visual;
    [SerializeField] private GameObject chargeWarning;

    [Header("Phase 1 - charge")]
    [SerializeField] private float chargeCooldown = 6f;
    [SerializeField] private float chargeWindup = 1f;
    [SerializeField] private float chargeDuration = 0.6f;
    [SerializeField] private float chargeSpeedMultiplier = 2f;
    [SerializeField] private float chargeHitRadius = 0.9f;
    [SerializeField] private int chargeDamage = 20;

    [Header("Phase 1 - summon")]
    [SerializeField] private GameObject[] summonPrefabs;
    [SerializeField] private float summonCooldown = 12f;
    [SerializeField] private int summonCount = 2;

    [Header("Phase change")]
    [SerializeField] private float transitionTime = 1.5f;

    [Header("Phase 2 - movement")]
    [SerializeField] private float phase2SpeedMultiplier = 1.3f;
    [SerializeField] private float keepMin = 4f;
    [SerializeField] private float keepMax = 6f;

    [Header("Phase 2 - bombs")]
    [SerializeField] private Bomb bombPrefab;
    [SerializeField] private float bombCooldown = 3f;
    [SerializeField] private int maxBombs = 3;
    [SerializeField] private float bombSpread = 1.5f;
    [SerializeField] private int bombDamage = 15;

    [Header("Phase 2 - projectile ring")]
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float pulseCooldown = 5f;
    [SerializeField] private int pulseCount = 8;
    [SerializeField] private int pulseDamage = 10;

    [Header("Sound")]
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip chargeSound;
    [SerializeField] private AudioClip summonSound;
    [SerializeField] private AudioClip pulseSound;

    private CharacterMotor motor;
    private Health health;
    private Transform player;
    private Health playerHealth;

    private bool phase2;
    private float transitionUntil;
    private ChargeState chargeState;
    private float chargeTimer;
    private Vector2 chargeDirection;
    private bool chargeHit;
    private float nextCharge;
    private float nextSummon;
    private float nextBomb;
    private float nextPulse;

    private void Awake()
    {
        motor = GetComponent<CharacterMotor>();
        health = GetComponent<Health>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform;
        playerHealth = playerObject.GetComponent<Health>();

        health.Changed += CheckPhase;
        health.Died += OnDied;
    }

    private void Start()
    {
        phase1Visual.SetActive(true);
        phase2Visual.SetActive(false);
        chargeWarning.SetActive(false);
        nextCharge = Time.time + chargeCooldown;
        nextSummon = Time.time + summonCooldown;
        MusicPlayer.Play(music);
    }

    private void Update()
    {
        if (health.IsDead || playerHealth.IsDead || Time.time < transitionUntil)
        {
            motor.SetMoveDirection(Vector2.zero);
            return;
        }

        Vector2 toPlayer = player.position - transform.position;
        if (phase2)
            UpdatePhase2(toPlayer);
        else
            UpdatePhase1(toPlayer);
    }

    private void UpdatePhase1(Vector2 toPlayer)
    {
        if (chargeState == ChargeState.Windup)
        {
            motor.SetMoveDirection(Vector2.zero);
            motor.Face(toPlayer);
            if (Time.time >= chargeTimer)
                StartDash(toPlayer);
            return;
        }

        if (chargeState == ChargeState.Dash)
        {
            motor.SetMoveDirection(chargeDirection);
            HitDuringDash(toPlayer);
            if (Time.time >= chargeTimer)
                StopCharge();
            return;
        }

        motor.SetMoveDirection(toPlayer.normalized);

        if (Time.time >= nextSummon)
            Summon();

        if (Time.time >= nextCharge)
        {
            // red circle under the boss warns the player before the dash
            chargeState = ChargeState.Windup;
            chargeTimer = Time.time + chargeWindup;
            chargeWarning.SetActive(true);
            SoundEffects.Play(chargeSound);
        }
    }

    private void StartDash(Vector2 toPlayer)
    {
        chargeState = ChargeState.Dash;
        chargeTimer = Time.time + chargeDuration;
        chargeDirection = toPlayer.normalized;
        chargeHit = false;
        motor.SpeedMultiplier = chargeSpeedMultiplier;
        chargeWarning.SetActive(false);
    }

    private void StopCharge()
    {
        chargeState = ChargeState.None;
        motor.SpeedMultiplier = phase2 ? phase2SpeedMultiplier : 1f;
        chargeWarning.SetActive(false);
        nextCharge = Time.time + chargeCooldown;
    }

    private void HitDuringDash(Vector2 toPlayer)
    {
        if (chargeHit || toPlayer.magnitude > chargeHitRadius)
            return;

        playerHealth.TakeDamage(Mathf.RoundToInt(chargeDamage * health.DamageMultiplier));
        chargeHit = true;
    }

    private void Summon()
    {
        nextSummon = Time.time + summonCooldown;
        SoundEffects.Play(summonSound);
        for (int i = 0; i < summonCount; i++)
        {
            GameObject prefab = summonPrefabs[Random.Range(0, summonPrefabs.Length)];
            Vector3 position = transform.position + (Vector3)(Random.insideUnitCircle * 1.5f);
            GameObject enemy = Instantiate(prefab, position, Quaternion.identity, transform.parent);
            DungeonManager.Instance.ScaleEnemy(enemy.GetComponent<Health>());
        }
    }

    private void CheckPhase()
    {
        if (phase2 || health.IsDead || health.Current > health.MaxHealth / 2)
            return;

        phase2 = true;
        StopCharge();
        health.SetInvulnerable(transitionTime);
        transitionUntil = Time.time + transitionTime;
        phase1Visual.SetActive(false);
        phase2Visual.SetActive(true);
        nextBomb = transitionUntil + 1f;
        nextPulse = transitionUntil + 2f;
    }

    private void UpdatePhase2(Vector2 toPlayer)
    {
        float distance = toPlayer.magnitude;
        Vector2 move = Vector2.zero;
        if (distance > keepMax)
            move = toPlayer;
        else if (distance < keepMin)
            move = -toPlayer;

        motor.SetMoveDirection(move.normalized);
        if (move == Vector2.zero)
            motor.Face(toPlayer);

        if (Time.time >= nextBomb)
            ThrowBombs();

        if (Time.time >= nextPulse)
            Pulse();
    }

    private void ThrowBombs()
    {
        nextBomb = Time.time + bombCooldown;
        int count = Random.Range(1, maxBombs + 1);
        for (int i = 0; i < count; i++)
        {
            // first bomb goes straight at the player, the rest land around them
            Vector2 target = (Vector2)player.position + (i == 0 ? Vector2.zero : Random.insideUnitCircle * bombSpread);
            Bomb bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity, transform.parent);
            bomb.Throw(target, Mathf.RoundToInt(bombDamage * health.DamageMultiplier), health.Team);
        }
    }

    private void Pulse()
    {
        nextPulse = Time.time + pulseCooldown;
        SoundEffects.Play(pulseSound);
        int damage = Mathf.RoundToInt(pulseDamage * health.DamageMultiplier);
        for (int i = 0; i < pulseCount; i++)
        {
            Vector2 direction = Quaternion.Euler(0f, 0f, i * 360f / pulseCount) * Vector2.right;
            Projectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.Launch(direction, damage, health.Team);
        }
    }

    private void OnDied()
    {
        MusicPlayer.Play(null);
        DungeonManager.Instance.WinRun();
    }
}
