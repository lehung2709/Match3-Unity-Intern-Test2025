using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Back2MenuBtn : MonoBehaviour
{

    private void Start()
    {
        Button btn = GetComponent<Button>();

        if (btn != null)
        {
            btn.onClick.AddListener(BackToMenu);
        }
        
    }

    private void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
