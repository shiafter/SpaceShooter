using System;
using System.IO;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager instance;

    [Header("3 starship (chỉ khác ngoại hình, chỉ số giống nhau)")]
    [SerializeField] private ShipData[] ships;

    private const string SaveFileName = "savedata.json";

    public PlayerSaveData Data { get; private set; }
    public ShipsaveData Progress => Data.progress;
    public ShipData[] Ships => ships;

    public event Action OnShipChanged;      
    public event Action OnProgressChanged;  

    private string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        Load();
    }
    private void OnApplicationPause(bool pause)
    {
        if (pause && Data != null) Save();
    }
    private void OnApplicationQuit()
    {
        if (Data != null) Save();
    }
    //----Coins 
    public int Coins
    {
        get => Data.coins;
        set
        {
            Data.coins = Mathf.Max(0, value);
            Save();
        }
    }
    //----Ship selection----
    public int SelectedIndex
    {
        get
        {
            if (ships == null) return 0;
            for (int i = 0; i < ships.Length; i++)
            {
                if (ships[i] != null && Key(ships[i]) == Data.selectedShip) return i;
            }
            return 0;
        }
    }
    public ShipData SelectedShip => (ships != null && ships.Length > 0) ? ships[SelectedIndex] : null;

    public void SelectShip(ShipData ship)
    {
        if (ship == null) return;
        Data.selectedShip = Key(ship);
        Save();
        OnShipChanged?.Invoke();
    }
    //----Upgrades 
    public int GetUpgradeCount(ShipData.StatType stat)
    {
        switch (stat)
        {
            case ShipData.StatType.Durability: return Progress.durabilityUpgrades;
            case ShipData.StatType.AtkSpeed: return Progress.atkSpeedUpgrades;
            case ShipData.StatType.Damage: return Progress.damageUpgrades;
        }
        return 0;
    }
    public void ApplyStatUpgrade(ShipData.StatType stat)
    {
        switch (stat)
        {
            case ShipData.StatType.Durability: Progress.durabilityUpgrades++; break;
            case ShipData.StatType.AtkSpeed: Progress.atkSpeedUpgrades++; break;
            case ShipData.StatType.Damage: Progress.damageUpgrades++; break;
        }
        Save();
        OnProgressChanged?.Invoke();
    }
    public void ApplyShipLevelUp()
    {
        if (Progress.shipLevel >= ShipData.maxShipLevel) return;

        Progress.shipLevel++;
        Save();
        OnProgressChanged?.Invoke();
    }
    //----Level progress----
    // highestUnlockedLevel = N means levels 1..N-1 are completed and level N is the next one to play
    public int HighestUnlockedLevel => Mathf.Max(1, Data.highestUnlockedLevel);
    public bool IsLevelUnlocked(int levelNumber) => levelNumber <= HighestUnlockedLevel;
    public bool IsLevelCompleted(int levelNumber) => levelNumber < HighestUnlockedLevel;

    /// <summary>Call when the boss of a level is defeated.</summary>
    public void CompleteLevel(int levelNumber)
    {
        int next = levelNumber + 1;
        if (next <= HighestUnlockedLevel) return; // replaying an older level

        Data.highestUnlockedLevel = next;
        Save();
    }
    //----Save / Load----
    public void Save()
    {
        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(Data));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Cannot save data: " + e.Message);
        }
    }
    private void Load()
    {
        Data = null;
        try
        {
            if (File.Exists(SavePath))
            {
                Data = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(SavePath));
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Cannot load data: " + e.Message);
        }

        if (Data == null) Data = new PlayerSaveData();
        if (Data.progress == null) Data.progress = new ShipsaveData();
    }
    [ContextMenu("Delete Save")]
    private void DeleteSave()
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
        Data = new PlayerSaveData();
        Debug.Log("Save deleted");
    }
    private static string Key(ShipData ship) => string.IsNullOrEmpty(ship.planeID) ? ship.name : ship.planeID;
}