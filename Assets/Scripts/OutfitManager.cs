using UnityEngine;
using UnityEngine.SceneManagement;

public class OutfitManager : MonoBehaviour
{
    public GameObject hatToToggle; 
    public GameObject shirtToToggle;
    
    // 新增：结算面板
    public GameObject resultPanel;

    public void ToggleHat()
    {
        if (hatToToggle != null)
        {
            hatToToggle.SetActive(!hatToToggle.activeSelf);
        }
    }

    public void ToggleShirt()
    {
        if (shirtToToggle != null)
        {
            shirtToToggle.SetActive(!shirtToToggle.activeSelf);
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    // 新增：显示结算面板
    public void ShowResult()
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }
    }
}