using System;
using UnityEngine;
public enum BossAttackPattern
{
    Straight,
    Fan,
    Ring,
    Aimed,
    Laser
}
public enum BossMoveStyle
{
    Static,
    Sway
}
[Serializable]
public class BossAttack
{
    public string label;
    public BossAttackPattern pattern = BossAttackPattern.Straight;

    [Header("Bullet")]
    public BulletData bullet;
    public GameObject bulletPrefab;

    [Header("Pattern")]
    [Min(1)] public int count = 3;
    public float spreadAngle = 40f;
    public float shotDelay = 1.15f;

    [Header("Laser")]
    public GameObject telegraphPrefab;
    public float telegraphTime = 1f;
    public float laserDuration = 1.5f;

    [Header("Timing")]
    public float cooldown = 1.2f;
}
[CreateAssetMenu(fileName = "Boss Data", menuName = "ScriptableObject/BossData")]
public class BossData : ScriptableObject
{
    [Header("General")]
    public string bossName;
    public float maxHealth = 100;
    public int coinReward = 500;

    [Header("Visual")]
    public Sprite phase1;
    public Sprite phase1Hit;
    public Sprite phase2;
    public Sprite phase2Hit;
    public GameObject deathEffect;
    public float deathDuration = 2f;

    [Header("Movement")]
    public float enterSpeed = 2f;
    public BossMoveStyle moveStyle = BossMoveStyle.Sway;
    public float moveSpeed = 1f;
    public float moveRange = 1f;

    [Header("Phases")]
    [Tooltip("Big boss: true. Transition + sprite swap at phase2Threshold. \nSmall boss: false. Only enrages at enrages at enrageThreshold (faster, no sprite change).")]
    public bool hasPhase2;
    [Range(0.1f, 0.9f)] public float phase2Threshold = 0.5f;
    [Range(0.1f, 0.9f)] public float enrageThreshold = 0.4f;

    [Tooltip("Multiplies movement speed and attack rate after Phase 2 / enrage.")]
    public float escalationMultiplier = 1.3f;
    public float transitionDuration = 1f;

    [Header("Attacks")]
    public BossAttack[] phase1Attacks;
    public BossAttack[] phase2Attacks;
}


