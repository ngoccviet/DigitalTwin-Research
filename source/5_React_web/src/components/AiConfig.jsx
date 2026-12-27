import React, { useState, useEffect } from 'react';

const AiConfig = () => {
  const [isPythonLive, setIsPythonLive] = useState(false);
  
  // Các state lưu thông số cấu hình AI
  const [kNeighbors, setKNeighbors] = useState(3);
  const [jamThreshold, setJamThreshold] = useState(10.0);
  const[saveStatus, setSaveStatus] = useState('');

  useEffect(() => {
    const checkPython = async () => {
      try {
        const res = await fetch('http://localhost:5000/status');
        setIsPythonLive(res.ok);
      } catch {
        setIsPythonLive(false);
      }
    };
    checkPython();
    const interval = setInterval(checkPython, 5000);
    return () => clearInterval(interval);
  },[]);

  // Hàm Gửi cấu hình xuống Python
  const handleSaveConfig = async () => {
    try {
      setSaveStatus('Đang lưu...');
      const response = await fetch('http://localhost:5000/update_config', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          k_neighbors: kNeighbors,
          jam_threshold: jamThreshold
        })
      });
      
      if (response.ok) {
        setSaveStatus('✅ Đã cập nhật AI thành công!');
        setTimeout(() => setSaveStatus(''), 3000); // Ẩn thông báo sau 3s
      } else {
        setSaveStatus('❌ Lỗi cập nhật!');
      }
    } catch (error) {
      setSaveStatus('❌ Mất kết nối Python!');
    }
  };

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: '20px' }}>
      
      {/* HEADER TRẠNG THÁI */}
      <div style={{ 
        backgroundColor: '#27293d', padding: '20px', borderRadius: '8px', 
        display: 'flex', justifyContent: 'space-between', alignItems: 'center',
        border: isPythonLive ? '1px solid #00f2c3' : '1px solid #ff4d4d'
      }}>
        <h2 style={{ color: '#fff', margin: 0 }}>
          Python ML Engine: {isPythonLive ? 'ONLINE ✅' : 'OFFLINE ❌'}
        </h2>
        {!isPythonLive && <span style={{ color: '#ff4d4d', fontSize: '14px' }}>Vui lòng khởi chạy file model_ai.py</span>}
      </div>

      {/* BẢNG ĐIỀU KHIỂN THÔNG SỐ */}
      <div style={{ opacity: isPythonLive ? 1 : 0.4, pointerEvents: isPythonLive ? 'all' : 'none' }}>
        <div style={{ backgroundColor: '#27293d', padding: '25px', borderRadius: '8px' }}>
          <h3 style={{ color: '#fff', marginBottom: '5px' }}>⚙️ Thông số thuật toán</h3>
          <p style={{ color: '#888', fontSize: '13px', marginBottom: '25px' }}>
            Tinh chỉnh độ nhạy của mô hình trực tiếp theo thời gian thực.
          </p>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '30px' }}>
            
            {/* Cấu hình 1: K-Neighbors */}
            <div style={{ backgroundColor: 'rgba(255,255,255,0.02)', padding: '15px', borderRadius: '8px', border: '1px solid #444' }}>
              <label style={{ display: 'flex', justifyContent: 'space-between', color: '#00f2c3', fontWeight: 'bold', marginBottom: '10px' }}>
                <span>Hệ số K (K-Neighbors)</span>
                <span>{kNeighbors}</span>
              </label>
              <input 
                type="range" min="1" max="9" step="2" 
                value={kNeighbors} 
                onChange={(e) => setKNeighbors(Number(e.target.value))}
                style={{ width: '100%', cursor: 'pointer' }}
              />
              <p style={{ fontSize: '12px', color: '#888', marginTop: '10px' }}>
                Số lượng điểm lân cận để AI ra quyết định. K càng lớn, AI càng cẩn thận (ít báo động giả).
              </p>
            </div>

            {/* Cấu hình 2: Ngưỡng Kẹt Phôi */}
            <div style={{ backgroundColor: 'rgba(255,255,255,0.02)', padding: '15px', borderRadius: '8px', border: '1px solid #444' }}>
              <label style={{ display: 'flex', justifyContent: 'space-between', color: '#e14eca', fontWeight: 'bold', marginBottom: '10px' }}>
                <span>Ngưỡng cảnh báo Kẹt phôi (Giây)</span>
                <span>{jamThreshold} s</span>
              </label>
              <input 
                type="range" min="5" max="30" step="1" 
                value={jamThreshold} 
                onChange={(e) => setJamThreshold(Number(e.target.value))}
                style={{ width: '100%', cursor: 'pointer' }}
              />
              <p style={{ fontSize: '12px', color: '#888', marginTop: '10px' }}>
                Khoảng thời gian băng tải chạy trống tối đa. Vượt qua số này AI sẽ cảnh báo kẹt phôi.
              </p>
            </div>

          </div>

          {/* NÚT LƯU */}
          <div style={{ marginTop: '25px', display: 'flex', alignItems: 'center', gap: '15px' }}>
            <button 
              onClick={handleSaveConfig}
              style={{
                backgroundColor: '#3498db', color: '#fff', border: 'none', 
                padding: '10px 25px', borderRadius: '5px', fontWeight: 'bold', 
                cursor: 'pointer', transition: '0.3s'
              }}
              onMouseOver={(e) => e.target.style.backgroundColor = '#2980b9'}
              onMouseOut={(e) => e.target.style.backgroundColor = '#3498db'}
            >
              CẬP NHẬT XUỐNG PYTHON
            </button>
            <span style={{ color: '#00f2c3', fontWeight: 'bold' }}>{saveStatus}</span>
          </div>

        </div>
      </div>
    </div>
  );
};

export default AiConfig;