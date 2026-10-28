using UnityEngine;

public class OutfitManager : MonoBehaviour
{
    // 第一件商品（红帽子）
    public GameObject hatToToggle;
    // 第二件商品（蓝衣服）
    public GameObject shirtToToggle;

    // 控制帽子的方法
    public void ToggleHat()
    {
        if (hatToToggle != null)
        {
            hatToToggle.SetActive(!hatToToggle.activeSelf);
        }
    }

    // 控制衣服的方法
    public void ToggleShirt()
    {
        if (shirtToToggle != null)
        {
            shirtToToggle.SetActive(!shirtToToggle.activeSelf);
        }
    }

    // 返回主菜单的方法
    public void BackToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene");
    }
}