using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultManager : MonoBehaviour
{
    [Header("把你的ResultPanel拖到这里")]
    public GameObject resultPanel;

    public void ShowResultScreen()
    {
        // 弹出结算面板
        resultPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        // 返回主菜单场景
        SceneManager.LoadScene("MainMenuScene");
    }
}