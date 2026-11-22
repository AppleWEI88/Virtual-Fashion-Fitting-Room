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

    [Header("Save / Load")]
    public bool autoLoadOnStart = true;

    const string SaveKey = "OutfitSaved";

    void Start()
    {
        if (autoLoadOnStart) LoadOutfit();
    }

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

    // ---------- Save / Load ----------
    static int B(bool v) { return v ? 1 : 0; }

    public void SaveOutfit()
    {
        PlayerPrefs.SetInt("Shirt", B(shirt != null && shirt.activeSelf));
        PlayerPrefs.SetInt("Dress", B(dress != null && dress.activeSelf));
        PlayerPrefs.SetInt("Hat", B(hat != null && hat.activeSelf));
        PlayerPrefs.SetInt("Bangle", B(accessories != null && accessories.IsBangleOn()));
        PlayerPrefs.SetInt("Ring", B(accessories != null && accessories.IsRingOn()));
        PlayerPrefs.SetInt("Necklace", B(accessories != null && accessories.IsNecklaceOn()));
        PlayerPrefs.SetInt(SaveKey, 1);
        PlayerPrefs.Save();
        Debug.Log("💾 Outfit saved");
    }

    public void LoadOutfit()
    {
        if (PlayerPrefs.GetInt(SaveKey, 0) == 0)
        {
            Debug.Log("No saved outfit yet");
            return;
        }
        SetOutfit(PlayerPrefs.GetInt("Shirt") == 1,
                  PlayerPrefs.GetInt("Dress") == 1,
                  PlayerPrefs.GetInt("Hat") == 1,
                  PlayerPrefs.GetInt("Bangle") == 1,
                  PlayerPrefs.GetInt("Ring") == 1,
                  PlayerPrefs.GetInt("Necklace") == 1);
        Debug.Log("📂 Outfit loaded");
    }
}

