import React, { useState, useEffect } from 'react';

const History = () => {
  const [logs, setLogs] = useState([]); // Khởi tạo mảng rỗng
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchHistory = async () => {
      try {
        // Sau này đường dẫn này sẽ là API lấy từ SQL Server
        const response = await fetch('http://localhost:5268/api/Dashboard/history'); 
        if (response.ok) {
          const data = await response.json();
          setLogs(data);
        }
      } catch (error) {
        console.error("Chưa có dữ liệu lịch sử từ SQL.");
      } finally {
        setLoading(false);
      }
    };
    fetchHistory();
  }, []);

  return (
    <div style={{ backgroundColor: '#27293d', padding: '20px', borderRadius: '8px', minHeight: '400px' }}>
      <h2 style={{ color: '#fff', marginBottom: '20px' }}>Lịch Sử Phân Loại Thực Tế</h2>
      
      {loading ? (
        <div style={{ color: '#888', textAlign: 'center', marginTop: '50px' }}>Đang tải dữ liệu từ máy chủ...</div>
      ) : logs.length === 0 ? (
        <div style={{ color: '#888', textAlign: 'center', marginTop: '50px' }}>
          <div style={{ fontSize: '40px' }}>📁</div>
          Chưa có dữ liệu vận hành. Hãy khởi động hệ thống để ghi nhận lịch sử.
        </div>
      ) : (
        <table style={{ width: '100%', borderCollapse: 'collapse', color: '#fff' }}>
          <thead>
            <tr style={{ borderBottom: '1px solid #444', color: '#888', textAlign: 'left' }}>
              <th style={{ padding: '12px' }}>ID</th>
              <th style={{ padding: '12px' }}>Thời Gian</th>
              <th style={{ padding: '12px' }}>Phân Loại</th>
            </tr>
          </thead>
          <tbody>
            {logs.map((log) => (
              <tr key={log.id} style={{ borderBottom: '1px solid rgba(255,255,255,0.05)' }}>
                <td style={{ padding: '12px' }}>#{log.id}</td>
                <td style={{ padding: '12px' }}>{log.time}</td>
                <td style={{ padding: '12px' }}>{log.type}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default History;