using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModeSelector : MonoBehaviour
{
    public bool setManual; // Tích vào ô này nếu là nút Đen, bỏ tích nếu là nút Vàng

    void OnMouseDown()
    {
        if (PLCConnection.Instance == null || PLCConnection.isSimulationMode)
        {
            Debug.LogWarning("Vui lòng gạt Switch sang chế độ PLC trước khi chọn Auto/Manual!");
            return;
        }

        if (setManual)
            PLCConnection.Instance.SetManualMode();
        else
            PLCConnection.Instance.SetAutoMode();

        // Thêm hiệu ứng nhấn nút (lún xuống nhẹ)
        StartCoroutine(ButtonVisualEffect());
    }

    System.Collections.IEnumerator ButtonVisualEffect()
    {
        transform.localPosition -= new Vector3(0, 2f, 0); // Nhấn xuống
        yield return new WaitForSeconds(0.1f);
        transform.localPosition += new Vector3(0, 2f, 0); // Nảy lên
    }
}