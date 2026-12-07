using UnityEngine;
using UnityEngine.VFX;

public class SparkleTrigger : MonoBehaviour
{
    public VisualEffect vfx;

    public void Play()
    {
        if (vfx != null) vfx.SendEvent("OnPlay");
    }
}