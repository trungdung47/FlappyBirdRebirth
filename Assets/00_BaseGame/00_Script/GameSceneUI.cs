using System;
using UnityEngine;
using UnityEngine.UI;


public class GameSceneUI : MonoBehaviour
{
    public Button playGame;
    public BtnSelectPlayer btnRed;
    public BtnSelectPlayer btnBlue;
    public  BtnSelectPlayer btnYellow;
    public BtnSelectPlayer btnGreen;
    public BtnSelectPlayer btnPurple;
    public Transform zoneSelectedBird;
    public Transform zonePlayGame;
    
    public void Init()
    {
        btnRed.Init();
        btnBlue.Init(); 
        btnYellow.Init();
        
        zoneSelectedBird.gameObject.SetActive(true);
        zonePlayGame.gameObject.SetActive(false);
        playGame.onClick.AddListener(delegate
        {
            GamePlayController.Instance.birdController.Init();
            zonePlayGame.gameObject.SetActive(false);
            Debug.Log("Test");
        });
    }
    

    public void ActiveZoneGamePlay()
    {
        zoneSelectedBird.gameObject.SetActive(false);
        zonePlayGame.gameObject.SetActive(true);
    }
}

