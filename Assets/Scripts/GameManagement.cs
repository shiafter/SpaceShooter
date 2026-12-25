using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagement : MonoBehaviour
{
    public static GameManagement instance;
    public GameObject pausePanel;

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
    public void TogglePausePanel()
    {
        if(pausePanel.activeSelf == false)
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
    public void BackToHomeScreen()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("HomeScene");
    }
    public void BackToSelectLevel()
    {
        Time.timeScale = 1f;
        HomeScreenController.openSelectLevelOnStart = true;
        SceneManager.LoadScene("HomeScene");
    }
    public void NextLevel()
    {
        LevelManager.instance.GoToNextLevel();
    }
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
