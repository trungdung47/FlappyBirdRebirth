using UnityEngine;
using UnityEngine.SceneManagement;


public class GamePlayController : Singleton<GamePlayController>
{
    public BirdController birdController;
    public PipeController pipeController;
    public GameSceneUI gameSceneUI;
    public EnviromentController enviromentController;
    private int score;

    protected override void OnAwake()
    {
        base.OnAwake();
        gameSceneUI.Init();
    }

    public void StartGamePlay()
    {
        score = 0;
        pipeController.Init();
        enviromentController.Init();
        birdController.Init();
        gameSceneUI.UpdatePoint(score);
        gameSceneUI.ShowPointZone();
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        gameSceneUI.HidePointZone();
        gameSceneUI.ShowGameOver();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void AddScore(int value)
    {
        score += value;
        gameSceneUI.UpdatePoint(score);
    }

    // public void ResetScore()
    // {
    //     score = 0;
    //     gameSceneUI.UpdatePoint(score);
    // }
}