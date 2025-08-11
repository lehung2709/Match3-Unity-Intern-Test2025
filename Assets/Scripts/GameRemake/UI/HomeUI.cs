using UnityEngine;
using UnityEngine.UI;

public class HomeUI : MonoBehaviour
{
    [SerializeField] private GameObject container;
    [SerializeField] private Button nomalModeBtn;
    [SerializeField] private Button timeAttackModeBtn;
    [SerializeField] private Button autoWinBtn;
    [SerializeField] private Button autoLoseBtn;



    private void Awake()
    {
        nomalModeBtn.onClick.AddListener(OnNomalModeBtnClick);
        timeAttackModeBtn.onClick.AddListener(OnTimeAttackModeBtnClick);
        autoWinBtn.onClick.AddListener(OnAutoWinBtnClick);
        autoLoseBtn.onClick.AddListener (OnAutoLoseBtnClick);
    }

    private void OnNomalModeBtnClick()
    {
        container.SetActive(false);
        TileMatchGameManager.Instance.Play(TileMatchGameManager.gameMode.NORMAL);
    }
    private void OnTimeAttackModeBtnClick()
    {
        container.SetActive(false);
        TileMatchGameManager.Instance.Play(TileMatchGameManager.gameMode.TIMEATTACK);
    }

    private void OnAutoWinBtnClick()
    {
        container.SetActive(false);
        TileMatchGameManager.Instance.Play(TileMatchGameManager.gameMode.AUTOWIN);
    }
    private void OnAutoLoseBtnClick()
    {
        container.SetActive(false);
        TileMatchGameManager.Instance.Play(TileMatchGameManager.gameMode.AUTOLOSE);
    }

}
