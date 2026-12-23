using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    int currentWave = 0;

    GameState currentGameState;

    void Awake()
    {
        Instance = this;
    }

    public int GetWaveNumber()
    {
        return currentWave;
    }

    public void ChangeState (GameState newState)
    {
        currentGameState = newState;
        //HandleStateChanged();
    }

  /*  private void HandleStateChanged()
    {
        switch (currentGameState)
        {
            case GameState.Playing:
                WaveBuffsManager.Instance.HideBuffSelection();
                break;
            case GameState.BuffSelection:
                WaveBuffsManager.Instance.ShowBuffSelection();
                break;
        }
    } */ 

    public enum GameState
    {
        Playing,
        
        BuffSelection,
    }
}
