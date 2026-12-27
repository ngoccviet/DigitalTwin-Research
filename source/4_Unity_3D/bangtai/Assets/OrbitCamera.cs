using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    public Transform target; // Kéo vật thể trung tâm hệ thống vào đây (ví dụ cái băng tải)
    public float distance = 10.0f; // Khoảng cách ban đầu
    public float xSpeed = 100.0f;
    public float ySpeed = 100.0f;
    public float panSpeed = 60f; // Tốc độ di chuyển khung hình

    public float yMinLimit = -20f; // Giới hạn góc nhìn xuống (không cho nhìn dưới đất)
    public float yMaxLimit = 80f;

    public float distanceMin = -2000f; // Khoảng cách gần nhất (Zoom in)
    public float distanceMax = 2000f; // Khoảng cách xa nhất (Zoom out)

    private float x = 0.0f;
    private float y = 0.0f;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;

        // Đảm bảo Rigidbody của Camera không gây xung đột vật lý
        //Rigidbody rb = GetComponent<Rigidbody>();
        //if (rb != null) rb.freezeRotation = true;
    }

    void LateUpdate()
    {
        if (target)
        {
            // Nhấn giữ chuột phải để xoay Camera quanh hệ thống
            if (Input.GetMouseButton(1))
            {
                x += Input.GetAxis("Mouse X") * xSpeed * 0.02f;
                y -= Input.GetAxis("Mouse Y") * ySpeed * 0.02f;
                y = ClampAngle(y, yMinLimit, yMaxLimit);
            }
            if (Input.GetMouseButton(2))
            {
                // Tính toán hướng di chuyển dựa trên góc quay hiện tại của Camera
                float moveX = Input.GetAxis("Mouse X") * panSpeed;
                float moveY = Input.GetAxis("Mouse Y") * panSpeed;

                // Di chuyển vị trí của Target (điểm trung tâm) theo hướng nhìn của Camera
                target.Translate(-transform.right * moveX, Space.World);
                target.Translate(-transform.up * moveY, Space.World);
            }
            // 🔥 TĂNG TỐC ĐỘ ZOOM TẠI ĐÂY
            // Thay vì nhân 5, mình nhân 15 hoặc 20 để zoom cực nhanh
            float scrollInput = Input.GetAxis("Mouse ScrollWheel");
            if (scrollInput != 0)
            {
                distance = Mathf.Clamp(distance - scrollInput * 1000f, distanceMin, distanceMax);
            }

            Quaternion rotation = Quaternion.Euler(y, x, 0);

            // 🔥 LÀM MƯỢT ZOOM (Optional)
            // Nếu muốn zoom nhanh nhưng không bị khựng, bạn có thể dùng Lerp
            // distance = Mathf.Lerp(distance, targetDistance, Time.deltaTime * 10f);

            Vector3 negDistance = new Vector3(0.0f, 0.0f, -distance);
            Vector3 position = rotation * negDistance + target.position;

            transform.rotation = rotation;
            transform.position = position;
        }
    }

    public static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360F) angle += 360F;
        if (angle > 360F) angle -= 360F;
        return Mathf.Clamp(angle, min, max);
    }
}