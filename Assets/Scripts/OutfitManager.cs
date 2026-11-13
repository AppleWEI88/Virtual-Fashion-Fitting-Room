using UnityEngine;
using UnityEngine.SceneManagement;

public class OutfitManager : MonoBehaviour
{
    [Header("商品绑定")]
    public GameObject hatToToggle;       // 红帽子
    public GameObject shirtToToggle;     // 蓝衣服
    public GameObject dressToToggle;     // 黑裙子
    
    [Header("UI 面板")]
    public GameObject resultPanel;       // 结算面板

    void Start()
    {
        // 【核心修复】游戏一开始，强行解锁鼠标并让鼠标可见，防止点不到按钮！
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // 控制帽子
    public void ToggleHat()
    {
        if (hatToToggle != null) 
            hatToToggle.SetActive(!hatToToggle.activeSelf);
    }

    // 控制衣服
    public void ToggleShirt()
    {
        if (shirtToToggle != null) 
            shirtToToggle.SetActive(!shirtToToggle.activeSelf);
    }

    // 控制裙子
    public void ToggleDress()
    {
        if (dressToToggle != null) 
            dressToToggle.SetActive(!dressToToggle.activeSelf);
    }

    // 显示结算面板
    public void ShowResult()
    {
        if (resultPanel != null) 
            resultPanel.SetActive(true);
    }

    // 返回主菜单
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}