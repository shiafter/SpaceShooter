using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class ObstacleSpawn : MonoBehaviour
{
    [SerializeField] private List<GameObject> obstaclesPrefab;

    [SerializeField] private LevelData levelData;

    [SerializeField] private float spawnInterval;
    private float spawnTimer;

    private void Start()
    {
        spawnInterval = levelData.spawnInterval;
    }
    private void Update()
    {
        if (GameController.instance != null && !GameController.instance.CanSpawnObstacles) return;

        spawnTimer += Time.deltaTime;

        if(spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnObstacle();
        }
    }
    
    private void SpawnObstacle()
    {
        GameObject obstacle = GetRandomPrefab();

        Instantiate(obstacle, RandomSpawnPos(), transform.rotation);
        
    }
    private GameObject GetRandomPrefab()
    {
        List<ObstacleSizeGroup> obstacleSizeGroup = levelData.obstacleSizeList;

        if(obstacleSizeGroup == null || obstacleSizeGroup.Count == 0)
        {
            return null;
        }

        float totalWeight = 0f;
        foreach (ObstacleSizeGroup obstacleGroup in obstacleSizeGroup)
        {
            if(!IsValidGroup(obstacleGroup)) continue;

            totalWeight += obstacleGroup.spawnWeight;
        }

        if (totalWeight <= 0f) return null;

        float randomValue = Random.value * totalWeight;
        ObstacleSizeGroup selectedGroup = null;

        foreach(ObstacleSizeGroup group in obstacleSizeGroup)
        {
            if (!IsValidGroup(group)) continue;

            randomValue -= group.spawnWeight;

            if(randomValue < 0f)
            {
                selectedGroup = group;
                break;
            }
        }

        if (selectedGroup == null) return null;

        List<GameObject> validVariants = new List<GameObject>();

        foreach(GameObject prefab in selectedGroup.obstaclePrefabs)
        {
            if(prefab != null)
            {
                validVariants.Add(prefab);
            }
        }

        if (validVariants.Count <= 0) return null;
        
        return validVariants[Random.Range(0, validVariants.Count)];

    }
    private bool IsValidGroup(ObstacleSizeGroup group)
    {
        if (group == null || group.spawnWeight <= 0f || group.obstaclePrefabs == null)
        {
            return false;
        }

        foreach (GameObject prefab in group.obstaclePrefabs)
        {
            if (prefab != null) return true;
        }
        return false;
    }
    private Vector2 RandomSpawnPos()
    {
        Vector2 spawnPos;

        spawnPos.x = Random.Range(-2f, 2f);
        spawnPos.y = 5f;

        return spawnPos;
    }
}
