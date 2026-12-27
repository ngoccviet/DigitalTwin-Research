using UnityEngine;
using System;
using System.Collections;

public class ProductMove : MonoBehaviour
{
    public float speed = 200f;
    private const float pushSideSpeed = 400f; // Tốc độ đẩy ngang sang Z
    public float downForce = 15f;      // Lực kéo xuống thêm để rơi nhanh hơn chút
    private Rigidbody rb;
    private bool isOnConveyor = false;
    private bool isFallingZ = false;// Rơi ngang (chạm EndZone1, 2)
    private bool isFallingX = false;     // Rơi thẳng (chạm EndZone)
    private bool isSortedOut = false; // Khi đã chạm tay gạt, biến này sẽ thành true mãi mãi cho đến khi bị Destroy
    public static Action OnProductDestroy; // event
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        // ban đầu cho rơi tự nhiên
        rb.constraints = RigidbodyConstraints.None;
    }

    void FixedUpdate()
    {
        bool motorCommand = SystemControl.isSystemRunning;
        // 2. KIỂM TRA VẬT CẢN (Sensor)
        //bool pathIsClear = true;
        // LOGIC MANUAL: Nếu đang ở Manual và vật chạm Sensor (M1.3 hoặc M1.4), cưỡng bức dừng
        if (!PLCConnection.isSimulationMode && PLCConnection.isManualMode)
        {
            if (PLCConnection.sensor1AtPosition || PLCConnection.sensor2AtPosition)
            {
                motorCommand = false; // Dừng băng tải để đợi lệnh gạt tay
            }
        }
        // 3. LOGIC QUYẾT ĐỊNH: Chỉ chạy khi CÓ LỆNH và ĐƯỜNG TRỐNG
        
        // 2. XỬ LÝ DỪNG HỆ THỐNG
        if (!motorCommand)
        {
            //rb.velocity = new Vector3(0, rb.velocity.y, 0); // Giữ lại vận tốc rơi (y) nhưng dừng tiến (x,z)
            rb.velocity = new Vector3(0, rb.velocity.y, 0);
            return;
        }
        if (isOnConveyor)
        {
            if (isSortedOut)
            {
                // Kiểm tra xem đã chạm vào vùng rơi (EndZone1) chưa
                if (isFallingZ)
                {
                    // 🔥 ĐÃ CHẠM EndZone1: Ép trục Y cực mạnh để rơi nhanh xuống máng
                    float fastDownForce = -700f;
                    rb.velocity = new Vector3(0, fastDownForce * Time.fixedDeltaTime * 10f, pushSideSpeed * Time.fixedDeltaTime * 20f);
                }
                else
                {
                    // 🔥 CHƯA CHẠM EndZone1 (Đang trượt ngang trên băng tải): 
                    // Không ép Y (để rb.velocity.y tự nhiên hoặc -1f) để tránh ma sát gây khựng
                    rb.velocity = new Vector3(0, -1f, pushSideSpeed * Time.fixedDeltaTime * 10f);
                }
            }
            else
            {
                // Đi thẳng bình thường trên băng tải (X)
                float smoothX = Mathf.Lerp(rb.velocity.x, speed, 0.1f);
                if (isFallingX)
                {
                    // Khi chạm EndZone cuối: Ghì Y xuống nhưng vẫn giữ X để trượt ra ngoài
                    float endDownForce = -700f;
                    rb.velocity = new Vector3(pushSideSpeed * Time.fixedDeltaTime * 20f, endDownForce * Time.fixedDeltaTime * 10f, 0);
                }
                else
                {
                    // Chạy bình thường trên băng tải
                    rb.velocity = new Vector3(smoothX, rb.velocity.y, rb.velocity.z);
                }
            }
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
       
        if (collision.gameObject.CompareTag("Conveyor"))
        {
            // 🔥 khóa xoay để không bị văng
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            rb.velocity = new Vector3(0, -1000f, 0);
            StartCoroutine(DelayMove());
        }
        // 🔥 Phát hiện chạm vào tay gạt (Dựa vào tên Object hoặc bạn có thể dùng Tag "TayGat")
        if (collision.gameObject.name.Contains("taygat"))
        {
            isSortedOut = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EndZone"))
        {
            isFallingX = true;
            Debug.Log("Kích hoạt ghì Y hướng thẳng (X)");
        }
        if ( other.CompareTag("EndZone1") || other.CompareTag("EndZone2"))
        {
            isFallingZ = true;
            //Debug.Log("Kích hoạt ghì Y hướng ngang (Z)");

        }
        if (other.CompareTag("DestroyZone")|| other.CompareTag("DestroyZone1")|| other.CompareTag("DestroyZone2"))
        {
            OnProductDestroy?.Invoke(); // spawn mới
            Destroy(gameObject); // 💥 biến mất khi rơi xuống
        }
    }

    IEnumerator DelayMove()
    {
        yield return new WaitForSeconds(0.001f);
        isOnConveyor = true;
    }
}