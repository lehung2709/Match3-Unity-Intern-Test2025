using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ReLoadSceneBtn : MonoBehaviour
{
    private void Start()
    {
        Button btn = GetComponent<Button>();

        if (btn != null)
        {
            btn.onClick.AddListener(ReloadScene);
        }
      
    }

    private void ReloadScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
