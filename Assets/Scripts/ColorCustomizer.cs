using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ColorCustomizer : MonoBehaviour
{
    [Header("Target")]
    public GameObject target;
    public bool replaceTexture = true;

    [Header("Extra targets (plain colour, e.g. the dress)")]
    public GameObject[] extraTargets;

    [Header("Two-tone pattern")]
    public TMP_Text modeLabel;

    [Header("Palette")]
    public Color[] palette = new Color[5];

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
    static readonly int ColorA = Shader.PropertyToID("_ColorA");
    static readonly int ColorB = Shader.PropertyToID("_ColorB");
    static readonly int Stripes = Shader.PropertyToID("_Stripes");

    class Saved
    {
        public GameObject owner;
        public Material mat;
        public bool twoTone;
        public Color baseColor;
        public Texture baseMap;
        public Color a, b;
        public float stripes;
    }

    readonly List<Saved> shirt = new List<Saved>();
    readonly List<Saved> extras = new List<Saved>();
    bool editB;

    void Awake()
    {
        Collect(target, shirt);
        if (extraTargets != null)
            foreach (GameObject go in extraTargets) Collect(go, extras);

        Debug.Log("ColorCustomizer ready, materials found: " + (shirt.Count + extras.Count));
        UpdateLabel();
    }

    void Collect(GameObject go, List<Saved> list)
    {
        if (go == null) return;
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material m in r.materials)
            {
                Saved s = new Saved();
                s.owner = go;
                s.mat = m;
                s.twoTone = m.HasProperty(ColorA);
                if (m.HasProperty(BaseColor)) s.baseColor = m.GetColor(BaseColor);
                if (m.HasProperty(BaseMap)) s.baseMap = m.GetTexture(BaseMap);
                if (s.twoTone)
                {
                    s.a = m.GetColor(ColorA);
                    s.b = m.GetColor(ColorB);
                    s.stripes = m.GetFloat(Stripes);
                }
                list.Add(s);
            }
        }
    }

    public void SetColorByIndex(int index)
    {
        if (palette == null || index < 0 || index >= palette.Length) return;
        Color c = palette[index];
        c.a = 1f;

        foreach (Saved s in shirt)
        {
            if (s.owner == null || !s.owner.activeInHierarchy) continue;
            if (s.twoTone) s.mat.SetColor(editB ? ColorB : ColorA, c);
            else Paint(s.mat, c);
        }
        foreach (Saved s in extras)
        {
            if (s.owner == null || !s.owner.activeInHierarchy) continue;
            Paint(s.mat, c);
        }
    }

    void Paint(Material m, Color c)
    {
        if (m.HasProperty(BaseColor)) m.SetColor(BaseColor, c);
        if (replaceTexture && m.HasProperty(BaseMap)) m.SetTexture(BaseMap, null);
    }

    public void ToggleEditTarget()
    {
        editB = !editB;
        UpdateLabel();
    }

    public void SetStripes(float value)
    {
        foreach (Saved s in shirt)
            if (s.twoTone) s.mat.SetFloat(Stripes, value);
    }

    public void ResetColor()
    {
        Restore(shirt);
        Restore(extras);
        editB = false;
        UpdateLabel();
    }

    void Restore(List<Saved> list)
    {
        foreach (Saved s in list)
        {
            if (s.twoTone)
            {
                s.mat.SetColor(ColorA, s.a);
                s.mat.SetColor(ColorB, s.b);
                s.mat.SetFloat(Stripes, s.stripes);
            }
            if (s.mat.HasProperty(BaseColor)) s.mat.SetColor(BaseColor, s.baseColor);
            if (s.mat.HasProperty(BaseMap)) s.mat.SetTexture(BaseMap, s.baseMap);
        }
    }

    void UpdateLabel()
    {
        if (modeLabel == null) return;
        modeLabel.text = editB ? "Edit: B" : "Edit: A";
    }
}