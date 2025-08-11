using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinLoseUI : MonoBehaviour
{
    [SerializeField] private GameObject container;
    [SerializeField] private Text text;
    [SerializeField] private Button okBtn;

    private void Awake()
    {
        okBtn.onClick.AddListener(ReloadScene);
    }

    void Start()
    {
        TileMatchGameManager.Instance.OnWin += OnWin;
        TileMatchGameManager.Instance.OnGameOver += OnGameOver;
    }

    private void OnWin()
    {
        container.SetActive(true); 
        text.text = "WIN";

    }
    private void OnGameOver()
    {
        container.SetActive(true);
        text.text = "GAMEOVER";

    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }    



}
