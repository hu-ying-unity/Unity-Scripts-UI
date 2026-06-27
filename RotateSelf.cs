using UnityEngine;

public class RotateSelf : MonoBehaviour
{
    public float speed = 30f; // 旋转速度（度/秒）

    void Update()
    {
        // 绕 Y 轴匀速旋转
        transform.Rotate(Vector3.up, speed * Time.deltaTime);
    }
}