using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamControl : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float lookSpeed = 2f;
    private float pitch = 0f; // 上下旋转角度
    private float yaw = 0f;   // 左右旋转角度
    private bool viewLocked = true;

    void Start()
    {
        LockView(true);
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    void Update()
    {
        // 切换锁定状态
        if (Input.GetKeyDown(KeyCode.Space))
        {
            viewLocked = !viewLocked;
            LockView(viewLocked);
        }

        if (viewLocked)
        {
            // 鼠标控制视角
            float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;
            yaw += mouseX;
            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, -90f, 90f);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        // 键盘控制移动
        float h = Input.GetAxis("Horizontal"); // A/D
        float v = Input.GetAxis("Vertical");   // W/S
        float up = 0f;
        if (Input.GetKey(KeyCode.E)) up += 1f;
        if (Input.GetKey(KeyCode.Q)) up -= 1f;

        Vector3 move = (transform.right * h + transform.forward * v + transform.up * up).normalized;
        transform.position += move * moveSpeed * Time.deltaTime;
    }

    void LockView(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}