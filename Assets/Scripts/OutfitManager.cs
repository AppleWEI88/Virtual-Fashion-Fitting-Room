using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class OutfitData
{
    public bool shirt, dress, hat, bangle, ring, necklace;
}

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

    // ---------- Save / Load (JSON file) ----------
    string SavePath
    {
        get { return Path.Combine(Application.persistentDataPath, "outfit.json"); }
    }

    public void SaveOutfit()
    {
        var data = new OutfitData
        {
            shirt = shirt != null && shirt.activeSelf,
            dress = dress != null && dress.activeSelf,
            hat = hat != null && hat.activeSelf,
            bangle = accessories != null && accessories.IsBangleOn(),
            ring = accessories != null && accessories.IsRingOn(),
            necklace = accessories != null && accessories.IsNecklaceOn()
        };

        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
            Debug.Log("Outfit saved to " + SavePath);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Could not save outfit: " + e.Message);
        }
    }

    public void LoadOutfit()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("No saved outfit yet");
            return;
        }

        try
        {
            var data = JsonUtility.FromJson<OutfitData>(File.ReadAllText(SavePath));
            SetOutfit(data.shirt, data.dress, data.hat,
                      data.bangle, data.ring, data.necklace);
            Debug.Log("Outfit loaded from " + SavePath);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Could not load outfit: " + e.Message);
        }
    }
}
