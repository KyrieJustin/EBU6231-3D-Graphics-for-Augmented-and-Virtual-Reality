using UnityEngine;

public class SimpleController : MonoBehaviour
{
    public float speed = 10.0f;       // 移动速度
    public float mouseSensitivity = 2.0f; // 鼠标灵敏度
    private float verticalRotation = 0;

    // 自动寻找相机，防止报错
    private Transform cameraTransform;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        // 自动找到子物体里的相机
        Camera cam = GetComponentInChildren<Camera>();
        if (cam != null) cameraTransform = cam.transform;
    }

    void Update()
    {
        // 1. 鼠标旋转视角
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0, mouseX, 0);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
        }

        // 2. 键盘移动 (WASD)
        float x = Input.GetAxis("Horizontal"); // A, D
        float z = Input.GetAxis("Vertical");   // W, S

        // 3. [新增] 垂直升降 (Q/E)
        float y = 0;
        if (Input.GetKey(KeyCode.E)) y = 1; // 按 E 上升
        if (Input.GetKey(KeyCode.Q)) y = -1; // 按 Q 下降

        // 4. 合成移动向量
        // transform.right = 左右, transform.up = 上下, transform.forward = 前后
        Vector3 move = transform.right * x + transform.up * y + transform.forward * z;

        // 应用移动
        transform.position += move * speed * Time.deltaTime;

        // 按 ESC 解锁鼠标
        if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
    }
}