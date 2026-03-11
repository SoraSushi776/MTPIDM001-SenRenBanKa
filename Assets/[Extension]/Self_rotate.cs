using UnityEngine;

//gemini 3.0 flash
public class Self_rotate : MonoBehaviour
{
    [Header("旋转开关")]
    public bool rotateX = false;
    public bool rotateY = true;
    public bool rotateZ = false;

    [Header("旋转速度 (度/秒)")]
    public float speedX = 50f;
    public float speedY = 50f;
    public float speedZ = 50f;

    [Header("坐标系选择")]
    public Space relativeTo = Space.Self;

    void Update()
    {
        // 1. 初始化每一帧的旋转增量
        float xRotation = rotateX ? speedX * Time.deltaTime : 0f;
        float yRotation = rotateY ? speedY * Time.deltaTime : 0f;
        float zRotation = rotateZ ? speedZ * Time.deltaTime : 0f;

        // 2. 使用 transform.Rotate 执行旋转
        // 参数顺序为 (x, y, z, 相对空间)
        transform.Rotate(xRotation, yRotation, zRotation, relativeTo);
    }
}