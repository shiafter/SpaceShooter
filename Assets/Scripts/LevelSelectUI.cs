using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Put this on the SelectLevelPanel so OnEnable runs every time the panel opens.
/// Button i in the grid = level i in LevelManager.levels (keep both in the same order).
/// Colors: selected > completed > default. Locked levels look default and ignore taps.
/// </summary>
public class LevelSelectUI : MonoBehaviour
{
    [SerializeField] private Transform grid; // parent of the level buttons only (not the Play button)

    [Header("Colors")]
    [SerializeField] private Color32 completedColor = new Color32(79, 179, 190, 255);
    [SerializeField] private Color32 defaultColor = new Color32(166, 167, 166, 255);
    [SerializeField] private Color32 selectedColor = new Color32(109, 111, 108, 255);

    private Button[] buttons;

    private void Awake()
    {
        // does not need the managers, so button setup never depends on script order
        buttons = grid.GetComponentsInChildren<Button>(true); // hierarchy order = level order

        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i; // copy for the closure
            buttons[i].transition = Selectable.Transition.None; // we colour the buttons ourselves
            buttons[i].onClick.RemoveAllListeners();             // drops listeners added in the Inspector
            buttons[i].onClick.AddListener(() => OnLevelClicked(index));
        }
    }
    private void OnEnable()
    {
        if (LevelManager.instance == null || PlayerDataManager.instance == null)
        {
            Debug.LogError("LevelSelectUI needs LevelManager and PlayerDataManager in the HomeScene", this);
            return;
        }

        int levelCount = LevelManager.instance.Levels.Count;
        if (buttons.Length != levelCount)
        {
            Debug.LogWarning($"Grid has {buttons.Length} buttons but LevelManager has {levelCount} levels", this);
        }

        // open on the upcoming level; the player can then tap any completed level instead
        LevelManager.instance.SelectHighestUnlocked();
        Refresh();
    }
    private void OnLevelClicked(int index)
    {
        if (LevelManager.instance == null || PlayerDataManager.instance == null) return;

        var levels = LevelManager.instance.Levels;
        if (index >= levels.Count || levels[index] == null) return;

        int number = levels[index].levelNumber;

        // SelectLevel returns false for locked levels, so nothing happens
        if (LevelManager.instance.SelectLevel(number))
        {
            Refresh();
        }
        else
        {
            Debug.Log($"Level {number} is locked (highest unlocked: {PlayerDataManager.instance.HighestUnlockedLevel})");
        }
    }

    private void Refresh()
    {
        var levels = LevelManager.instance.Levels;
        LevelData selected = LevelManager.instance.CurrentLevel;

        for (int i = 0; i < buttons.Length; i++)
        {
            if (i >= levels.Count || levels[i] == null) continue;

            Color32 color;
            if (levels[i] == selected)
            {
                color = selectedColor;
            }
            else if (PlayerDataManager.instance.IsLevelCompleted(levels[i].levelNumber))
            {
                color = completedColor;
            }
            else
            {
                color = defaultColor;
            }

            buttons[i].targetGraphic.color = color;
        }
    }
}