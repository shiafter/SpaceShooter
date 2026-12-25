using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [SerializeField] private List<LevelData> levels = new List<LevelData>();
    [SerializeField] private string gameSceneName = "GameScene";

    private int currentIndex;

    public IReadOnlyList<LevelData> Levels => levels;
    public LevelData CurrentLevel => IsValidIndex(currentIndex) ? levels[currentIndex] : null;
    public bool HasNextLevel => IsValidIndex(currentIndex + 1);
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // must be a root object in the scene

        for (int i = 0; i < levels.Count; i++)
        {
            if (levels[i] == null || levels[i].levelNumber != i + 1)
            {
                Debug.LogWarning($"LevelManager.levels[{i}] should be the LevelData with levelNumber {i + 1}", this);
            }
        }
    }
    public bool SelectLevel(int levelNumber)
    {
        int index = levels.FindIndex(l => l != null && l.levelNumber == levelNumber);
        if (index < 0)
        {
            Debug.LogError($"No LevelData with levelNumber {levelNumber} in LevelManager.levels", this);
            return false;
        }

        if (!IsUnlocked(levelNumber)) return false;

        currentIndex = index;
        return true;
    }

    public void StartSelectedLevel()
    {
        if (CurrentLevel == null)
        {
            Debug.LogError("LevelManager.levels is empty or has an empty slot", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void GoToNextLevel()
    {
        if (!HasNextLevel) return;

        currentIndex++;
        StartSelectedLevel();
    }
    public bool IsUnlocked(int levelNumber)
    {
        if (PlayerDataManager.instance == null)
        {
            Debug.LogWarning("PlayerDataManager not found: only level 1 counts as unlocked", this);
            return levelNumber <= 1;
        }
        return PlayerDataManager.instance.IsLevelUnlocked(levelNumber);
    }

    /// <summary>Selects the furthest unlocked level (the upcoming one). Levels must be listed in order.</summary>
    public void SelectHighestUnlocked()
    {
        int best = 0;
        for (int i = 0; i < levels.Count; i++)
        {
            if (levels[i] != null && IsUnlocked(levels[i].levelNumber)) best = i;
        }
        currentIndex = best;
    }
    private bool IsValidIndex(int index)
    {
        return index >= 0 && index < levels.Count && levels[index] != null;
    }
}
