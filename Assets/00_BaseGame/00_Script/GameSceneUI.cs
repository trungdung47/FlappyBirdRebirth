using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class GameSceneUI : MonoBehaviour
{
    public Button playGame;
    public BtnSelectPlayer btnRed;
    public BtnSelectPlayer btnBlue;
    public BtnSelectPlayer btnYellow;
    public BtnSelectPlayer btnGreen;
    public BtnSelectPlayer btnPurple;
    public Transform zoneSelectedBird;
    public Transform zonePlayGame;
    public Transform zoneGameOver;

    public Button btnExitShop;
    public Button btnOpenShop;
    public Button btnRestart;

    public TMP_Text currentScoreText;
    public TMP_Text highScoreText;

    public void Init()
    {
        btnRed.Init();
        btnBlue.Init();
        btnYellow.Init();

        zoneGameOver.gameObject.SetActive(false);
        zoneSelectedBird.gameObject.SetActive(false);
        zonePlayGame.gameObject.SetActive(true);
        zonePoint.gameObject.SetActive(false);
        playGame.onClick.AddListener(delegate
        {
            GamePlayController.Instance.StartGamePlay();
            zonePlayGame.gameObject.SetActive(false);
            Debug.Log("Test");
        });

        btnExitShop.onClick.AddListener(delegate
        {
            Debug.Log("Exit");
            OpenCloseExit();
        });

        btnOpenShop.onClick.AddListener(delegate
        {
            Debug.Log("OpenShop");
            OpenShop();
        });

        btnRestart.onClick.AddListener(delegate { GamePlayController.Instance.RestartGame(); });
    }


    public void OpenShop()
    {
        zoneSelectedBird.gameObject.SetActive(true);
        zonePlayGame.gameObject.SetActive(false);
    }

    public void OpenCloseExit()
    {
        zonePlayGame.gameObject.SetActive(true);
        zoneSelectedBird.gameObject.SetActive(false);
    }

    public void ActiveZoneGamePlay()
    {
        zoneSelectedBird.gameObject.SetActive(false);
        zonePlayGame.gameObject.SetActive(true);
    }

    public void ShowGameOver()
    {
        zoneGameOver.gameObject.SetActive(true);
    }

    public void UpdatePoint(int score)
    {
        currentScoreText.text = "Score:" + score;

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            highScore = score;
        }

        highScoreText.text = "High Score:" + highScore;
    }

    public Transform zonePoint;

    public void ShowPointZone()
    {
        zonePoint.gameObject.SetActive(true);
    }

    public void HidePointZone()
    {
        zonePoint.gameObject.SetActive(false);
    }
}