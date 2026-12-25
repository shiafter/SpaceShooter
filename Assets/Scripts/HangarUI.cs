using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Màn Hangar: hiển thị starship đang chọn, chỉ số và nâng cấp bằng coin.
/// Gắn vào HangarPanel (hoặc SelectShipPanel bên trong HangarPanel).
/// Speed cố định theo level tàu nên dòng Speed không có nút nâng cấp.
/// </summary>
public class HangarUI : MonoBehaviour
{
    [Header("Ship")]
    [SerializeField] private TMP_Text shipNameText;   // ShipNameTxt
    [SerializeField] private Image shipImage;         // ShipImage

    [Header("Stat rows")]
    [SerializeField] private StatRowUI hpRow;
    [SerializeField] private StatRowUI speedRow;
    [SerializeField] private StatRowUI damageRow;
    [SerializeField] private StatRowUI atkSpeedRow;

    [Header("Ship level upgrade")]
    [SerializeField] private Button shipUpgradeButton;  // UpgradeButton ("Upgrade To Lv2")
    [SerializeField] private TMP_Text shipUpgradeLabel; // Text (TMP) của UpgradeButton

    private void Awake()
    {
        Bind(hpRow, ShipData.StatType.Durability);
        Bind(damageRow, ShipData.StatType.Damage);
        Bind(atkSpeedRow, ShipData.StatType.AtkSpeed);

        if (shipUpgradeButton != null) shipUpgradeButton.onClick.AddListener(UpgradeShipLevel);
    }
    private void OnEnable()
    {
        if (PlayerDataManager.instance != null)
        {
            PlayerDataManager.instance.OnShipChanged += Refresh;
            PlayerDataManager.instance.OnProgressChanged += Refresh;
        }
        if (CoinManagement.instance != null) CoinManagement.instance.OnCoinChanged += Refresh;
        Refresh();
    }
    private void OnDisable()
    {
        if (PlayerDataManager.instance != null)
        {
            PlayerDataManager.instance.OnShipChanged -= Refresh;
            PlayerDataManager.instance.OnProgressChanged -= Refresh;
        }
        if (CoinManagement.instance != null) CoinManagement.instance.OnCoinChanged -= Refresh;
    }
    private void Bind(StatRowUI row, ShipData.StatType stat)
    {
        if (row == null || row.UpgradeButton == null) return;
        row.UpgradeButton.onClick.AddListener(() => UpgradeStat(stat));
    }
    //----Upgrade----
    private void UpgradeStat(ShipData.StatType stat)
    {
        PlayerDataManager pdm = PlayerDataManager.instance;
        if (pdm == null || CoinManagement.instance == null) return;

        ShipData ship = pdm.SelectedShip;
        if (ship == null) return;

        int count = pdm.GetUpgradeCount(stat);
        if (!ship.CanUpgrade(stat, pdm.Progress.shipLevel, count)) return;

        int cost = ship.GetUpgradeCost(stat, count);
        if (!CoinManagement.instance.SpendCoin(cost)) return;

        pdm.ApplyStatUpgrade(stat);
    }
    private void UpgradeShipLevel()
    {
        PlayerDataManager pdm = PlayerDataManager.instance;
        if (pdm == null || CoinManagement.instance == null) return;

        ShipData ship = pdm.SelectedShip;
        if (ship == null) return;

        int level = pdm.Progress.shipLevel;
        if (ship.IsMaxShipLevel(level)) return;

        int cost = ship.GetShipUpgradeCost(level);
        if (!CoinManagement.instance.SpendCoin(cost)) return;

        pdm.ApplyShipLevelUp();
    }
    //----Display----
    private void Refresh()
    {
        PlayerDataManager pdm = PlayerDataManager.instance;
        if (pdm == null) return;

        ShipData ship = pdm.SelectedShip;
        if (ship == null) return;

        ShipsaveData progress = pdm.Progress;
        int level = progress.shipLevel;
        int coins = CoinManagement.instance != null ? CoinManagement.instance.PlayerCoin : pdm.Coins;

        if (shipNameText != null) shipNameText.text = ship.planeName;
        if (shipImage != null) shipImage.sprite = ship.planeImage;

        RefreshStat(hpRow, ship, ShipData.StatType.Durability, progress.durabilityUpgrades, level, coins);
        RefreshStat(damageRow, ship, ShipData.StatType.Damage, progress.damageUpgrades, level, coins);
        RefreshStat(atkSpeedRow, ship, ShipData.StatType.AtkSpeed, progress.atkSpeedUpgrades, level, coins);

        // Speed: cố định theo level tàu, không nâng riêng
        if (speedRow != null)
        {
            float speed = ship.GetSpeed(level);
            speedRow.SetValue(speed, speed, ship.GetSpeed(ShipData.maxShipLevel));
            speedRow.SetUpgrade(false, false, false, 0);
        }

        // Nâng level tàu
        if (shipUpgradeButton != null)
        {
            bool maxLevel = ship.IsMaxShipLevel(level);
            int cost = maxLevel ? 0 : ship.GetShipUpgradeCost(level);

            shipUpgradeButton.interactable = !maxLevel && coins >= cost;
            if (shipUpgradeLabel != null)
            {
                shipUpgradeLabel.text = maxLevel ? "Max Level" : $"Upgrade To Lv{level + 1} ({cost})";
            }
        }
    }
    private void RefreshStat(StatRowUI row, ShipData ship, ShipData.StatType stat, int count, int level, int coins)
    {
        if (row == null) return;

        float value = ship.GetStatValue(stat, count);
        float capNow = ship.GetStatCap(stat, level);
        float capMax = ship.GetStatCap(stat, ShipData.maxShipLevel);
        row.SetValue(value, capNow, capMax);

        bool canUpgrade = ship.CanUpgrade(stat, level, count);
        int cost = ship.GetUpgradeCost(stat, count);
        row.SetUpgrade(true, canUpgrade && coins >= cost, !canUpgrade, cost);
    }
}