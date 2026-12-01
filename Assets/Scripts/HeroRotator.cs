using UnityEngine;

public class HeroRotator : MonoBehaviour
{
    public float speed = 30f; // degrees per second

    void Update()
    {
        transform.Rotate(0f, speed * Time.deltaTime, 0f, Space.World);
    }
}
