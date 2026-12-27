using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace IoT_Gateway.Services
{
    public class PlcWorkerService : BackgroundService
    {
        private readonly PlcService _plcService;
        private readonly string _connectionString;

        // Các biến lưu trạng thái của chu kỳ trước (Để so sánh)
        private short _lastTotal = 0;
        private short _lastHigh = 0;
        private short _lastLow = 0;

        public PlcWorkerService(PlcService plcService, IConfiguration configuration)
        {
            _plcService = plcService;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("[Worker] Bắt đầu theo dõi PLC (Chu kỳ 100ms)...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // 1. Đọc dữ liệu hiện tại từ PLC
                    short currentTotal = _plcService.GetTotalProducts();
                    short currentHigh = _plcService.GetHighProducts();
                    short currentLow = _plcService.GetLowProducts();

                    // 2. LOGIC XỬ LÝ NÚT RESET DƯỚI XƯỞNG
                    if (currentTotal < _lastTotal)
                    {
                        Console.WriteLine("[Worker] Phát hiện PLC bị Reset! Khởi tạo lại mốc đếm.");
                        _lastTotal = currentTotal;
                        _lastHigh = currentHigh;
                        _lastLow = currentLow;
                    }
                    // 3. LOGIC BẮT SỰ KIỆN SẢN PHẨM MỚI (Cảm biến vừa nhận)
                    else if (currentTotal > _lastTotal)
                    {
                        string classification = "Không xác định";

                        // Kiểm tra xem thằng nào vừa tăng?
                        if (currentHigh > _lastHigh) classification = "Cao";
                        else if (currentLow > _lastLow) classification = "Thấp";

                        // Ghi vào CSDL SQL Server bằng ADO.NET
                        LogToDatabase(classification);

                        Console.WriteLine($"[Event] Đã ghi nhận 1 SP {classification}. Tổng hiện tại: {currentTotal}");

                        // Cập nhật lại mốc so sánh
                        _lastTotal = currentTotal;
                        _lastHigh = currentHigh;
                        _lastLow = currentLow;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Worker] Lỗi vòng lặp: {ex.Message}");
                }

                // 4. CHU KỲ LẤY MẪU (Polling Rate) CHÍNH XÁC 100ms
                await Task.Delay(100, stoppingToken);
            }
        }

        private void LogToDatabase(string classification)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO ProductionLogs (Classification) VALUES (@type)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@type", classification);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}