using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InGameUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public Button pauseButton;

    public GameObject pausePanel;
    public Button returnButton;
    public Button titleButton;

    public Button[] restartButton;
    public Button[] gameTitleButton;

    public SceneChanger changer;

    public GameObject gameOverPanel;
    public GameObject gameClearPanel;

    private void Start()
    {
        pauseButton.onClick.AddListener(GamePause);
        returnButton.onClick.AddListener(GameResume);
        titleButton.onClick.AddListener(ReturnTitle);

        for (int i = 0; i < restartButton.Length; i++)
        {
            restartButton[i].onClick.AddListener(RestartGame);
            gameTitleButton[i].onClick.AddListener(ReturnTitle);
        }

        GameManager.instance.gameOverPanel = gameOverPanel;
        GameManager.instance.gameClearPanel = gameClearPanel;
    }

    private void Update()
    {
        scoreText.text = $"{GameManager.instance.playerScore} Kill";
        timeText.text = GameManager.instance.gameCountdown.ToString("000");
    }
    public void GamePause()
    {
        GameManager.instance.isPause = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void GameResume()
    {
        GameManager.instance.isPause = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void ReturnTitle()
    {
        GameManager.instance.ResetGame();
        GameManager.instance.isPause = true; // 타이틀 화면에 머무는 동안 타이머 정지
        Time.timeScale = 1f;
        changer.SceneChange("Title");
    }

    private void RestartGame()
    {
        GameManager.instance.ResetGame();
        Time.timeScale = 1f;
        changer.SceneChange("Stage");
    }
}
