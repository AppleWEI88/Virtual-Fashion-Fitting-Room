using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonFeedback : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.08f;
    public float pressScale = 0.94f;
    public float speed = 12f;

    Vector3 baseScale;
    float target = 1f;
    bool hovering;

    void Awake() { baseScale = transform.localScale; }

    void OnEnable()
    {
        transform.localScale = baseScale;
        target = 1f;
        hovering = false;
    }

    void Update()
    {
        float current = transform.localScale.x / baseScale.x;
        float s = Mathf.Lerp(current, target, speed * Time.unscaledDeltaTime);
        transform.localScale = baseScale * s;
    }

    public void OnPointerEnter(PointerEventData e) { hovering = true; target = hoverScale; }
    public void OnPointerExit(PointerEventData e) { hovering = false; target = 1f; }
    public void OnPointerDown(PointerEventData e) { target = pressScale; }
    public void OnPointerUp(PointerEventData e) { target = hovering ? hoverScale : 1f; }
}

