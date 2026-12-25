using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ObstacleSizeGroup
{
    public ObstacleType type;
    public ObstacleSize size;

    public float spawnWeight;

    public List<GameObject> obstaclePrefabs = new List<GameObject>();
}

[CreateAssetMenu(fileName = "LevelData", menuName = "ScriptableObject/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Info")]
    public int levelNumber;

    [Header("Progress")]
    public int targetObstacles;
    public float spawnInterval;
    public float obstacleSpeedMultiplier = 1f;

    [Header("Spawn")]
    public List<ObstacleSizeGroup> obstacleSizeList = new List<ObstacleSizeGroup>();

    [Header("Boss")]
    public GameObject bossPrefab;
    public BossData bossData;

}
