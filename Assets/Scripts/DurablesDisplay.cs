using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DurablesDisplay : MonoBehaviour
{
    public static DurablesDisplay Instance;

    [SerializeField] private Image gauge;
    [SerializeField] private TMP_Text duraText;
    [SerializeField] private Color goodDuraColor;
    [SerializeField] private Color badDuraColor;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    public void UpdateDurablesAndText(int currentDura, int maxDura)
    {
        if(maxDura <= 0)
        {
            gauge.fillAmount = 0;
            duraText.text = "0";
            return;
        }

        float fillAmount = Mathf.Clamp01((float)currentDura / maxDura);
        gauge.fillAmount = fillAmount;
        
        duraText.text = $"{Mathf.Max(currentDura, 0)}";

        if(fillAmount <= 0.3f)
        {
            gauge.color = badDuraColor;
        }
        else
        {
            gauge.color = goodDuraColor;
        }
    }
}
