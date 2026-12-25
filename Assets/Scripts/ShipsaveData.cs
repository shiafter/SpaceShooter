using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShipsaveData 
{
    public int shipLevel = 1;

    public int durabilityUpgrades;
    public int atkSpeedUpgrades;
    public int damageUpgrades;
}

[Serializable]
public class PlayerSaveData
{
    public int coins;
    public string selectedShip;
    public ShipsaveData  progress = new ShipsaveData();
    public int highestUnlockedLevel = 1;
}
