using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ButtonInteraction : MonoBehaviour
{
    public UnityEvent OnButtonClicked;

    // Khi click chuột vào nút nhấn 3D
    private void OnMouseDown()
    {
        OnButtonClicked.Invoke();
        // Hiệu ứng lún nút xuống (tùy chọn)
        transform.localPosition += new Vector3(0, -0.01f, 0);
    }

    private void OnMouseUp()
    {
        // Nhả nút lên
        transform.localPosition -= new Vector3(0, -0.01f, 0);
    }
}