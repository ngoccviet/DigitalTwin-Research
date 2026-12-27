using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class ManualButton : MonoBehaviour
{
    // Loại nút: A (Chạy), B (Gạt 1), C (Gạt 2)
    public string buttonType = "A";
    // khai báo biến đảo trạng thái nút A
    private static bool isButtonALatched = false;
    void OnMouseDown()
    {
        if (PLCConnection.isSimulationMode || !PLCConnection.isManualMode) return;

        // Hiệu ứng lún nút
        StartCoroutine(ButtonPushEffect());

        if (buttonType == "A")
        {
            // biến cờ để đảo trạng thái động cơ 
            isButtonALatched = !isButtonALatched;
            SystemControl.isSystemRunning = isButtonALatched;
            // Gửi tín hiệu xung về PLC báo có tác động vào nút A
            PLCConnection.Instance.WriteTag("M3.6", isButtonALatched);
            string status = isButtonALatched ? "ON" : "OFF";
            UnityEngine.Debug.Log($"Unity Manual: Nút A (M3.6) chuyển sang {status}");
        }
        else if (buttonType == "B")
        {
            GameObject.Find("taygat1")?.GetComponent<TayGatController>().Gat();
            PLCConnection.Instance.WriteTag("M3.7", true);
            Invoke("ResetPulseB", 0.5f);
            UnityEngine.Debug.Log("Unity Manual: Kích hoạt Tay gạt 1 qua PLC (M3.7)");
        }
        else if (buttonType == "C")
        {
            GameObject.Find("taygat2")?.GetComponent<TayGatController>().Gat();
            PLCConnection.Instance.WriteTag("M4.0", true);
            Invoke("ResetPulseC", 0.5f);
            UnityEngine.Debug.Log("Unity Manual: Kích hoạt Tay gạt 2 qua PLC (M4.0)");
        }
    }
    public static void ResetLatch()
    {
        isButtonALatched = false;
    }
    void ResetPulseB() => PLCConnection.Instance.WriteTag("M3.7", false);
    void ResetPulseC() => PLCConnection.Instance.WriteTag("M4.0", false);

    IEnumerator ButtonPushEffect()
    {
        transform.localPosition -= transform.up * 2f;
        yield return new WaitForSeconds(0.1f);
        transform.localPosition += transform.up * 2f;
    }
}