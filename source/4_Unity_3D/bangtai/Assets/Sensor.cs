using UnityEngine;
using System;
using System.Collections;
public class SensorTrigger : MonoBehaviour
{
    public TayGatController taygat;
    void Start()
    {
        // Tự động tìm tay gạt nếu quên chưa kéo vào Inspector
        if (taygat == null)
        {
            // Tìm object tên taygat1 trong Scene
            //GameObject obj = GameObject.Find("taygat1");
            //if (obj != null) taygat = obj.GetComponent<TayGatController>();
            if (gameObject.name.Contains("1"))
                taygat = GameObject.Find("taygat1")?.GetComponent<TayGatController>();
            else if (gameObject.name.Contains("2"))
                taygat = GameObject.Find("taygat2")?.GetComponent<TayGatController>();
        }
    }
    void Update()
    {
        // CHẾ ĐỘ PLC: Kiểm tra biến đọc từ PLC về để ra lệnh gạt
        if (!PLCConnection.isSimulationMode)
        {
            if (!PLCConnection.isManualMode)
            {
                bool plcSignal = gameObject.name.Contains("1") ?
                                 PLCConnection.sensor1FromPLC : PLCConnection.sensor2FromPLC;

                if (plcSignal && taygat != null)
                {
                    taygat.Gat();
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Product"))
        {
            if (PLCConnection.isSimulationMode)
            {
                // CHẾ ĐỘ MÔ PHỎNG: Chạm vào là tự động gạt (Dựa trên chiều cao vật lý)
                if (taygat != null)
                {
                    taygat.Gat();
                    Debug.Log(gameObject.name + " (Mô phỏng) đã gạt: " + other.name);
                }
            }
        }

    }

}