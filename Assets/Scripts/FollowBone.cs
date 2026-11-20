using UnityEngine;

public class FollowBone : MonoBehaviour
{
    [Tooltip("把模特的Animator拖进来")]
    public Animator charAnimator;
    [Tooltip("选择要跟随的骨骼")]
    public HumanBodyBones boneType;

    private Transform targetBone;

    void Start()
    {
        if (charAnimator != null)
        {
            targetBone = charAnimator.GetBoneTransform(boneType);
        }
    }

    void LateUpdate()
    {
        if (targetBone != null)
        {
            transform.position = targetBone.position;
            transform.rotation = targetBone.rotation;
        }
    }
}