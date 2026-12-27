using UnityEngine;
using System;
using System.Collections;
public class Spawner : MonoBehaviour
{
    public GameObject productPrefab;
    public static Spawner Instance; // Singleton để gọi từ PLCConnection
    void Awake()
    {
        Instance = this;
    }
    void OnEnable()
    {
        ProductMove.OnProductDestroy += SpawnProduct;
    }

    void OnDisable()
    {
        ProductMove.OnProductDestroy -= SpawnProduct;
    }

    void Start()
    {
        SpawnProduct(); // spawn đầu tiên
    }

    // CHẾ ĐỘ MÔ PHỎNG: Tự động gọi khi vật cũ bị hủy
    public void SpawnProduct()
    {
        // Chỉ tự động Spawn khi đang ở chế độ Mô phỏng
        if (!PLCConnection.isSimulationMode) return;

        CreateProduct(true);
    }

    // CHẾ ĐỘ PLC: Được gọi từ PLCConnection khi M1.0 = true
    public void SpawnFromPLC()
    {
        // Kiểm tra an toàn để không chồng vật thể nếu vật cũ chưa chạy đi
        Collider[] colliders = Physics.OverlapSphere(transform.position, 10f);
        foreach (var c in colliders) if (c.CompareTag("Product")) return;

        CreateProduct(false);
    }

    // Hàm dùng chung để khởi tạo vật thể
    private void CreateProduct(bool isRandom)
    {
        GameObject newProduct = Instantiate(productPrefab, transform.position, Quaternion.identity);
        Renderer ren = newProduct.GetComponent<Renderer>();

        if (isRandom)
        {
            // Logic Random như bạn đã viết
            int randomType = UnityEngine.Random.Range(0, 2);
            switch (randomType)
            {
                case 0:
                    newProduct.transform.localScale = new Vector3(50, 100f, 50);
                    ren.material.color = Color.red;
                    newProduct.name = "Product_High";
                    break;
                case 1:
                    newProduct.transform.localScale = new Vector3(50, 70f, 50);
                    ren.material.color = Color.yellow;
                    newProduct.name = "Product_Medium";
                    break;
                case 2:
                    newProduct.transform.localScale = new Vector3(50, 50f, 50);
                    ren.material.color = Color.white;
                    newProduct.name = "Product_Low";
                    break;
            }
        }
        else
        {
            // CHẾ ĐỘ PLC: Tạo 1 khối cố định (ví dụ khối cao nhất để test gạt)
            newProduct.transform.localScale = new Vector3(50, 100f, 50);
            ren.material.color = Color.blue; // Đổi màu xanh dương để phân biệt là hàng từ PLC
            newProduct.name = "Product_PLC";
        }
    }
}