using UnityEngine;
using UnityEngine.UI;


public class BtnSelectPlayer : MonoBehaviour
{
    public BirdName BirdName;
        

    private void HandleSelectedBird()
    {
        GamePlayController.Instance.birdController.birdName =  BirdName;
        GamePlayController.Instance.gameSceneUI.ActiveZoneGamePlay();
        
    }

    public Button mainButton;

    public void Init()
    {
        mainButton.onClick.AddListener(HandleSelectedBird);
    }
    
}