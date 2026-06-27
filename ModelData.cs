using UnityEngine;

public class ModelData : MonoBehaviour
{
    [TextArea] public string description = "模型描述";
    [Tooltip("自定义目标缩放（0表示使用全局默认）")]
    public float customTargetScale = 0f;
    [Tooltip("自定义飞到屏幕正中间的距离（0表示使用全局默认）")]
    public float customCenterDistance = 0f;

    [HideInInspector] public Vector3 originalPosition;
    [HideInInspector] public Quaternion originalRotation;
    [HideInInspector] public Vector3 originalScale;

    void Awake()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalScale = transform.localScale;
    }
}