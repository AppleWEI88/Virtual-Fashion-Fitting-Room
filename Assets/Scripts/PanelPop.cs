using UnityEngine;

public class PanelPop : MonoBehaviour
{
    public float duration = 0.18f;
    float t = 1f;

    void OnEnable()
    {
        t = 0f;
        transform.localScale = Vector3.one * 0.85f;
    }

    void Update()
    {
        if (t >= 1f) return;
        t += Time.unscaledDeltaTime / duration;
        float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);
        transform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, k);
    }
}
