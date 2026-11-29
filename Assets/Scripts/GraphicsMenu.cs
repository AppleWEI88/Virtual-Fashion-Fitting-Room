using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class GraphicsMenu : MonoBehaviour
{
    [Header("Panel")]
    public GameObject settingsPanel;

    [Header("Targets")]
    public Volume globalVolume;     // the Global Volume object (post-processing)
    public Light mainLight;         // the Directional Light (shadows)

    [Header("Toggles (optional)")]
    public Toggle postFxToggle;
    public Toggle shadowsToggle;
    public Toggle fullscreenToggle;

    const string PostFxKey = "Gfx_PostFX";
    const string ShadowKey = "Gfx_Shadows";
    const string QualityKey = "Gfx_Quality";
    const string FullscreenKey = "Gfx_Fullscreen";

    void Start()
    {
        bool postFx = PlayerPrefs.GetInt(PostFxKey, 1) == 1;
        bool shadows = PlayerPrefs.GetInt(ShadowKey, 1) == 1;
        bool fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;

        ApplyPostFx(postFx);
        ApplyShadows(shadows);

        if (PlayerPrefs.HasKey(QualityKey))
            QualitySettings.SetQualityLevel(PlayerPrefs.GetInt(QualityKey), true);
        if (PlayerPrefs.HasKey(FullscreenKey))
            Screen.fullScreen = fullscreen;

        // show saved state on the toggles without triggering events
        if (postFxToggle != null) postFxToggle.SetIsOnWithoutNotify(postFx);
        if (shadowsToggle != null) shadowsToggle.SetIsOnWithoutNotify(shadows);
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    // ---------- Panel ----------
    public void ToggleSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    // ---------- Post-processing ----------
    void ApplyPostFx(bool on)
    {
        if (globalVolume != null) globalVolume.enabled = on;
    }

    public void SetPostProcessing(bool on)
    {
        ApplyPostFx(on);
        PlayerPrefs.SetInt(PostFxKey, on ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log("🎛 Post-processing: " + on);
    }

    // ---------- Shadows ----------
    void ApplyShadows(bool on)
    {
        if (mainLight != null) mainLight.shadows = on ? LightShadows.Soft : LightShadows.None;
    }

    public void SetShadows(bool on)
    {
        ApplyShadows(on);
        PlayerPrefs.SetInt(ShadowKey, on ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log("🎛 Shadows: " + on);
    }

    // ---------- Fullscreen ----------
    public void SetFullscreen(bool on)
    {
        Screen.fullScreen = on;
        PlayerPrefs.SetInt(FullscreenKey, on ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log("🎛 Fullscreen: " + on);
    }

    // ---------- Quality level ----------
    void SetQuality(int index)
    {
        index = Mathf.Clamp(index, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(index, true);
        PlayerPrefs.SetInt(QualityKey, index);
        PlayerPrefs.Save();
        Debug.Log("🎛 Quality: " + QualitySettings.names[index]);
    }

    public void QualityLow()  { SetQuality(0); }
    public void QualityHigh() { SetQuality(QualitySettings.names.Length - 1); }
}
