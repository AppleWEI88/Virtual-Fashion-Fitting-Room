using UnityEngine;

public class AccessoryToggle : MonoBehaviour
{
    public GameObject necklace;
    public GameObject bangle;
    public GameObject ring;

    public void ToggleNecklace()
    {
        if (necklace != null) necklace.SetActive(!necklace.activeSelf);
    }

    public void ToggleBangle()
    {
        if (bangle != null) bangle.SetActive(!bangle.activeSelf);
    }

    public void ToggleRing()
    {
        if (ring != null) ring.SetActive(!ring.activeSelf);
    }
}