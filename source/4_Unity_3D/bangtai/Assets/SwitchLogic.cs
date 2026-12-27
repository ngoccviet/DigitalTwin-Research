using S7.Net;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class SwitchLogic : MonoBehaviour
{
    private bool isPLCMode = false; // Mặc định ban đầu = false (Chế độ mô phỏng)

    // Góc xoay (Bạn có thể điều chỉnh lại số này cho khớp với mô hình của bạn)
    private Vector3 rotationLeft = new Vector3(0, 0, -90);   // Chế độ Mô phỏng
    private Vector3 rotationRight = new Vector3(0, 0, 90); // Chế độ PLC

    void OnMouseDown()
    {
        // 1. Đảo trạng thái
        isPLCMode = !isPLCMode;

        // 2. Xoay cần gạt ngay lập tức sang góc tương ứng
        if (isPLCMode)
        {
            // Nếu là chế độ PLC, gạt sang góc 90
            transform.localEulerAngles = rotationRight;
        }
        else
        {
            // Nếu là chế độ mô phỏng, quay về góc -90
            transform.localEulerAngles = rotationLeft;
        }

        // 3. Cập nhật biến chế độ vào PLCConnection
        // Chúng ta sẽ tạo biến 'isSimulationMode' trong PLCConnection ở bước sau
        PLCConnection.isSimulationMode = !isPLCMode;
        SystemControl.isSystemRunning = false; // Tắt băng tải khi chuyển chế độ
        //if (!isPLCMode) // Nếu gạt về Mô phỏng
        //{
        //    PLCConnection.isManualMode = false; // Reset về mặc định
        //}

        //// 4. Gửi tín hiệu báo cho PLC biết Unity đang ở chế độ nào (M0.7)
        //if (PLCConnection.Instance != null)
        //{
        //    //PLCConnection.Instance.WriteTag("M100.0", !isPLCMode);
        //    Debug.Log("<color=green>Switch: Đã chuyển sang chế độ PLC thật.</color>");
        //}
        if (PLCConnection.Instance != null)
        {
            // Xóa toàn bộ vật thể Cube cũ đang có trên băng tải
            PLCConnection.Instance.ClearAllProducts();
            PLCConnection.Instance.WriteTag("M3.6", false);
            // 5. Xử lý riêng cho từng chế độ
            if (!isPLCMode) // Nếu gạt về chế độ MÔ PHỎNG
            {
                PLCConnection.isManualMode = false; // Reset Manual về mặc định

                // Tự động tạo một vật thể mới để "mồi" cho chu trình mô phỏng
                if (Spawner.Instance != null)
                {
                    Spawner.Instance.SpawnProduct();
                    UnityEngine.Debug.Log("<color=cyan>Switch: Đã xóa vật cũ và tạo vật mồi cho Simulation.</color>");
                }
            }
          
        }

        UnityEngine.Debug.Log("Chế độ hiện tại: " + (isPLCMode ? "KẾT NỐI PLC THẬT" : "MÔ PHỎNG"));
    }
}
