using UnityEngine;

public class HeroRotator : MonoBehaviour
{
    public float speed = 30f; // degrees per second
    Vector3 center;

    void Start()
    {
        // The FBX pivot is not at the ring's centre, so rotate around the
        // centre of the combined renderer bounds instead.
        var renderers = GetComponentsInChildren<Renderer>();
        Bounds b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        center = b.center;
    }

    void Update()
    {
        transform.RotateAround(center, Vector3.up, speed * Time.deltaTime);
    }
}
