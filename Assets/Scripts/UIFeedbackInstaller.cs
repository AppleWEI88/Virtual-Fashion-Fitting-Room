using UnityEngine;
using UnityEngine.UI;

public class UIFeedbackInstaller : MonoBehaviour
{
    void Start()
    {
        foreach (var sel in GetComponentsInChildren<Selectable>(true))
        {
            if (sel.GetComponent<ButtonFeedback>() == null)
                sel.gameObject.AddComponent<ButtonFeedback>();
        }
    }
}

