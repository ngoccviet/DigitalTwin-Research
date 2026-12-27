using IoT_Gateway.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace IoT_Gateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly PlcService _plcService;
        private readonly string _connectionString;
        private readonly HttpClient _httpClient; // Dùng để gọi sang Python

        public DashboardController(PlcService plcService, IConfiguration configuration)
        {
            _plcService = plcService;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(2); // Nếu Python ngỏm thì C# bỏ qua nhanh luôn, ko treo
        }

        // ENDPOINT 1: TRUYỀN DỮ LIỆU LIVE CHO DASHBOARD (Async)
        [HttpGet]
        public async Task<IActionResult> GetDashboardData([FromQuery] string timeWindow = "minute")
        {
            short tongSanLuong = _plcService.GetTotalProducts();
            short sanPhamThap = _plcService.GetLowProducts();
            short sanPhamCao = _plcService.GetHighProducts();

            int aiPredicted = 0;
            string aiStatus = "warning";
            string aiMessage = "Chưa kết nối được với Python ML Engine.";


            // Khai báo hệ số nhân tùy theo Time Window
            int multiplier = 1;
            if (timeWindow == "hour") multiplier = 60;        // 1 giờ = 60 phút
            else if (timeWindow == "day") multiplier = 1440;  // 1 ngày = 1440 phút (24 * 60)

            // --- GỌI SANG PYTHON ML ĐỂ LẤY DỮ LIỆU ---
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync("http://127.0.0.1:5000/predict");
                if (response.IsSuccessStatusCode)
                {
                    string jsonString = await response.Content.ReadAsStringAsync();
                    using (JsonDocument doc = JsonDocument.Parse(jsonString))
                    {
                        var root = doc.RootElement;
                        // Kiểm tra xem Python trả về error hay thành công
                        if (root.TryGetProperty("predicted", out JsonElement predEl))
                        {
                            // NHÂN LÊN THEO KHUNG THỜI GIAN
                            aiPredicted = predEl.GetInt32() * multiplier;

                            aiStatus = root.GetProperty("ai_status").GetString();
                            aiMessage = root.GetProperty("ai_message").GetString();
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Bỏ qua lỗi nếu Python chưa bật
            }

            var data = new
            {
                kpi = new { total = tongSanLuong, low = sanPhamThap, high = sanPhamCao, predicted = aiPredicted },
                aiStatus = new { status = aiStatus, message = aiMessage }
            };

            return Ok(data);
        }

               // ENDPOINT 2: TRUYỀN DỮ LIỆU LỊCH SỬ NHƯ CŨ
                [HttpGet("history")]
        public IActionResult GetHistory()
        {
            var logs = new List<object>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "SELECT TOP 50 Id, Timestamp, Classification FROM ProductionLogs ORDER BY Timestamp DESC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                logs.Add(new
                                {
                                    id = reader["Id"].ToString(),
                                    time = Convert.ToDateTime(reader["Timestamp"]).ToString("HH:mm:ss dd/MM"),
                                    type = reader["Classification"].ToString()
                                });
                            }
                        }
                    }
                }
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi đọc Database", error = ex.Message });
            }
        }
    }
}