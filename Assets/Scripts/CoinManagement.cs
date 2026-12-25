using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoinManagement : MonoBehaviour
{
    public static CoinManagement instance;

    private int fallbackCoin = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text coinText;

    public event Action OnCoinChanged;
    public int PlayerCoin
    {
        get => PlayerDataManager.instance != null ? PlayerDataManager.instance.Coins : fallbackCoin;
        private set
        {
            if(PlayerDataManager.instance != null) PlayerDataManager.instance.Coins = value;
            else fallbackCoin = value;
        }
    }
    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
    private void Start()
    {
        UpdateUI();
    }
    public void AddCoin(int amount)
    {
        if (amount <= 0) return;
        PlayerCoin += amount;

        UpdateUI();
        OnCoinChanged?.Invoke();
    }
    public bool CanAfford(int amount) => PlayerCoin >= amount;
    public bool SpendCoin(int amount)
    {
        if(PlayerCoin < amount) return false;

        PlayerCoin -= amount;
        UpdateUI();
        OnCoinChanged.Invoke();
        return true;
    }
    public void UpdateUI()
    {
        coinText.text = PlayerCoin.ToString();
    }
}
