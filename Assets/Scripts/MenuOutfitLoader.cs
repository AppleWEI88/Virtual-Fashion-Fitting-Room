using System.IO;
using UnityEngine;

public class MenuOutfitLoader : MonoBehaviour
{
    public GameObject shirt, dress, hat, bangle, ring, necklace;

    void Start()
    {
        string path = Path.Combine(Application.persistentDataPath, "outfit.json");

        // no saved outfit yet: show the plain character
        if (!File.Exists(path)) { Apply(false, false, false, false, false, false); return; }

        try
        {
            var d = JsonUtility.FromJson<OutfitData>(File.ReadAllText(path));
            Apply(d.shirt, d.dress, d.hat, d.bangle, d.ring, d.necklace);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Could not load outfit: " + e.Message);
        }
    }

    void Apply(bool s, bool d, bool h, bool b, bool r, bool n)
    {
        Set(shirt, s); Set(dress, d); Set(hat, h);
        Set(bangle, b); Set(ring, r); Set(necklace, n);
    }

    static void Set(GameObject g, bool on) { if (g != null) g.SetActive(on); }
}

