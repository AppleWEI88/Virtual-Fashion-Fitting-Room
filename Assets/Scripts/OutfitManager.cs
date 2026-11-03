using UnityEngine;
using UnityEngine.SceneManagement;

public class OutfitManager : MonoBehaviour
{
    public GameObject hatToToggle; 
    public GameObject shirtToToggle;
    public GameObject dressToToggle; // 新增：裙子变量
    public GameObject resultPanel;

    public void ToggleHat()
    {
        if (hatToToggle != null) hatToToggle.SetActive(!hatToToggle.activeSelf);
    }

    public void ToggleShirt()
    {
        if (shirtToToggle != null) shirtToToggle.SetActive(!shirtToToggle.activeSelf);
    }

    // 新增：控制裙子的方法
    public void ToggleDress()
    {
        if (dressToToggle != null) dressToToggle.SetActive(!dressToToggle.activeSelf);
    }

    public void ShowResult()
    {
        if (resultPanel != null) resultPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}