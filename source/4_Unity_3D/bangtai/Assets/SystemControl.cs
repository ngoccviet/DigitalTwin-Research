using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SystemControl : MonoBehaviour
{
    // Biến tĩnh để các Script khác (như ProductMove) có thể kiểm tra trạng thái
    public static bool isSystemRunning = false;

    // Hàm này sẽ được gọi khi nhấn nút Start (thông qua ButtonInteraction)
    public void StartSystem()
    {
        if (PLCConnection.isSimulationMode)
        {
            // CHẾ ĐỘ MÔ PHỎNG: Tự kích hoạt chạy ngay trong Unity
            isSystemRunning = true;
            Debug.Log("Mô phỏng: Hệ thống BẮT ĐẦU chạy.");
        }
        else
        {
            // CHẾ ĐỘ PLC: Gửi lệnh xuống PLC, không tự bật isSystemRunning ở đây
            // isSystemRunning sẽ được cập nhật trong Update() của PLCConnection khi đọc M0.2
            if (PLCConnection.Instance != null)
            {
                PLCConnection.Instance.SendStartSignal();
                Debug.Log("Đã gửi lệnh START (M1.0) xuống PLC.");
            }
        }
    }

    // Hàm này sẽ được gọi khi nhấn nút Stop
    public void StopSystem()
    {
        if (PLCConnection.isSimulationMode)
        {
            // CHẾ ĐỘ MÔ PHỎNG: Tự dừng ngay trong Unity
            isSystemRunning = false;
            Debug.Log("Mô phỏng: Hệ thống TẠM DỪNG.");
            ManualButton.ResetLatch();            // Đưa biến cờ nút A về false
        }
        else
        {
            // CHẾ ĐỘ PLC: Gửi lệnh dừng xuống PLC
            if (PLCConnection.Instance != null)
            {
                PLCConnection.Instance.SendStopSignal();
                Debug.Log("Đã gửi lệnh STOP (M1.1) xuống PLC.");
            }
        }
    }
}