using UnityEngine;

public class RotateObject : MonoBehaviour
{
    // 设置旋转速度，默认为 50
    public float rotationSpeed = 50f;

    void Update()
    {
        // 使物体绕自身的 Y 轴旋转
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}