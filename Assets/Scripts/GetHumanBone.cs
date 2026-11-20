using UnityEngine;

public class GetHumanBone : MonoBehaviour
{
    [Header("Bones")]
    public Transform rightWrist;
    public Transform rightMiddleFinger;
    public Transform neck;

    [Header("Accessories")]
    public Transform bangle;
    public Transform ring;
    public Transform necklace;

    private Vector3 bangleOffsetPos;
    private Quaternion bangleOffsetRot;

    private Vector3 ringOffsetPos;
    private Quaternion ringOffsetRot;

    private Vector3 necklaceOffsetPos;
    private Quaternion necklaceOffsetRot;

    void Start()
    {
        Animator anim = GetComponent<Animator>();
        if (anim == null) return;

        rightWrist = anim.GetBoneTransform(HumanBodyBones.RightHand);
        rightMiddleFinger = anim.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
        neck = anim.GetBoneTransform(HumanBodyBones.Neck);

        if (bangle != null && rightWrist != null)
        {
            bangle.SetParent(rightWrist, true);
            bangleOffsetPos = bangle.localPosition;
            bangleOffsetRot = bangle.localRotation;
            bangle.localPosition = bangleOffsetPos;
            bangle.localRotation = bangleOffsetRot;
        }

        if (ring != null && rightMiddleFinger != null)
        {
            ring.SetParent(rightMiddleFinger, true);
            ringOffsetPos = ring.localPosition;
            ringOffsetRot = ring.localRotation;
            ring.localPosition = ringOffsetPos;
            ring.localRotation = ringOffsetRot;
        }

        if (necklace != null && neck != null)
        {
            necklace.SetParent(neck, true);
            necklaceOffsetPos = necklace.localPosition;
            necklaceOffsetRot = necklace.localRotation;
            necklace.localPosition = necklaceOffsetPos;
            necklace.localRotation = necklaceOffsetRot;
        }
    }
}