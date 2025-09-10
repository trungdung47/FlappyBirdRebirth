using System;
using UnityEngine;
using UnityEngine.UI;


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

    public Button btnExitShop;
    public Button btnOpenShop;

    public void Init()
    {
        btnRed.Init();
        btnBlue.Init();
        btnYellow.Init();

        zoneSelectedBird.gameObject.SetActive(false);
        zonePlayGame.gameObject.SetActive(true);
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
}