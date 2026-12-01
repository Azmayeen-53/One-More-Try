using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private Button level02Button;
    [SerializeField] private Button level03Button;
    [SerializeField] private GameObject MainMenuPanel;
    [SerializeField] private GameObject LevelSelectionPanel;

    private void Start()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        level02Button.interactable = unlockedLevel >= 2;
        level03Button.interactable = unlockedLevel >= 3;
    }

    public void OpenLevelSelection()
    {
        MainMenuPanel.SetActive(false);
        LevelSelectionPanel.SetActive(true);
    }
    public void BackToMainMenu()
    {
        LevelSelectionPanel.SetActive(false);
        MainMenuPanel.SetActive(true);
    }
    public void LoadLevel01()
    {
        SceneManager.LoadScene("Level_01");
    }

    public void LoadLevel02()
    {
        SceneManager.LoadScene("Level_02");
    }
    public void LoadLevel03()
{
    SceneManager.LoadScene("Level_03");
}
    public void QuitGame()
    {
        Application.Quit();
    }
}