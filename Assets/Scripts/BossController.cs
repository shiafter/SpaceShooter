using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BossState { Enter, Phase1, Transition, Phase2, Dying}
/// <summary>
/// Big boss  (hasPhase2 = true):  Enter -> Phase1 -> Transition -> Phase2 -> Dying
/// Small boss (hasPhase2 = false): Enter -> Phase1 (enrages at enrageThreshold) -> Dying
/// </summary>
public class BossController : MonoBehaviour, IDamageable
{
    [SerializeField] BossData data;
    [SerializeField] Vector2 enterTarget = new Vector2(0f, 3f);
    [SerializeField] Transform[] firePoints;

    public BossState State { get; private set; }
    public BossData Data => data;
    public float HealthNormalized => data ? Mathf.Clamp01(health / data.maxHealth) : 0f;

    public event Action<float> OnHealthChanged;
    public event Action<BossState> OnStateChanged;
    public event Action OnPhaseTransition;
    public event Action<BossData> OnDefeated;
    public event Action OnEscalated;
    public static event Action<BossController> OnBossSpawn;

    private SpriteRenderer sprite;
    private Transform[] firePointList;
    private Transform player;
    private Coroutine attackRoutine;
    readonly List<GameObject> tempObjects = new List<GameObject>();

    float health;
    float speedMultiplier = 1f;
    float swayTime;
    bool invulnerable;
    bool escalated;
    bool started;

