using S7.Net;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class PLCConnection : MonoBehaviour
{
    public static bool isSimulationMode = true;
    public static PLCConnection Instance;
    private Plc plc;
    public string ipAddress = "192.168.0.1";
    // Biến lưu lệnh gạt từ PLC (Dùng cho chế độ Auto)
    public static bool sensor1FromPLC = false;
    public static bool sensor2FromPLC = false;
    // Biến lưu trạng thái vật đang ở Sensor (Dùng để dừng băng tải Manual)
    public static bool sensor1AtPosition = false; // M1.3
    public static bool sensor2AtPosition = false; // M1.4

    public static bool isManualMode = false; // Mặc định là Auto (false) cho chế độ auto với manu
    private bool isConnecting = false; // Biến kiểm tra để không gọi Connect nhiều lần cùng lúc tránh trường hợp đơ máy do kết nối không thành công
    void Awake() { Instance = this; }

    void Update()
    {
        // KIỂM TRA: Nếu đang ở chế độ PLC (isSimulationMode == false)
        if (!isSimulationMode)
        {
            // 1. Nếu chưa có kết nối hoặc đã bị mất kết nối, tiến hành kết nối mới
            if ((plc == null || !plc.IsConnected)&& !isConnecting)
            {
                ConnectPLC();
            }

            //// 2. Nếu đã kết nối thành công, mới bắt đầu đọc dữ liệu
            if (plc != null && plc.IsConnected)
            {
                ReadPLCData();
            }

        }
        else
        {
            // NẾU QUAY LẠI CHẾ ĐỘ MÔ PHỎNG: Ngắt kết nối để giải phóng tài nguyên (Tùy chọn)
            if (plc != null && plc.IsConnected)
            {
                plc.Close();
                ResetAllSignals();
                UnityEngine.Debug.Log("Đã ngắt kết nối PLC để về chế độ Mô phỏng.");
            }
        }
    }
    
    void ReadPLCData()
    {
        try
        {
            isManualMode = (bool)plc.Read("M0.2");
            if (!isManualMode)
            {
                SystemControl.isSystemRunning = (bool)plc.Read("M2.0");
                sensor1FromPLC = (bool)plc.Read("M2.2");
                sensor2FromPLC = (bool)plc.Read("M2.3");
            }

            if ((bool)plc.Read("M2.1"))
            {
                Spawner.Instance.SpawnFromPLC();
            }
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogWarning("Lỗi đọc dữ liệu: " + e.Message);
        }
    }
    // hàm xáo vật thể khi chuyển các chế độ 
    public void ClearAllProducts()
    {
        // Tìm tất cả vật thể có Tag "Product"
        GameObject[] products = GameObject.FindGameObjectsWithTag("Product");

        foreach (GameObject product in products)
        {
            // Kích hoạt event trước khi xóa nếu cần báo cho Spawner
            // ProductMove.OnProductDestroy?.Invoke(); 

            Destroy(product);
        }

        UnityEngine.Debug.Log("<color=red>Hệ thống: Đã dọn dẹp sạch vật thể trên băng tải.</color>");
    }
    // Reset các biến tĩnh khi ngắt kết nối để tránh kẹt lệnh
    void ResetAllSignals()
    {
        sensor1FromPLC = false;
        sensor2FromPLC = false;
        sensor1AtPosition = false;
        sensor2AtPosition = false;
        isManualMode = false;
    }

    void ConnectPLC()
    {
        try
        {
            plc = new Plc(CpuType.S71200, ipAddress, 0, 1);
            plc.Open();
            if (plc.IsConnected) UnityEngine.Debug.Log("<color=green>Kết nối PLC thật thành công!</color>");
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError("Kết nối thất bại: " + e.Message);
        }
    }

    // Gửi tín hiệu Start (Chỉ chạy khi không ở chế độ mô phỏng)
    public void SendStartSignal()
    {
        if (!isSimulationMode && plc != null && plc.IsConnected)
        {
            WriteTag("M1.0", true);
            StartCoroutine(ResetSignal("M1.0", 0.5f));
            UnityEngine.Debug.Log("Unity: Gửi START (M1.0)");
        }
    }
    public void SendStopSignal()
    {
        if (!isSimulationMode && plc != null && plc.IsConnected)
        {
            WriteTag("M1.1", true);
            StartCoroutine(ResetSignal("M1.1", 0.5f));
            UnityEngine.Debug.Log("Unity: Gửi STOP (M1.1)");
        }
    }
    

    // cài đặt auto và manu
    public void SetAutoMode()
    {
        if (!isSimulationMode)
        {
            ClearAllProducts(); // Xóa sạch vật cũ
            isManualMode = false;
            WriteTag("M1.2", true);
            StartCoroutine(ResetSignal("M1.2", 0.5f));
            UnityEngine.Debug.Log("<color=green>Chế độ: AUTO (M1.2=0)</color>");
        }
    }

    public void SetManualMode()
    {
        if (!isSimulationMode)
        {
            ClearAllProducts(); // Xóa sạch vật cũ
            isManualMode = true;
            ManualButton.ResetLatch();            // Đưa biến cờ nút A về false
            WriteTag("M3.6", false);
            WriteTag("M1.3", true);
            StartCoroutine(ResetSignal("M1.3", 0.5f));
            UnityEngine.Debug.Log("<color=yellow>Chế độ: MANUAL (M1.3=1)</color>");
        }
    }

    public void WriteTag(string address, bool value)
        {
            try
            {
                // Kiểm tra kết nối trước khi ghi
                if (plc != null && plc.IsConnected)
                {
                    //plc.Write(address, value);
                    // Đảm bảo địa chỉ truyền vào không có khoảng trắng và đúng định dạng DB1.DBX0.6
                    string formattedAddress = address.Trim().ToUpper();
                    plc.Write(formattedAddress, value);
                }
                else
                {
                    UnityEngine.Debug.LogWarning("Chưa kết nối PLC, không thể Write: " + address);
                }
            }
            catch (System.IndexOutOfRangeException)
            {
                UnityEngine.Debug.LogError("Lỗi Index: Có thể địa chỉ " + address + " không tồn tại trong DB hoặc IP sai.");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("Lỗi Write PLC: " + e.Message);  
            }
        }

    IEnumerator ResetSignal(string address, float delay)
    {
        yield return new WaitForSeconds(delay);
        WriteTag(address, false);
    }
    
    private void OnApplicationQuit() { if (plc != null) plc.Close(); }
}