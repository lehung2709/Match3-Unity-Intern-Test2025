using System;
using UnityEngine;

public class TileMatchGameManager : MonoBehaviour
{
    public enum gameMode
    {
        TIMEATTACK,
        NORMAL,
        AUTOWIN,
        AUTOLOSE
    }
    public static TileMatchGameManager Instance { get; private set; }
    public gameMode Mode { get; private set; }
    public event Action<gameMode> OnPlay;
    public event Action OnGameOver;
    public event Action OnWin;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    public void Play(gameMode gameMode)
    {
        OnPlay?.Invoke(gameMode);
        Mode = gameMode;
    }    

    public void GameOver()
    {
        OnGameOver?.Invoke();
    }    

    public void Win()
    {
        OnWin?.Invoke();
    }    

}
