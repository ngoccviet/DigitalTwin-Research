import React from 'react';

// Nhận biến isConnected từ App.jsx truyền xuống
const Header = ({ isConnected }) => {
  return (
    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '25px' }}>
      
      {/* Tiêu đề bên trái */}
      <div>
        <h2 style={{ color: '#ffffff', margin: 0, fontSize: '24px' }}>Hệ Thống Phân Loại Chiều Cao</h2>
        <div style={{ color: '#888', fontSize: '13px', marginTop: '5px' }}>
          Cập nhật lần cuối: Vừa xong
        </div>
      </div>

      {/* Nút trạng thái PLC bên phải */}
      <div style={{
        // Nếu isConnected = true thì màu Xanh (#00f2c3), false thì màu Đỏ Hồng (#e14eca)
        backgroundColor: isConnected ? '#00f2c3' : '#e14eca',
        color: isConnected ? '#1d1d27' : '#ffffff',
        padding: '8px 18px',
        borderRadius: '25px',
        fontWeight: 'bold',
        fontSize: '14px',
        display: 'flex',
        alignItems: 'center',
        transition: 'all 0.3s ease', // Hiệu ứng chuyển màu mượt mà
        boxShadow: isConnected ? '0 0 10px rgba(0, 242, 195, 0.4)' : '0 0 10px rgba(225, 78, 202, 0.4)'
      }}>
        <span style={{ marginRight: '8px' }}>
          {isConnected ? '🟢' : '🔴'}
        </span>
        {isConnected ? 'PLC S7-1200: Đang kết nối' : 'PLC S7-1200: Mất kết nối'}
      </div>

    </div>
  );
};

export default Header;