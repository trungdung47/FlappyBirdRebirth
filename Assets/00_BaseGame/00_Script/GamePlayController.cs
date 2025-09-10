using UnityEngine;


public class GamePlayController : Singleton<GamePlayController>
{
    public BirdController birdController;
    public PipeController pipeController;
    public GameSceneUI gameSceneUI;
    public EnviromentController enviromentController;

    protected override void OnAwake()
    {
        base.OnAwake();
        gameSceneUI.Init();
        
    }

    public void StartGamePlay()
    {
        pipeController.Init();
        enviromentController.Init();
        birdController.Init();
    }
}

