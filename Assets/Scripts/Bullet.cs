using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;
    private BulletData bulletData;
    private int damage;

    private void Awake()
    {
        rb = GetComponentInChildren<Rigidbody2D>();
    }
    public void Initialized(BulletData data, int damage)
    {
        bulletData = data;
        this.damage = damage;

        rb.velocity = transform.up * bulletData.bulletSpeed;

        Destroy(gameObject, bulletData.lifeTime);
    }
    private void OnTriggerEnter2D(Collider2D col)
    {

        IDamageable target = col.GetComponent<IDamageable>();

        if(target != null && bulletData != null)
        {
            target.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
