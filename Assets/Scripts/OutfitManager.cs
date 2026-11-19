using UnityEngine;
using UnityEngine.SceneManagement;

public class OutfitManager : MonoBehaviour
{
    [Header("Clothing References")]
    public GameObject hatToToggle;
    public GameObject shirtToToggle;
    public GameObject dressToToggle;
    public GameObject braceletToToggle;
    public GameObject necklaceToToggle;

    [Header("UI Panel")]
    public GameObject resultPanel;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ToggleHat()
    {
        if (hatToToggle != null)
            hatToToggle.SetActive(!hatToToggle.activeSelf);
    }

    public void ToggleShirt()
    {
        if (shirtToToggle != null)
            shirtToToggle.SetActive(!shirtToToggle.activeSelf);
    }

    public void ToggleDress()
    {
        if (dressToToggle != null)
            dressToToggle.SetActive(!dressToToggle.activeSelf);
    }

    public void ToggleBracelet()
    {
        if (braceletToToggle != null)
            braceletToToggle.SetActive(!braceletToToggle.activeSelf);
    }

    public void ToggleNecklace()
    {
        if (necklaceToToggle != null)
            necklaceToToggle.SetActive(!necklaceToToggle.activeSelf);
    }

    public void ShowResult()
    {
        if (resultPanel != null)
            resultPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}