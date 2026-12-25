using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Data.Common;

public class GameController : MonoBehaviour
{
    public static GameController instance;

    [SerializeField] private LevelData levelData;
    [SerializeField] private int targetObstacles;
    [SerializeField] private TMP_Text countingText;
    [SerializeField] private TMP_Text levelNumberText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Image progressBarFill;
    [SerializeField] private Vector2 bossSpawnPos = new Vector2(0f, 5f);

    public GameObject levelCompletePanel;
    [SerializeField] private GameObject nextLevelButton;
    private int currentObstacle;
    private bool levelCompleted;
    private bool bossPhase;
    private BossController boss;
    public bool CanSpawnObstacles => !bossPhase && !levelCompleted;
    public LevelData CurrentLevelData => levelData;

    public event Action OnObstacleDestroyed;
    public event Action OnBossPhaseStarted;
    public event Action OnLevelCompleted;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;

            if (LevelManager.instance != null && LevelManager.instance.CurrentLevel != null)
            {
                levelData = LevelManager.instance.CurrentLevel;
            }
        }
    }
    private void Start()
    {
        levelCompletePanel.SetActive(false);
        targetObstacles = levelData.targetObstacles;
        currentObstacle = 0;
        UpdateUI();
    }
    private void OnDestroy()
    {
        if (boss != null) boss.OnDefeated -= HandleBossDefeated;
    }
    public void AddObstacle()
    {
        if(!bossPhase && !levelCompleted)
        {
            currentObstacle++;
            UpdateUI();

            if (currentObstacle >= targetObstacles)
            {
                StartBossPhase();
            }
        }
        OnObstacleDestroyed?.Invoke();
    }
    public void UpdateUI()
    {
        countingText.text = $"{currentObstacle} / {targetObstacles}";
        progressText.text = $"Level {levelData.levelNumber}";

        float fillAmount = (float)currentObstacle / targetObstacles;
        progressBarFill.fillAmount = fillAmount;
    }
    public void BoostActivate()
    {
        if (levelCompleted || Time.timeScale == 0f) return;
        if (ShipController.instance == null) return;

        ShipController.instance.ActiveBoost();
    }
    private void StartBossPhase()
    {
        if(levelData.bossPrefab == null || levelData.bossData == null)
        {
            CompleteLevel();
            return;
        }
        GameObject bossObject = Instantiate(levelData.bossPrefab, bossSpawnPos, Quaternion.identity);
        boss = bossObject.GetComponent<BossController>();

        if (boss == null)
        {
            Debug.Log("Cannot find BossController", bossObject);
            Destroy(bossObject);
            CompleteLevel();
            return;
        }

        bossPhase = true;
        boss.OnDefeated += HandleBossDefeated;
        boss.Init(levelData.bossData);

        OnBossPhaseStarted?.Invoke();
    }
    private void HandleBossDefeated(BossData data)
    {
        boss.OnDefeated -= HandleBossDefeated;
        boss = null;

        CoinManagement.instance.AddCoin(data.coinReward);
        CompleteLevel();
    }
    private void CompleteLevel()
    {
        if (PlayerDataManager.instance != null)
        {
            PlayerDataManager.instance.CompleteLevel(levelData.levelNumber); // unlocks the next level
        }
        Time.timeScale = 0f;
        levelCompleted = true;
        levelCompletePanel.SetActive(levelCompleted);

        if (nextLevelButton != null)
        {
            nextLevelButton.SetActive(LevelManager.instance != null && LevelManager.instance.HasNextLevel);
        }

        levelNumberText.text = $"Level {levelData.levelNumber}";
        OnLevelCompleted?.Invoke();
    }
}
