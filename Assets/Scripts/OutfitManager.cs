using UnityEngine;
using UnityEngine.SceneManagement;

public class OutfitManager : MonoBehaviour
{
    [Header("Clothing")]
    public GameObject shirt;
    public GameObject dress;
    public GameObject hat;

    [Header("Jewellery")]
    public AccessoryCtrl accessories;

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

    // ---------- Presets ----------
    void SetOutfit(bool wearShirt, bool wearDress, bool wearHat,
                   bool bangle, bool ring, bool necklace)
    {
        if (shirt != null) shirt.SetActive(wearShirt);
        if (dress != null) dress.SetActive(wearDress);
        if (hat != null) hat.SetActive(wearHat);
        if (accessories != null) accessories.SetAccessories(bangle, ring, necklace);
    }

    public void RandomOutfit()
    {
        SetOutfit(Random.value > 0.5f, Random.value > 0.5f, Random.value > 0.5f,
                  Random.value > 0.5f, Random.value > 0.5f, Random.value > 0.5f);
    }

    public void PresetCasual()  { SetOutfit(true, false, true, true, false, false); }
    public void PresetEvening() { SetOutfit(false, true, false, true, true, true); }
    public void ClearOutfit()   { SetOutfit(false, false, false, false, false, false); }
}

