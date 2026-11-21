using UnityEngine;
using UnityEngine.SceneManagement;

public class OutfitManager : MonoBehaviour
{
    [Header("Clothing")]
    public GameObject shirt;
    public GameObject dress;
    public GameObject hat;

    [Header("UI Panels")]
    public GameObject fittingPanel;
    public GameObject resultPanel;

    public void ToggleShirt()
    {
        if (shirt != null) shirt.SetActive(!shirt.activeSelf);
    }

    public void ToggleDress()
    {
        if (dress != null) dress.SetActive(!dress.activeSelf);
    }

    public void ToggleHat()
    {
        if (hat != null) hat.SetActive(!hat.activeSelf);
    }

    public void StartFitting()
    {
        if (fittingPanel != null) fittingPanel.SetActive(true);
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    public void FinishCheckout()
    {
        if (fittingPanel != null) fittingPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}
