using UnityEngine;

public class GameManager : MonoBehaviour
{

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        Win
    }

    public GameState currentState;

    private void Start()
    {
        ChangeState(GameState.Playing);
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            ChangeState(GameState.Paused);
    }

    private void OnApplicationFocus(bool focus)
    {
        if (focus)
            ChangeState(GameState.Playing);
    }

    public void ChangeState(GameState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case GameState.MainMenu:
                MainMenuState();
                break;

            case GameState.Playing:
                PlayingState();
                break;

            case GameState.Paused:
                PauseState();
                break;

            case GameState.GameOver:
                GameOverState();
                break;

            case GameState.Win:
                WinState();
                break;
        }
    }

    void MainMenuState()
    {
        Debug.Log("Main Menu");
        Time.timeScale = 1;
    }

    void PlayingState()
    {
        Debug.Log("Game Playing");
        Time.timeScale = 1;
    }

    void PauseState()
    {
        Debug.Log("Game Paused");
        Time.timeScale = 0;
    }

    void GameOverState()
    {
        Debug.Log("Game Over");
        Time.timeScale = 0;
    }

    void WinState()
    {
        Debug.Log("You Win");
        Time.timeScale = 0;
    }
}