    private void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        firePointList = (firePoints != null && firePoints.Length > 0) ? firePoints : new[] { transform };
    }
    private void Start()
    {
        if (data != null && !started) Init(data);
    }
    public void Init(BossData bossData)
    {
        data = bossData;
        started = true;
        health = data.maxHealth;
        speedMultiplier = 1f;
        escalated = false;
        if(sprite != null && data.phase1 != null) sprite.sprite = data.phase1;
        OnBossSpawn?.Invoke(this);
        StartCoroutine(EnterRoutine());
    }
    private void Update()
    {
        if (data == null) return;
        if (State != BossState.Phase1 && State != BossState.Phase2) return;
        if(data.moveStyle != BossMoveStyle.Sway) return;

        swayTime += Time.deltaTime * data.moveSpeed * speedMultiplier;

        Vector3 pos = transform.position;
        pos.x = enterTarget.x + Mathf.Sin(swayTime) * data.moveRange;
        pos.y = enterTarget.y;
        transform.position = pos;
    }
    //----DAMAGE----
    public void TakeDamage(int amount)
    {
        if(invulnerable || State == BossState.Dying) return;

        health -= amount;
        StartCoroutine(Flash());
        OnHealthChanged?.Invoke(HealthNormalized);

        if(health <= 0f)
        {
            Die();
            return;
        }
        CheckEscalation();
    }
    private void CheckEscalation()
    {
        if (escalated) return;

        if (data.hasPhase2)
        {
            if(State == BossState.Phase1 && HealthNormalized <= data.phase2Threshold)
            {
                StartCoroutine(TransitionRoutine());
            }
        }else if( HealthNormalized <= data.enrageThreshold)
        {
            escalated = true;
            speedMultiplier = data.escalationMultiplier;
            OnEscalated?.Invoke();
        }
    }
    //----STATE----
    private void SetState(BossState state)
    {
        State = state;
        OnStateChanged?.Invoke(State);
    }
    private IEnumerator Flash()
    {
        Sprite normal = null, hit = null;
        switch (State)
        {
            case BossState.Phase1:
                normal = data.phase1;
                hit = data.phase1Hit;
                break;
            case BossState.Phase2:
                normal = data.phase2;
                hit = data.phase2Hit;
                break;
        }
        if (sprite == null || hit == null) yield break;

        sprite.sprite = hit;
        yield return new WaitForSeconds(0.1f);
        sprite.sprite = normal;
    }
    private IEnumerator EnterRoutine()
    {
        SetState(BossState.Enter);
        invulnerable = true;

        while (Vector2.Distance(transform.position, enterTarget) > 0.02f)
        {
            Vector3 nextPos = Vector2.MoveTowards(transform.position, enterTarget, data.enterSpeed * Time.deltaTime);
            nextPos.z = transform.position.z;
            transform.position = nextPos;
            yield return null;
        }

        invulnerable = false;
        swayTime = 0;
        SetState(BossState.Phase1);
        StartAttack(data.phase1Attacks);
    }
    private IEnumerator TransitionRoutine()
    {
        escalated = true;
        SetState(BossState.Transition);
        invulnerable = true;
        StopAttack();
        OnPhaseTransition?.Invoke();

        yield return new WaitForSeconds(data.transitionDuration);

        if(sprite != null && data.phase2 != null)
        {
            sprite.sprite = data.phase2;
        }

        speedMultiplier = data.escalationMultiplier;
        invulnerable = false;
        SetState(BossState.Phase2);
        OnEscalated?.Invoke();

        bool hasPhase2Attacks = data.phase2Attacks != null && data.phase2Attacks.Length > 0;
        StartAttack(hasPhase2Attacks ? data.phase2Attacks : data.phase1Attacks);
    }
    private void Die()
    {
        StopAllCoroutines();
        StopAttack();
        invulnerable = true;
        SetState(BossState.Dying);
        StartCoroutine(DeathRoutine());
    }
    private IEnumerator DeathRoutine()
    {
        const float step = 0.2f;
        float timer = 0f;
        while(timer < data.deathDuration)
        {
            if(data.deathEffect != null)
            {
                Vector3 offset = UnityEngine.Random.insideUnitCircle * 1f;
                Instantiate(data.deathEffect, transform.position + offset, Quaternion.identity);
            }
            timer += step;
            yield return new WaitForSeconds(step);
        }
        OnDefeated?.Invoke(data);
        Destroy(gameObject);
    }
    //----ATTACKS----
    private void StartAttack(BossAttack[] attacks)
    {
        StopAttack();
        attackRoutine = StartCoroutine(AttackLoop(attacks));
    }
    private void StopAttack()
    {
        if(attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }
        for(int i = 0; i < tempObjects.Count; i++)
        {
            if(tempObjects[i] != null) Destroy(tempObjects[i]);
        }
        tempObjects.Clear();
    }
    private IEnumerator AttackLoop(BossAttack[] attacks)
    {
        if(attacks == null || attacks.Length == 0) yield break;

        int i = 0;
        while (true)
        {
            BossAttack atk = attacks[i];
            i = (i + 1) % attacks.Length;

            IEnumerator run = Execute(atk);
            while(run.MoveNext()) yield return run.Current;

            yield return new WaitForSeconds(atk.cooldown / speedMultiplier);
        }
    }
    private IEnumerator Execute(BossAttack atk)
    {
        switch (atk.pattern)
        {
            case BossAttackPattern.Straight:
                for(int n = 0; n < atk.count; n++)
                {
                    foreach (Transform f in firePointList) FireBullet(atk, f, 0f);
                    if (n < atk.count - 1) yield return new WaitForSeconds(atk.shotDelay / speedMultiplier);
                }
                break;
            case BossAttackPattern.Aimed:
                for(int n = 0; n < atk.count; n++)
                {
                    foreach (Transform f in firePointList) FireBullet(atk, f, AngleToPlayer(f));
                    if (n < atk.count - 1) yield return new WaitForSeconds((atk.shotDelay / speedMultiplier));
                }
                break;
            case BossAttackPattern.Fan:
                foreach(Transform f in firePointList)
                {
                    for(int k = 0; k < atk.count; k++)
                    {
                        float angle = atk.count == 1 ? 0f : Mathf.Lerp(-atk.spreadAngle * 0.5f, atk.spreadAngle * 0.5f, k / (atk.count - 1f));
                        FireBullet(atk, f, angle);
                    }
                }
                break;
            case BossAttackPattern.Ring:
                float offset = UnityEngine.Random.Range(0f, 360f / atk.count);
                for(int k = 0; k < atk.count; k++)
                {
                    FireBullet(atk, transform, offset + k * 360f / atk.count);
                }
                break;
            case BossAttackPattern.Laser:
                IEnumerator laser = LaserRoutine(atk);
                while(laser.MoveNext()) yield return laser.Current;
                break;
        }
    }
    private IEnumerator LaserRoutine(BossAttack atk)
    {
        var warnings = new List<GameObject>();
        if(atk.telegraphPrefab != null)
        {
            foreach(Transform f in firePointList)
            {
                GameObject warning = Instantiate(atk.telegraphPrefab, f.position, Quaternion.identity, f);
                warnings.Add(warning);
                tempObjects.Add(warning);
            }
        }
        yield return new WaitForSeconds(atk.telegraphTime);

        foreach (GameObject warning in warnings)
        {
            if(warning != null) Destroy(warning);
        }
        var beams = new List<GameObject>();
        if (atk.bulletPrefab != null)
        {
            foreach (Transform f in firePointList)
            {
                GameObject beam = SpawnLaser(atk, f, 0f);
                beams.Add(beam);
                tempObjects.Add(beam);
            }
        }
        yield return new WaitForSeconds(atk.laserDuration);
        foreach (GameObject b in beams)
        {
            if (b != null) Destroy(b);
        }
    }
    private void FireBullet(BossAttack atk, Transform from, float angle)
    {
        if (atk.bulletPrefab == null || atk.bullet == null) return;

        if (atk.bullet.type == BulletData.BulletType.Lazer)
        {
            SpawnLaser(atk, from, angle);
            return;
        }
        Vector2 dir = Quaternion.Euler(0f, 0f, angle) * Vector2.down;
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, dir);
        GameObject go = Instantiate(atk.bulletPrefab, from.position, rotation);

        Bullet bullet = go.GetComponent<Bullet>();
        if(bullet != null)
        {
            bullet.Initialized(atk.bullet, (int)atk.bullet.baseDamage);
        }
    }
    private GameObject SpawnLaser(BossAttack atk, Transform from, float angle)
    {
        if (atk.bulletPrefab == null) return null;

        // Laser kéo dài theo transform.up, nên xoay prefab để trục up trùng hướng bắn
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle + 180f);
        GameObject beam = Instantiate(atk.bulletPrefab, from.position, rotation, from);

        Laser laser = beam.GetComponent<Laser>();
        if (laser != null)
        {
            int damage = atk.bullet != null ? atk.bullet.baseDamage : 0;
            float duration = atk.laserDuration > 0f ? atk.laserDuration : (atk.bullet != null && atk.bullet.lifeTime > 0f ? atk.bullet.lifeTime : 1f);
            laser.Initialize(atk.bullet, damage, duration);
        }

        tempObjects.RemoveAll(o => o == null);
        tempObjects.Add(beam);
        return beam;
    }
    float AngleToPlayer(Transform from)
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if(p != null)
            {
                player = p.transform;
            }
        }
        if (player == null) return 0f;

        Vector2 delta = player.position - from.position;
        return Vector2.SignedAngle(Vector2.down, delta);
    }
}
