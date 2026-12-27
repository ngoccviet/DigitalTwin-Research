import React, { useState, useEffect } from 'react';
import { PieChart, Pie, Cell, Tooltip, ResponsiveContainer, Legend } from 'recharts';
import KpiCard from './KpiCard';

const Dashboard = ({ onConnectionChange }) => {
  const [timeWindow, setTimeWindow] = useState('minute'); 
  const [kpi, setKpi] = useState({ total: 0, high: 0, low: 0, predicted: 0 });
  const [aiStatus, setAiStatus] = useState({ status: 'warning', message: 'Đang chờ kết nối dữ liệu...' });
  
  // Dữ liệu cho Biểu đồ tròn
  const [pieData, setPieData] = useState([]);

  useEffect(() => {
    const fetchRealTimeData = async () => {
      try {
        const response = await fetch(`http://localhost:5268/api/Dashboard?timeWindow=${timeWindow}`);
        if (!response.ok) throw new Error("Mất kết nối");
        
        const data = await response.json();
        
        setKpi(data.kpi);
        setAiStatus(data.aiStatus);
        
        // Cập nhật dữ liệu cho Biểu đồ tròn (Tỷ lệ Cao/Thấp)
        setPieData([
          { name: 'Sản Phẩm Thấp', value: data.kpi.low, color: '#00f2c3' },
          { name: 'Sản Phẩm Cao', value: data.kpi.high, color: '#e14eca' }
        ]);

        if (onConnectionChange) onConnectionChange(true);
      } catch (error) {
        setAiStatus({ status: 'warning', message: 'Mất kết nối với hệ thống C# Gateway. Vui lòng kiểm tra!' });
        if (onConnectionChange) onConnectionChange(false);
      }
    };

    fetchRealTimeData();
    const interval = setInterval(fetchRealTimeData, 2000);

    return () => clearInterval(interval);
  }, [timeWindow, onConnectionChange]);
  
  // Kiểm tra xem AI đang học hay đã chạy thật
  const isWaiting = aiStatus.message.includes('Đang thu thập') || aiStatus.message.includes('Chưa kết nối');
  const isNormal = aiStatus.status === 'normal';
  
  // Xác định năng suất tối đa lý thuyết để tính %
  let maxCapacity = 20; // 20 sp/phút
  let unitText = 'SP / phút';
  let aiSubtext = 'Dự kiến trong 1 Phút tới'; // <-- Biến mới cho chữ nhỏ ở dưới

  if (timeWindow === 'hour') { 
    maxCapacity = 20 * 60; 
    unitText = 'SP / giờ'; 
    aiSubtext = 'Dự kiến trong 1 Giờ tới'; 
  }
  else if (timeWindow === 'day') { 
    maxCapacity = 20 * 1440; 
    unitText = 'SP / ngày'; 
    aiSubtext = 'Dự kiến trong 24 Giờ tới'; 
  }

  // Tính phần trăm dựa trên khung thời gian tương ứng
  const performancePercent = Math.min(100, Math.round((kpi.predicted / maxCapacity) * 100));
  // ------------------------------------------------

  // Chọn màu và text hiển thị động theo trạng thái
  const circleColor = isWaiting ? '#555' : (isNormal ? '#00f2c3' : '#ff4d4d');
  const textColor = isWaiting ? '#777' : (isNormal ? '#00f2c3' : '#ff4d4d');
  const titleText = isWaiting ? 'Đang thu thập dữ liệu...' : (isNormal ? 'Hệ thống vận hành tối ưu' : 'Cảnh báo bất thường!');
  const descriptionText = isWaiting 
    ? 'Hệ thống Python Machine Learning đang trong trạng thái chờ đủ lượng dữ liệu để bắt đầu phân tích.' 
    : (isNormal 
        ? 'Mô hình đánh giá nhịp độ băng tải đang cực kỳ ổn định. Không phát hiện kẹt phôi hay nhiễu.' 
        : 'Mô hình phát hiện điểm bất thường. Vui lòng kiểm tra băng tải ngay!');
  // ----------------------------------------
  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: '20px' }}>
      
      {/* KHU VỰC CẢNH BÁO AI & LỌC THỜI GIAN */}
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <div style={{ 
          flex: 1, marginRight: '20px', padding: '12px 20px', borderRadius: '8px', 
          backgroundColor: aiStatus.status === 'normal' ? 'rgba(0, 242, 195, 0.1)' : 'rgba(225, 78, 202, 0.1)',
          borderLeft: `4px solid ${aiStatus.status === 'normal' ? '#00f2c3' : '#e14eca'}`,
          color: aiStatus.status === 'normal' ? '#00f2c3' : '#e14eca',
          fontWeight: 'bold', display: 'flex', alignItems: 'center'
        }}>
          <span style={{ fontSize: '20px', marginRight: '10px' }}>
             {aiStatus.status === 'normal' ? '✅' : '🚨'}
          </span>
          <div>
            <div style={{ fontSize: '12px', opacity: 0.8 }}>TRẠNG THÁI HỆ THỐNG:</div>
            {aiStatus.message}
          </div>
        </div>

        <select 
          value={timeWindow} 
          onChange={(e) => setTimeWindow(e.target.value)}
          style={{ 
            padding: '10px 15px', borderRadius: '5px', backgroundColor: '#27293d', 
            color: '#fff', border: '1px solid #444', outline: 'none', cursor: 'pointer'
          }}
        >
          <option value="minute">⏱️ Theo Phút</option>
          <option value="hour">🕒 Theo Giờ</option>
          <option value="day">📅 Theo Ngày</option>
        </select>
      </div>

      {/* 4 THẺ KPI */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: '20px' }}>
        <KpiCard title="TỔNG SẢN LƯỢNG" value={kpi.total} subtext="Từ lúc khởi động" color="#3498db" />
        <KpiCard title="SẢN PHẨM THẤP" value={kpi.low} subtext="Số lượng phân loại" color="#00f2c3" />
        <KpiCard title="SẢN PHẨM CAO" value={kpi.high} subtext="Số lượng phân loại" color="#e14eca" />
        {/* Thêm chữ / phút, / giờ vào đây */}
        <KpiCard title="DỰ ĐOÁN NĂNG SUẤT" value={`~ ${kpi.predicted} ${unitText}`} subtext={aiSubtext}  color="#f1c40f" isAi />
      </div>

      {/* KHU VỰC ĐÁNH GIÁ HIỆU SUẤT & BIỂU ĐỒ TRÒN */}
      <div style={{ display: 'grid', gridTemplateColumns: '1.2fr 0.8fr', gap: '20px', minHeight: '320px' }}>
        
        {/* Ô ĐÁNH GIÁ ĐÃ ĐƯỢC LÀM ĐỘNG (DYNAMIC) */}
        <div style={{ backgroundColor: '#27293d', padding: '25px', borderRadius: '8px', display: 'flex', flexDirection: 'column', justifyContent: 'center' }}>
          <h3 style={{ color: '#fff', margin: '0 0 5px 0', display: 'flex', alignItems: 'center' }}>
            🧠 AI Đánh Giá Hiệu Suất
          </h3>
          <p style={{ color: '#888', fontSize: '13px', margin: '0 0 20px 0' }}>Trạng thái mô hình học máy Machine Learning</p>
          
          <div style={{ display: 'flex', alignItems: 'center', gap: '25px', flex: 1 }}>
            {/* Vòng tròn Radar */}
            <div style={{ 
              width: '120px', height: '120px', borderRadius: '50%', 
              border: `4px ${isWaiting ? 'dashed' : 'solid'} ${circleColor}`, 
              display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center',
              flexShrink: 0,
              backgroundColor: 'rgba(255,255,255,0.02)',
              boxShadow: isWaiting ? 'none' : `0 0 15px ${circleColor}40`
            }}>
              <span style={{ color: textColor, fontSize: '28px', fontWeight: 'bold' }}>
                {isWaiting ? '--%' : `${performancePercent}%`}
              </span>
              <span style={{ color: '#666', fontSize: '12px', textAlign: 'center', padding: '0 5px' }}>
                {isWaiting ? 'Đang chờ' : 'Độ ổn định'}
              </span>
            </div>

            {/* Chữ đánh giá chi tiết */}
            <div style={{ flex: 1 }}>
              <div style={{ fontSize: '20px', fontWeight: 'bold', color: textColor, marginBottom: '8px' }}>
                {titleText}
              </div>
              <div style={{ color: '#aaa', lineHeight: '1.5', fontSize: '14px', marginBottom: '15px' }}>
                {descriptionText}
              </div>
              <div style={{ 
                backgroundColor: 'rgba(255, 255, 255, 0.05)', 
                padding: '10px 15px', 
                borderRadius: '6px', 
                borderLeft: `3px solid ${circleColor}`,
                fontSize: '13px',
                color: '#aaa'
              }}>
                <span style={{ fontWeight: 'bold', color: '#fff' }}>Phân tích từ Python: </span>
                {aiStatus.message}
              </div>
            </div>
          </div>
        </div>

        {/* Biểu đồ Phân loại (Donut Chart) */}
        <div style={{ backgroundColor: '#27293d', padding: '20px', borderRadius: '8px', display: 'flex', flexDirection: 'column' }}>
          <h3 style={{ color: '#fff', margin: '0 0 5px 0' }}>Tỷ Lệ Phân Loại</h3>
          <p style={{ color: '#888', fontSize: '13px', margin: '0 0 10px 0' }}>Thống kê cơ cấu sản phẩm </p>
          
          <div style={{ flex: 1, width: '100%' }}>
            <ResponsiveContainer width="100%" height="100%">
              <PieChart>
                <Pie
                  data={pieData}
                  innerRadius={60}
                  outerRadius={90}
                  paddingAngle={5}
                  dataKey="value"
                  stroke="none"
                >
                  {pieData.map((entry, index) => (
                    <Cell key={`cell-${index}`} fill={entry.color} />
                  ))}
                </Pie>
                <Tooltip 
                  contentStyle={{ backgroundColor: '#1e1e2f', border: '1px solid #444', borderRadius: '5px', color: '#fff' }}
                  itemStyle={{ color: '#fff' }}
                />
                <Legend verticalAlign="bottom" height={36} iconType="circle" />
              </PieChart>
            </ResponsiveContainer>
          </div>
        </div>
        
      </div>
    </div>
  );
};

export default Dashboard;