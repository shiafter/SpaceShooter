using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 1 dòng chỉ số trong Hangar (HP / Speed / DMG / ATK Speed). Gắn vào object HP, Speed, DMG, ATKSpeed.
/// - Fill: Image có Image Type = Filled (Horizontal) -> độ đầy = giá trị hiện tại / mốc tối đa ở lv3
/// - Marker: vạch đánh dấu mốc tối đa của level tàu hiện tại (con của StatBar)
/// </summary>
public class StatRowUI : MonoBehaviour
{
    [SerializeField] private Image fill;
    [SerializeField] private TMP_Text valueText;      // Text (TMP) trong Fill
    [SerializeField] private RectTransform marker;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text costText;       // tùy chọn: hiện giá nâng cấp / "MAX"
    [SerializeField] private string valueFormat = "0";

    public Button UpgradeButton => upgradeButton;

    public void SetValue(float value, float capNow, float capMax)
    {
        float max = Mathf.Max(capMax, 0.0001f);

        if (fill != null) fill.fillAmount = Mathf.Clamp01(value / max);
        if (valueText != null) valueText.text = value.ToString(valueFormat);

        RectTransform bar = marker != null ? marker.parent as RectTransform : null;
        if (bar != null)
        {
            float x = Mathf.Lerp(bar.rect.xMin, bar.rect.xMax, Mathf.Clamp01(capNow / max));
            Vector3 p = marker.localPosition;
            p.x = x;
            marker.localPosition = p;
        }
    }
    public void SetUpgrade(bool visible, bool interactable, bool maxed, int cost)
    {
        if (upgradeButton != null)
        {
            upgradeButton.gameObject.SetActive(visible);
            upgradeButton.interactable = interactable;
        }
        if (costText != null)
        {
            costText.text = !visible ? "" : (maxed ? "MAX" : cost.ToString());
        }
    }
}