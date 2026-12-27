using S7.Net;
using System;

namespace IoT_Gateway.Services
{
    public class PlcService
    {
        private Plc _plc;

        public PlcService()
        {
            // 1. IP Mô phỏng của bạn: "127.0.0.1"
            // 2. IP PLC thật của bạn cùng nhóm: "192.168.x.x"
            string plcIP = "192.168.0.1";

            _plc = new Plc(CpuType.S71200, plcIP, 0, 1);
        }

        private void EnsureConnected()
        {
            if (!_plc.IsConnected)
            {
                try
                {
                    _plc.Open();
                    Console.WriteLine("[PlcService] Đã kết nối với PLC (S7-1200) thành công!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[PlcService] Lỗi kết nối PLC: {ex.Message}");
                }
            }
        }

        // 1. Lấy Tổng sản lượng
        public short GetTotalProducts()
        {
            EnsureConnected();
            if (_plc.IsConnected)
            {
                try
                {
                    // Ép kiểu 2 bước: object -> ushort -> short
                    return (short)(ushort)_plc.Read("DB1.DBW0");
                }
                catch (Exception ex) { Console.WriteLine("Lỗi Tổng: " + ex.Message); return 0; }
            }
            return 0;
        }

        // 2. Lấy Số sản phẩm THẤP
        public short GetLowProducts()
        {
            EnsureConnected();
            if (_plc.IsConnected)
            {
                try
                {
                    return (short)(ushort)_plc.Read("DB1.DBW2");
                }
                catch (Exception ex) { Console.WriteLine("Lỗi Thấp: " + ex.Message); return 0; }
            }
            return 0;
        }

        // 3. Lấy Số sản phẩm CAO
        public short GetHighProducts()
        {
            EnsureConnected();
            if (_plc.IsConnected)
            {
                try
                {
                    return (short)(ushort)_plc.Read("DB1.DBW4");
                }
                catch (Exception ex) { Console.WriteLine("Lỗi Cao: " + ex.Message); return 0; }
            }
            return 0;
        }

        // Đóng kết nối
        public void Disconnect()
        {
            if (_plc != null && _plc.IsConnected)
            {
                _plc.Close();
                Console.WriteLine("[PlcService] Đã ngắt kết nối PLC.");
            }
        }
    }
}