using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class WeatherController : MonoBehaviour
{
    public Light sun;
    public Light[] spotLights;
    public float transitionTime = 2f;
    public bool startAsDay = true;

    Material sky;
    bool hasTint, hasExposure;
    Color dayTint, nightTint, daySun, nightSun;
    float dayExposure, nightExposure, daySunIntensity, nightSunIntensity;
    float[] daySpot;
    float t;        // 0 = day, 1 = night
    float target;
    Coroutine running;

    void Start()
    {
        // Work on a copy so the skybox asset itself is never changed
        sky = new Material(RenderSettings.skybox);
        RenderSettings.skybox = sky;
        hasTint = sky.HasProperty("_Tint");
        hasExposure = sky.HasProperty("_Exposure");

        dayTint = hasTint ? sky.GetColor("_Tint") : Color.white;
        nightTint = dayTint * new Color(0.35f, 0.4f, 0.8f, 1f);
        dayExposure = hasExposure ? sky.GetFloat("_Exposure") : 1f;
        nightExposure = dayExposure * 0.2f;

        daySun = sun.color;
        daySunIntensity = sun.intensity;
        nightSun = new Color(0.55f, 0.65f, 1f);
        nightSunIntensity = daySunIntensity * 0.15f;

        daySpot = new float[spotLights.Length];
        for (int i = 0; i < spotLights.Length; i++)
            daySpot[i] = spotLights[i].intensity;

        target = startAsDay ? 0f : 1f;
        Apply(target);
    }

    void Apply(float k)
    {
        t = k;
        if (hasTint) sky.SetColor("_Tint", Color.Lerp(dayTint, nightTint, k));
        if (hasExposure) sky.SetFloat("_Exposure", Mathf.Lerp(dayExposure, nightExposure, k));
        sun.color = Color.Lerp(daySun, nightSun, k);
        sun.intensity = Mathf.Lerp(daySunIntensity, nightSunIntensity, k);
        for (int i = 0; i < spotLights.Length; i++)
            spotLights[i].intensity = Mathf.Lerp(daySpot[i], daySpot[i] * 1.8f, k);
        DynamicGI.UpdateEnvironment();
    }

    IEnumerator Fade(float to)
    {
        float from = t, elapsed = 0f;
        while (elapsed < transitionTime)
        {
            elapsed += Time.unscaledDeltaTime;
            Apply(Mathf.Lerp(from, to, elapsed / transitionTime));
            yield return null;
        }
        Apply(to);
    }

    void Go(float to)
    {
        target = to;
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Fade(to));
        Debug.Log("Weather: " + (to > 0.5f ? "Night" : "Day"));
    }

    public void SetDay() { Go(0f); }
    public void SetNight() { Go(1f); }
    public void ToggleDayNight() { Go(target > 0.5f ? 0f : 1f); }
}
