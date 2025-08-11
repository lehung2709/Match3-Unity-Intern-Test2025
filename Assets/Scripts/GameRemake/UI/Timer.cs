using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class CountdownTimer : MonoBehaviour
{
    [SerializeField] GameObject container;

    [SerializeField] private float startTime = 60f;

    [SerializeField] Text timerText;


    private float remainingTime;

    private bool isRunning = false;

    private void Start()
    {
        TileMatchGameManager.Instance.OnPlay += OnPlay;
        TileMatchGameManager.Instance.OnWin += StopTimer;
    }

    void Update()
    {
        if (!isRunning) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isRunning = false;
            UpdateText();
            StopTimer();
            TileMatchGameManager.Instance.GameOver();

        }
        else
        {
            UpdateText();
        }
    }

    private void OnPlay(TileMatchGameManager.gameMode gameMode)
    {
        if(gameMode == TileMatchGameManager.gameMode.TIMEATTACK)
        {
            StartTimer();
        } 
            
    }    

    void UpdateText()
    {
       
        timerText.text = remainingTime.ToString("F2");
    }

    public void StartTimer()
    {
        container.SetActive(true);
        remainingTime = startTime;
        isRunning = true;
    }

    public void StopTimer()
    {
        container.SetActive(false);
        isRunning = false;
    }

   
}
