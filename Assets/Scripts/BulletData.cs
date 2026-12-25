using UnityEngine;

[CreateAssetMenu(fileName = "NewBulletData", menuName = "ScriptableObject/Bullet Data")]
public class BulletData : ScriptableObject
{
    public enum BulletType
    {
        Projectile,
        Lazer,
    }

    [Header("General")]
    public BulletType type;
    public GameObject bulletPrefab;

    [Header("Damage")]
    public int baseDamage;
    public int damagePerUpgrade = 1;
    public int maxDamage;

    [Header("Projectile")]
    public float bulletSpeed;
    public float lifeTime;
    public int pierceCount;

    [Header("Lazer")]
    public float lazerRange;

    public int GetDamage(int upgradeCount) => Mathf.Min(baseDamage + damagePerUpgrade *  upgradeCount, maxDamage);
}
