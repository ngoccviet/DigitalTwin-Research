# Digital Twin cho dây chuyền sản xuất mini

Đề tài nghiên cứu khoa học sinh viên năm học 2025–2026 của Trường Đại học Giao thông Vận tải, Phân hiệu tại TP. Hồ Chí Minh. Hệ thống mô phỏng dây chuyền phân loại sản phẩm mini, tích hợp PLC Siemens S7-1200 và IoT.

## Thành phần

- `reports/` — Báo cáo Word, PDF và slide EUREKA 2026. Mã số sinh viên đã được che trong bản chia sẻ.
- `source/1_DataBase/` — Script tạo cơ sở dữ liệu SQL Server.
- `source/2_CSharp_Gateway/` — Gateway C# kết nối PLC và cung cấp API.
- `source/3_Python_ML/` — Dịch vụ Flask và các chức năng học máy.
- `source/4_Unity_3D/` — Dự án Unity 3D mô phỏng dây chuyền.
- `source/5_React_web/` — Giao diện giám sát React và Vite.

## Cài đặt và chạy

1. Cài SQL Server và chạy `source/1_DataBase/setup.sql` bằng SQL Server Management Studio.
2. Mở solution C# trong thư mục Gateway. Cấu hình kết nối SQL Server, địa chỉ PLC và cổng API phù hợp với máy.
3. Trong thư mục Python, tạo môi trường ảo rồi cài `pip install -r requirements.txt`. Chạy `python model_ai.py`. Cần ODBC Driver 17 for SQL Server.
4. Mở thư mục `source/4_Unity_3D/bangtai` bằng Unity Hub. Kiểm tra cấu hình kết nối PLC trước khi chạy scene.
5. Trong `source/5_React_web`, chạy `npm ci` rồi `npm run dev`. Mở địa chỉ Vite hiển thị và kiểm tra URL API nếu cần.

Các thành phần cần được cấu hình theo mạng và môi trường triển khai. Xem báo cáo trong `reports/` để biết kiến trúc, phương pháp và kết quả nghiên cứu. Chỉ kết nối PLC khi đã kiểm tra điều kiện vận hành an toàn.
