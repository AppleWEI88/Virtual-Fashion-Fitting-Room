using UnityEngine;

public class OutfitManager : MonoBehaviour
{
    public GameObject hatToToggle; 

    public void ToggleHat()
    {
        if (hatToToggle != null)
        {
            bool isActive = hatToToggle.activeSelf;
            hatToToggle.SetActive(!isActive);
        }
    }
}