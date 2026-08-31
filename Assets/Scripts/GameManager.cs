using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int playerScore; // 플레이어의 점수 변수
    public bool isOver;
    public bool isPause;
    public bool isClear;

    public float timer;
    public float givenTime;
    public float gameCountdown;

    public GameObject gameOverPanel;
    public GameObject gameClearPanel;

    AudioSource soundManagerAudioSource;
    public AudioClip gameOverSound;
    public AudioClip gameClearSound;

    private void Awake() // 게임매니저 싱글톤 구현
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    public void Start()
    {
        isOver = false;
        isClear = false;
        isPause = false;
        givenTime = 150; // 게임 시작 시 시간 초기화
        timer = 0f;
        gameCountdown = givenTime;
        soundManagerAudioSource = GameObject.Find("SoundManager").GetComponent<AudioSource>();
    }


    private void Update()
    {
        // 일시정지/오버/클리어 상태에서는 타이머 진행 금지
        if (isPause || isOver || isClear)
            return;

        timer += Time.deltaTime;
        gameCountdown = givenTime - timer;

        if (gameCountdown <= 0f)
        {
            GameClear();
        }
    }

    public void GameClear()
    {
        isClear = true;
        isPause = true;
        isOver = false;

        Time.timeScale = 0f;

        soundManagerAudioSource.Stop();
        soundManagerAudioSource.PlayOneShot(gameClearSound, 0.5f);
        if (gameClearPanel != null) gameClearPanel.SetActive(true);
    }

    public void GameOver()
    {
        isOver = true;
        isPause = true;
        isClear = false;

        Time.timeScale = 0f;

        soundManagerAudioSource.Stop();
        soundManagerAudioSource.PlayOneShot(gameOverSound, 0.5f);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void ResetGame()
    {
        isOver = false;
        isClear = false;
        isPause = false;
        playerScore = 0;
        timer = 0f;
        gameCountdown = givenTime;
    }

}