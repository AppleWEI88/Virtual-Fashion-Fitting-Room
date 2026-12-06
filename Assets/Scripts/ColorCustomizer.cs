using UnityEngine;
using TMPro;

public class ColorCustomizer : MonoBehaviour
{
    [Header("Target")]
    public GameObject target;
    public bool replaceTexture = true;

    [Header("Two-tone pattern")]
    public TMP_Text modeLabel;
    bool editB = false;

    [Header("Palette")]
    public Color[] palette = new Color[]
    {
        new Color(0.85f, 0.1f, 0.15f),
        new Color(0.15f, 0.35f, 0.85f),
        new Color(0.1f, 0.6f, 0.3f),
        new Color(0.95f, 0.5f, 0.7f),
        new Color(0.5f, 0.2f, 0.7f)
    };

    Material[] mats;
    Color[] originalColors;
    Color[] originalA;
    Color[] originalB;
    float[] originalStripes;
    Texture[] originalTextures;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
    static readonly int ColorA = Shader.PropertyToID("_ColorA");
    static readonly int ColorB = Shader.PropertyToID("_ColorB");
    static readonly int Stripes = Shader.PropertyToID("_Stripes");

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("ColorCustomizer: target is not assigned");
            return;
        }

        Renderer[] rends = target.GetComponentsInChildren<Renderer>(true);
        var list = new System.Collections.Generic.List<Material>();
        foreach (Renderer r in rends)
            list.AddRange(r.materials);

        mats = list.ToArray();
        originalColors = new Color[mats.Length];
        originalA = new Color[mats.Length];
        originalB = new Color[mats.Length];
        originalStripes = new float[mats.Length];
        originalTextures = new Texture[mats.Length];

        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i].HasProperty(BaseColor)) originalColors[i] = mats[i].GetColor(BaseColor);
            if (mats[i].HasProperty(BaseMap)) originalTextures[i] = mats[i].GetTexture(BaseMap);
            if (mats[i].HasProperty(ColorA)) originalA[i] = mats[i].GetColor(ColorA);
            if (mats[i].HasProperty(ColorB)) originalB[i] = mats[i].GetColor(ColorB);
            if (mats[i].HasProperty(Stripes)) originalStripes[i] = mats[i].GetFloat(Stripes);
        }
        UpdateLabel();
        Debug.Log("ColorCustomizer ready, materials found: " + mats.Length);
    }

    public void SetColorByIndex(int index)
    {
        if (mats == null || index < 0 || index >= palette.Length) return;
        Color c = palette[index];

        foreach (Material m in mats)
        {
            if (m.HasProperty(ColorA))
            {
                m.SetColor(editB ? ColorB : ColorA, c);
            }
            else
            {
                if (m.HasProperty(BaseColor)) m.SetColor(BaseColor, c);
                if (replaceTexture && m.HasProperty(BaseMap)) m.SetTexture(BaseMap, null);
            }
        }
    }

    public void ToggleEditTarget()
    {
        editB = !editB;
        UpdateLabel();
    }

    public void SetStripes(float value)
    {
        if (mats == null) return;
        foreach (Material m in mats)
            if (m.HasProperty(Stripes)) m.SetFloat(Stripes, value);
    }

    public void ResetColor()
    {
        if (mats == null) return;
        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i].HasProperty(ColorA))
            {
                mats[i].SetColor(ColorA, originalA[i]);
                mats[i].SetColor(ColorB, originalB[i]);
                mats[i].SetFloat(Stripes, originalStripes[i]);
            }
            else
            {
                if (mats[i].HasProperty(BaseColor)) mats[i].SetColor(BaseColor, originalColors[i]);
                if (mats[i].HasProperty(BaseMap)) mats[i].SetTexture(BaseMap, originalTextures[i]);
            }
        }
        editB = false;
        UpdateLabel();
    }

    void UpdateLabel()
    {
        if (modeLabel == null) return;
        modeLabel.text = editB ? "Edit: B" : "Edit: A";
    }
}