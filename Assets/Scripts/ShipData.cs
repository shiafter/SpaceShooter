using System;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class UpgradeCostCurve
{
    public int baseCost = 100;
    public float multiplier = 1.5f;

    public int GetCost(int upgradeCount) => Mathf.RoundToInt(baseCost * Mathf.Pow(multiplier, upgradeCount));
}
[CreateAssetMenu(fileName = "NewPlaneData", menuName = "ScriptableObject/Plane Data")]
public class ShipData : ScriptableObject
{
    public enum StatType
    {
        Durability,
        AtkSpeed,
        Damage
    }
    public const int maxShipLevel = 3;

    [Header("Info")]
    public string planeID;
    public string planeName;
    public Sprite planeImage;

    [Header("Ship Level")]
    public int[] shipUpgradeCost = new int[2];
    public float[] speedPerLevel = new float[maxShipLevel];

    [Header("Durability")]
    public int baseDurability;
    public int durabilityPerUpgrade = 2;
    public int[] maxDurabilityPerLevel = new int[maxShipLevel];
    public UpgradeCostCurve durabilityUpgradeCost = new UpgradeCostCurve();

    [Header("Attack Speed")]
    public float baseAtkSpeed;
    public float atkSpeedPerUpgrade = 0.2f;
    public float[] maxAttackSpeedPerLevel = new float[maxShipLevel];
    public UpgradeCostCurve attackSpeedUpgradeCost = new UpgradeCostCurve();

    [Header("Bullet Damage")]
    public BulletData bulletData;
    public int[] maxDamagePerLevel = new int[maxShipLevel];
    public UpgradeCostCurve damageUpgradeCost = new UpgradeCostCurve();

    [Header("Boost")]
    public float boostTime = 5f;
    public float boostRechargeTime = 15f;
    public float boostMultiplier = 2f;

    [Header("Prefab")]
    public GameObject lv1PlanePrefab;
    public GameObject lv2PlanePrefab;
    public GameObject lv3PlanePrefab;

    public bool IsMaxShipLevel(int shipLevel) => shipLevel >= maxShipLevel;
    public GameObject GetPrefab(int shipLevel)
    {
        switch (Mathf.Clamp(shipLevel, 1, maxShipLevel))
        {
            case 2: return lv2PlanePrefab;
            case 3: return lv3PlanePrefab;
            default: return lv1PlanePrefab;
        }
    }
    public int GetShipUpgradeCost(int currentShipLevel)
    {
        int i = currentShipLevel - 1;
        return (i >= 0 && i < shipUpgradeCost.Length) ? shipUpgradeCost[i] : 0;
    }
    //----Get Stats To Update UI----
    public float GetSpeed(int shipLevel) => PickByLevel(speedPerLevel, shipLevel);
    public int GetDurability(int upgradeCount) => baseDurability + durabilityPerUpgrade * upgradeCount;
    public float GetAttackSpeed(int upgradeCount) => baseAtkSpeed + atkSpeedPerUpgrade * upgradeCount;
    public int GetDamage(int upgradeCount) => bulletData != null ? bulletData.GetDamage(upgradeCount) : 0;
    //----Upgrade----
    public int GetMaxUpgradeCount(StatType stat, int shipLevel)
    {
        switch (stat)
        {
            case StatType.Durability:
                return CountToCap(PickByLevel(maxDurabilityPerLevel, shipLevel) - baseDurability, durabilityPerUpgrade);
            case StatType.AtkSpeed:
                return CountToCap(PickByLevel(maxAttackSpeedPerLevel, shipLevel) - baseAtkSpeed, atkSpeedPerUpgrade);
            case StatType.Damage:
                if (bulletData == null) return 0;
                int cap = Mathf.Min(PickByLevel(maxDamagePerLevel, shipLevel), bulletData.maxDamage);
                return CountToCap(cap - bulletData.baseDamage, bulletData.damagePerUpgrade);
        }
        return 0;
    }
    public bool CanUpgrade(StatType stat, int shipLevel, int currentUpgradeCount) => currentUpgradeCount < GetMaxUpgradeCount(stat, shipLevel);
    public int GetUpgradeCost(StatType stat, int currentUpgradeCount)
    {
        switch (stat)
        {
            case StatType.Durability: return durabilityUpgradeCost.GetCost(currentUpgradeCount);
            case StatType.AtkSpeed: return attackSpeedUpgradeCost.GetCost(currentUpgradeCount);
            case StatType.Damage: return damageUpgradeCost.GetCost(currentUpgradeCount);
        }
        return 0;
    }
    //------Helpers----
    public float GetStatValue(StatType stat, int upgradeCount)
    {
        switch (stat)
        {
            case StatType.Durability: return GetDurability(upgradeCount);
            case StatType.AtkSpeed: return GetAttackSpeed(upgradeCount);
            case StatType.Damage: return GetDamage(upgradeCount);
        }
        return 0f;
    }
    // Giá trị tối đa của chỉ số ở level tàu đã cho (vẽ marker / thanh chỉ số)
    public float GetStatCap(StatType stat, int shipLevel)
    {
        switch (stat)
        {
            case StatType.Durability: return PickByLevel(maxDurabilityPerLevel, shipLevel);
            case StatType.AtkSpeed: return PickByLevel(maxAttackSpeedPerLevel, shipLevel);
            case StatType.Damage:
                if (bulletData == null) return 0f;
                return Mathf.Min(PickByLevel(maxDamagePerLevel, shipLevel), bulletData.maxDamage);
        }
        return 0f;
    }
    // Giữ đúng độ dài các mảng theo số level (asset cũ sẽ tự được sửa khi mở trong Inspector)
    private void OnValidate()
    {
        if (shipUpgradeCost == null || shipUpgradeCost.Length != maxShipLevel - 1) Array.Resize(ref shipUpgradeCost, maxShipLevel - 1);
        if (speedPerLevel == null || speedPerLevel.Length != maxShipLevel) Array.Resize(ref speedPerLevel, maxShipLevel);
        if (maxDurabilityPerLevel == null || maxDurabilityPerLevel.Length != maxShipLevel) Array.Resize(ref maxDurabilityPerLevel, maxShipLevel);
        if (maxAttackSpeedPerLevel == null || maxAttackSpeedPerLevel.Length != maxShipLevel) Array.Resize(ref maxAttackSpeedPerLevel, maxShipLevel);
        if (maxDamagePerLevel == null || maxDamagePerLevel.Length != maxShipLevel) Array.Resize(ref maxDamagePerLevel, maxShipLevel);
    }
    static T PickByLevel<T>(T[] arr, int shipLevel)
    {
        if (arr == null || arr.Length == 0) return default;
        return arr[Mathf.Clamp(shipLevel - 1, 0, arr.Length - 1)];
    }
    static int CountToCap(float range, float step) => step <= 0f ? 0 : Mathf.Max(0, Mathf.FloorToInt(range / step + 0.0001f));
}

