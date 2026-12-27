using UnityEngine;
using System.Collections;

public class TayGatController : MonoBehaviour
{
    public float startAngle = 90f;
    public float endAngle = 180f;
    public float speed = 300f; // Tăng tốc độ để gạt nhanh hơn
    public float holdTime = 0.15f;     // Thời gian giữ tay gạt ở vị trí 180 độ

    private bool isRunningSimulation = false;

    void Start()
    {
        // Khởi tạo góc mặc định Y=90, Z=90 như ảnh bạn gửi
        transform.localRotation = Quaternion.Euler(0, 90, startAngle);
    }
    void Update()
    {
        // CHẾ ĐỘ PLC (AUTO)
        if (!PLCConnection.isSimulationMode || PLCConnection.isManualMode)
            //if (!PLCConnection.isSimulationMode && !PLCConnection.isManualMode)
        {
            // Lấy tín hiệu trực tiếp từ PLC (M2.2 hoặc M2.3)
            bool plcSignal = gameObject.name.Contains("1") ?
                             PLCConnection.sensor1FromPLC : PLCConnection.sensor2FromPLC;

            float targetAngle = plcSignal ? endAngle : startAngle;

            // Xoay mượt mà tới vị trí mục tiêu mà không dùng Coroutine/Delay
            float currentZ = transform.localRotation.eulerAngles.z;
            float newZ = Mathf.MoveTowardsAngle(currentZ, targetAngle, speed * Time.deltaTime * 100f);

            transform.localRotation = Quaternion.Euler(0, 90, newZ);
        }
    }
    public void Gat()
    {
        //if (!isRunning && gameObject.activeInHierarchy)
        //{
        //    StartCoroutine(GatRoutine());
        //}
        //if (PLCConnection.isSimulationMode || PLCConnection.isManualMode)
        if (PLCConnection.isSimulationMode )
        {
            if (!isRunningSimulation && gameObject.activeInHierarchy)
            {
                StartCoroutine(GatRoutineSimulation());
            }
        }
    }

    IEnumerator GatRoutineSimulation()
    {
        //isRunning = true;
        isRunningSimulation = true;
        float t = 0;

        // Xoay ra ngang
        while (t < 1)
        {
            t += Time.deltaTime * (speed / 100f);
            float z = Mathf.Lerp(startAngle, endAngle, t);
            transform.localRotation = Quaternion.Euler(0, 90, z);
            yield return null;
        }

        yield return new WaitForSeconds(holdTime); // Đợi một chút

        t = 0;
        // Xoay về vị trí cũ
        while (t < 1)
        {
            t += Time.deltaTime * (speed / 100f);
            float z = Mathf.Lerp(endAngle, startAngle, t);
            transform.localRotation = Quaternion.Euler(0, 90, z);
            yield return null;
        }

        
        //if (!PLCConnection.isSimulationMode && PLCConnection.isManualMode)
        //{
        //    string doneTag = gameObject.name.Contains("1") ? "M3.7" : "M4.0";
        //    PLCConnection.Instance.WriteTag(doneTag, false);
        //}
        //isRunning = false;
        isRunningSimulation = false;
    }
}