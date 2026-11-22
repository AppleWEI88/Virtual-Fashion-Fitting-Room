
 using UnityEngine;

public class AccessoryCtrl : MonoBehaviour
{
    public GameObject Bangle;
    public GameObject Ring;
    public GameObject Necklace;

    private void Start()
    {
        Debug.Log("✅ AccessoryCtrl Started");
        Debug.Log("Bangle = " + (Bangle != null ? "Assigned" : "NULL"));
        Debug.Log("Ring = " + (Ring != null ? "Assigned" : "NULL"));
        Debug.Log("Necklace = " + (Necklace != null ? "Assigned" : "NULL"));
    }

    public void ToggleBangle()
    {
        if (Bangle == null)
        {
            Debug.LogError("❌ Bangle reference is NULL");
            return;
        }
        bool state = !Bangle.activeSelf;
        Bangle.SetActive(state);
        Debug.Log("🔁 Toggle Bangle -> " + state);
    }

    public void ToggleRing()
    {
        if (Ring == null)
        {
            Debug.LogError("❌ Ring reference is NULL");
            return;
        }
        bool state = !Ring.activeSelf;
        Ring.SetActive(state);
        Debug.Log("🔁 Toggle Ring -> " + state);
    }

    public void ToggleNecklace()
    {
        if (Necklace == null)
        {
            Debug.LogError("❌ Necklace reference is NULL");
            return;
        }
        bool state = !Necklace.activeSelf;
        Necklace.SetActive(state);
        Debug.Log("🔁 Toggle Necklace -> " + state);
    }

    // Used by OutfitManager presets and load
    public void SetAccessories(bool bangle, bool ring, bool necklace)
    {
        if (Bangle != null) Bangle.SetActive(bangle);
        if (Ring != null) Ring.SetActive(ring);
        if (Necklace != null) Necklace.SetActive(necklace);
    }

    // Used by OutfitManager save
    public bool IsBangleOn()   { return Bangle != null && Bangle.activeSelf; }
    public bool IsRingOn()     { return Ring != null && Ring.activeSelf; }
    public bool IsNecklaceOn() { return Necklace != null && Necklace.activeSelf; }
}

