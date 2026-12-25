using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeScreenController : MonoBehaviour
{
    public static HomeScreenController instance;

    [SerializeField] GameObject homePanel;
    [SerializeField] GameObject hangarPanel;
    [SerializeField] GameObject selectLevelPanel;
    [SerializeField] GameObject settingPanel;

    public static bool openSelectLevelOnStart;
    private void Awake()
    {
        if(instance != null)
        {
            Destroy(instance);
        }
        else
        {
            instance = this;
        }
    }
    private void Start()
    {
        homePanel.SetActive(true);
        hangarPanel.SetActive(false);
        selectLevelPanel.SetActive(false);
        settingPanel.SetActive(false);

        if (openSelectLevelOnStart)
        {
            openSelectLevelOnStart = false;   // chỉ có tác dụng 1 lần
            OpenSelectLevelScreen();
        }
    }
    public void StartGame()
    {
        LevelManager.instance.StartSelectedLevel();
    }
    public void OpenHomeScreen()
    {
        if(homePanel.activeSelf == false)
        {
            homePanel.SetActive(true);
            hangarPanel.SetActive(false);
            selectLevelPanel.SetActive(false);
            settingPanel.SetActive(false);
        }
    }
    public void OpenHangarScreen()
    {
        if (hangarPanel.activeSelf == false)
        {
            hangarPanel.SetActive(true);
            homePanel.SetActive(false);
            selectLevelPanel.SetActive(false);
            settingPanel.SetActive(false);
        }
    }
    public void OpenSelectLevelScreen()
    {
        if (selectLevelPanel.activeSelf == false)
        {
            selectLevelPanel.SetActive(true);
            hangarPanel.SetActive(false);
            homePanel.SetActive(false);
            settingPanel.SetActive(false);
        }
    }
    public void OpenSettingScreen()
    {
        if (settingPanel.activeSelf == false)
        {
            settingPanel.SetActive(true);
            selectLevelPanel.SetActive(true);
            hangarPanel.SetActive(false);
            homePanel.SetActive(false);
        }
    }
}
