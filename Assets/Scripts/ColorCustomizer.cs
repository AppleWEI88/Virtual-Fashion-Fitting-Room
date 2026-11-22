using UnityEngine;

public class ColorCustomizer : MonoBehaviour
{
    [Header("Target")]
    public GameObject target;          // the item to recolour (e.g. Black Dress)
    public bool replaceTexture = true; // true = solid colour, false = tint the texture

    [Header("Palette")]
    public Color[] palette = new Color[]
    {
        new Color(0.85f, 0.1f, 0.15f),  // 0 Red
        new Color(0.15f, 0.35f, 0.85f), // 1 Blue
        new Color(0.1f, 0.6f, 0.3f),    // 2 Green
        new Color(0.95f, 0.5f, 0.7f),   // 3 Pink
        new Color(0.5f, 0.2f, 0.7f)     // 4 Purple
    };

    Material[] mats;
    Color[] originalColors;
    Texture[] originalTextures;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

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
            list.AddRange(r.materials); // material instances, shared assets stay untouched

        mats = list.ToArray();
        originalColors = new Color[mats.Length];
        originalTextures = new Texture[mats.Length];

        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i].HasProperty(BaseColor)) originalColors[i] = mats[i].GetColor(BaseColor);
            if (mats[i].HasProperty(BaseMap)) originalTextures[i] = mats[i].GetTexture(BaseMap);
        }
        Debug.Log("🎨 ColorCustomizer ready, materials found: " + mats.Length);
    }

    public void SetColorByIndex(int index)
    {
        if (mats == null || index < 0 || index >= palette.Length) return;
        Color c = palette[index];

        foreach (Material m in mats)
        {
            if (m.HasProperty(BaseColor)) m.SetColor(BaseColor, c);
            if (replaceTexture && m.HasProperty(BaseMap)) m.SetTexture(BaseMap, null);
        }
        Debug.Log("🎨 Colour changed to palette " + index);
    }

    public void ResetColor()
    {
        if (mats == null) return;
        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i].HasProperty(BaseColor)) mats[i].SetColor(BaseColor, originalColors[i]);
            if (mats[i].HasProperty(BaseMap)) mats[i].SetTexture(BaseMap, originalTextures[i]);
        }
        Debug.Log("🎨 Colour reset");
    }
}
