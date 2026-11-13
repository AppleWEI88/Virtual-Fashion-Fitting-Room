using UnityEngine;

public class DeleteRing : MonoBehaviour
{
    void Start()
    {
        // 在场景里寻找所有名字里带有 "ring" 或者 "scene" 的物体
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            string lowerName = obj.name.ToLower();
            if (lowerName.Contains("ring") || lowerName.Contains("cylinder") || lowerName.Contains("jewelry"))
            {
                Debug.Log("找到可疑物体并删除: " + obj.name);
                Destroy(obj); // 直接销毁
            }
        }
    }
}
