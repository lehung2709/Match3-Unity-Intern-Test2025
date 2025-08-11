using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuUI : MonoBehaviour
{
    [SerializeField] private Button oldGamePlayBtn;
    [SerializeField] private Button newGamePlayBtn;

    
    private void Start()
    {
        if (oldGamePlayBtn != null)
            oldGamePlayBtn.onClick.AddListener(LoadOldGame);

        if (newGamePlayBtn != null)
            newGamePlayBtn.onClick.AddListener(LoadNewGame);
    }

    private void LoadOldGame()
    {
        SceneManager.LoadScene("Game");
    }

    private void LoadNewGame()
    {
        SceneManager.LoadScene("GameRemake");
    }
}
