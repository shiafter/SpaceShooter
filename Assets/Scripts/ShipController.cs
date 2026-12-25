using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShipController : MonoBehaviour
{
    public static ShipController instance;

    [Header("Data")]
    [SerializeField] private ShipData shipData;
    [SerializeField] private ShipsaveData progress = new ShipsaveData();
    private BulletData bulletData => shipData != null ? shipData.bulletData : null;
    public ShipData ShipData => shipData;
    public ShipsaveData Progress => progress;
    public void SetProgress(ShipsaveData data) { progress = data ?? new ShipsaveData(); }

    private Rigidbody2D rb;
    public Camera camera;
    [SerializeField] private GameObject trail;

    [Header("Movement")]
    public string dragTag;
    private bool dragging;
    private Vector2 dragOffset;

    [Header("Shooting")]
    [SerializeField] private List<GameObject> firePoint;
    private float nextFireTime;

    [Header("Boosting")]
    private bool boosting = false;
    private float boost = 1f;
    private float energy = 0f;
    private float boostTimer = 0f;

    public bool energyFull => energy >= 1f;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }

        rb = GetComponent<Rigidbody2D>();
        if(camera == null)
        {
            camera = Camera.main;
        }
    }
    private void Update()
    {
        HandleMobileInput();
        UpdateBoost();
        trail.SetActive(boosting);

        if (shipData == null || bulletData == null) return;

        if (bulletData.type == BulletData.BulletType.Projectile)
        {
            if (Time.time >= nextFireTime)
            {
                FireProjectile();
                float currentAttackSpeed = shipData.GetAttackSpeed(progress.atkSpeedUpgrades) * boost;

                float interval = 1f / currentAttackSpeed;

                nextFireTime = Time.time + interval;
            }
        }
    }
    private void HandleMobileInput()
    {
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                StartDrag(touch.position.ReadValue());
            }

            if (dragging && touch.press.isPressed)
            {
                DragObject(touch.position.ReadValue());
            }

            if (touch.press.wasReleasedThisFrame)
            {
                StopDrag();
            }
        }
        else if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                StartDrag(Mouse.current.position.ReadValue());
            }

            if (dragging && Mouse.current.leftButton.isPressed)
            {
                DragObject(Mouse.current.position.ReadValue());
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                StopDrag();
            }
        }
    }
    private void StartDrag(Vector2 screenPosition)
    {
        if (camera == null)
        {
            return;
        }

        Vector3 screenPoint = new Vector3(screenPosition.x, screenPosition.y, -camera.transform.position.z);
        Vector2 worldPosition = camera.ScreenToWorldPoint(screenPoint);

        Collider2D hit = Physics2D.OverlapPoint(worldPosition);

        if (hit == null || !hit.CompareTag(dragTag))
        {
            return;
        }
        Rigidbody2D hitRb = hit.attachedRigidbody;
        if (hitRb == null)
        {
            return;
        }

        rb = hitRb;
        dragging = true;

        dragOffset = rb.position - worldPosition;

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }
    private void DragObject(Vector2 screenPosition)
    {
        if (rb == null || camera == null) return;

        Vector3 screenPoint = new Vector3(screenPosition.x, screenPosition.y, -camera.transform.position.z);

        Vector2 worldPosition = camera.ScreenToWorldPoint(screenPoint);
        Vector2 targetPosition = worldPosition + dragOffset;

        float dragSpeed = shipData.GetSpeed(progress.shipLevel) * boost;

        Vector2 newPos = Vector2.MoveTowards(rb.position, targetPosition, dragSpeed * Time.deltaTime);

        rb.MovePosition(newPos);
    }
    private void StopDrag()
    {
        dragging = false;
    }
    public void ActiveBoost()
    {
        if(shipData == null) return;
        if (boosting) return;
        if (!energyFull) return;

        StartBoost();
    }
    private void UpdateBoost()
    {
        if (boosting)
        {
            boostTimer -= Time.deltaTime;
            energy = Mathf.Clamp01(boostTimer / shipData.boostTime);

            if(boostTimer <= 0f || energy <= 0f)
            {
                EndBoost();
            }
        }
        else
        {
            if(shipData.boostRechargeTime > 0f)
            {
                energy += Time.deltaTime / shipData.boostRechargeTime;
            }
            energy = Mathf.Clamp01(energy);
        }
        EnergyDisplay.instance.UpdateEnergyValue(energy);
    }
    private void FireProjectile()
    {
        if (firePoint == null || bulletData.bulletPrefab == null) return;
        int damage = shipData.GetDamage(progress.damageUpgrades);

        foreach(GameObject firePoint in firePoint)
        {
            GameObject bulletObject = Instantiate(bulletData.bulletPrefab, firePoint.transform.position, firePoint.transform.rotation);

            Bullet bullet = bulletObject.GetComponent<Bullet>();

            if (bullet != null)
            {
                bullet.Initialized(bulletData, damage);
            }
        }
    }
    private void StartBoost()
    {
        boosting = true;
        boost = shipData.boostMultiplier;
        boostTimer = shipData.boostTime;
        energy = 1f;
    }
    private void EndBoost()
    {
        boosting = false;
        boost = 1f;
        boostTimer = 0f;
    }
    public void Setup(ShipData data, ShipsaveData prog)
    {
        shipData = data;
        progress = prog ?? new ShipsaveData();
    }
}
