using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ShipSelectionUI : MonoBehaviour
{
    [SerializeField] private TMP_Text shipNameText;   
    [SerializeField] private Image shipImage;         
    [SerializeField] private Button leftButton;       
    [SerializeField] private Button rightButton;      
    [SerializeField] private Image[] dots;            

    [Header("Dot colors")]
    [SerializeField] private Color activeDotColor = new Color(79, 179, 190);
    [SerializeField] private Color inactiveDotColor = Color.white;

    private int index;

    private void Awake()
    {
        if (leftButton != null) leftButton.onClick.AddListener(Previous);
        if (rightButton != null) rightButton.onClick.AddListener(Next);
    }
    private void OnEnable()
    {
        PlayerDataManager pdm = PlayerDataManager.instance;
        if (pdm == null)
        {
            Debug.LogWarning("PlayerDataManager not found. Start the game from HomeScene.");
            return;
        }
        index = pdm.SelectedIndex;
        Refresh();
    }
    public void Next() => Move(1);
    public void Previous() => Move(-1);

    private void Move(int step)
    {
        PlayerDataManager pdm = PlayerDataManager.instance;
        if (pdm == null || pdm.Ships == null || pdm.Ships.Length == 0) return;

        int count = pdm.Ships.Length;
        index = (index + step + count) % count;
        pdm.SelectShip(pdm.Ships[index]);
        Refresh();
    }
    private void Refresh()
    {
        PlayerDataManager pdm = PlayerDataManager.instance;
        if (pdm == null || pdm.Ships == null || pdm.Ships.Length == 0) return;

        ShipData ship = pdm.Ships[index];
        if (shipNameText != null) shipNameText.text = ship.planeName;
        if (shipImage != null) shipImage.sprite = ship.planeImage;

        int count = pdm.Ships.Length;
        if (leftButton != null) leftButton.gameObject.SetActive(count > 1);
        if (rightButton != null) rightButton.gameObject.SetActive(count > 1);

        for (int i = 0; i < dots.Length; i++)
        {
            if (dots[i] == null) continue;
            dots[i].gameObject.SetActive(i < count);
            dots[i].color = (i == index) ? activeDotColor : inactiveDotColor;
        }
    }
}