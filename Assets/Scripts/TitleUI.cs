using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TitleUI : MonoBehaviour
{
    public SceneChanger changer;
    public Button startButton;
    public Button endButton;

    private void Start()
    {
        startButton.onClick.AddListener(GameStart);
        endButton.onClick.AddListener(GameEnd);
    }

    public void GameStart()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.isPause = false;
        }
        changer.SceneChange("Stage");
    }

    public void GameEnd()
    {
        Debug.Log("GameEnd");
        Application.Quit();
    }

}
