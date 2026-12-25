using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;

    [Header("Hitbox")]
    [SerializeField] private float width = 0.6f;
    [SerializeField] private float defaultRange = 8f;
    [SerializeField] private float extendTime = 0.1f;
    [SerializeField] private float damageInterval = 1f;
    [SerializeField] private LayerMask targetLayers = ~0;

    private BulletData bulletData;
    private int damage;
    private float range;
    private float length;
    private float timer;
    private bool initialized;
    private IDamageable owner;
    private readonly HashSet<object> hitThisTick = new HashSet<object>();

    public void Initialize(BulletData data, int damage, float duration)
    {
        bulletData = data;
        this.damage = damage;

        range = (data != null && data.lazerRange > 0f) ? data.lazerRange : defaultRange;
        length = extendTime > 0f ? 0f : range;

        owner = transform.parent != null? transform.parent.GetComponentInParent<IDamageable>() : null;

        initialized = true;
        timer = 0f;
        ApplyVisual();

        if(duration > 0f)
        {
            Destroy(gameObject, duration);
        }
    }
    private void Update()
    {
        if (!initialized) return;

        if (length < range)
        {
            length = extendTime > 0f
                ? Mathf.MoveTowards(length, range, range / extendTime * Time.deltaTime)
                : range;
            ApplyVisual();
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = damageInterval;
            DealDamage();
        }
    }
    private void DealDamage()
    {
        if (length <= 0f) return;

        Vector2 center = (Vector2)transform.position + (Vector2)transform.up * (length * 0.5f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, new Vector2(width, length), transform.eulerAngles.z, targetLayers);

        hitThisTick.Clear();
        foreach (Collider2D col in hits)
        {
            IDamageable target = col.GetComponentInParent<IDamageable>();
            if (target != null)
            {
                if (target == owner || !hitThisTick.Add(target)) continue;
                target.TakeDamage(damage);
                continue;
            }

            ShipDurability ship = col.GetComponentInParent<ShipDurability>();
            if (ship != null && hitThisTick.Add(ship))
            {
                ship.TakeDamage(damage);
            }
        }
    }
    private void ApplyVisual()
    {
        if (sprite != null && sprite.sprite != null && sprite.drawMode == SpriteDrawMode.Simple)
        {
            Bounds b = sprite.sprite.bounds;
            if (b.size.y > 0f)
            {
                float scaleY = length / b.size.y;

                Transform t = sprite.transform;
                Vector3 s = t.localScale;
                s.y = scaleY;
                t.localScale = s;

                // Đưa đáy sprite về gốc tia (đúng với mọi pivot)
                Vector3 p = t.localPosition;
                p.y = -b.min.y * scaleY;
                t.localPosition = p;
            }
        }
    }
} 
