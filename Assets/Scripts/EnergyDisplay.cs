using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnergyDisplay : MonoBehaviour
{
    public static EnergyDisplay instance;

    [SerializeField] private Image gauge;
    [SerializeField] private Image boostGlow;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
    public void UpdateEnergyValue(float energy)
    {
        gauge.fillAmount = energy;
        boostGlow.enabled = ShipController.instance.energyFull;
    }
}
