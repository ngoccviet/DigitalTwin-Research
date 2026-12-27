import React, { useState } from 'react';
import Sidebar from './components/Sidebar';
import Dashboard from './components/Dashboard';
import History from './components/History';
import AiConfig from './components/AiConfig';

const App = () => {
  // Biến quản lý tab hiện tại: 'dashboard', 'history', hoặc 'ai'
  const [activeTab, setActiveTab] = useState('dashboard');
  const [isPlcConnected, setIsPlcConnected] = useState(false);

  // Hàm điều hướng nội dung dựa trên tab đang chọn
  const renderContent = () => {
    switch (activeTab) {
      case 'dashboard':
        return <Dashboard onConnectionChange={(status) => setIsPlcConnected(status)} />;
      case 'history':
        return <History />;
      case 'ai':
        return <AiConfig />;
      default:
        return <Dashboard />;
    }
  };

  return (
    <div style={{ 
      display: 'flex', 
      minHeight: '100vh', 
      backgroundColor: '#1e1e2f', 
      color: '#fff',
      fontFamily: '"Segoe UI", Roboto, sans-serif'
    }}>
      {/* 1. Thanh Sidebar bên trái - Truyền hàm setActiveTab để đổi trang */}
      <Sidebar 
        activeTab={activeTab} 
        setActiveTab={setActiveTab} 
        isPlcConnected={isPlcConnected}
      />

      {/* 2. Nội dung chính bên phải */}
      <main style={{ flex: 1, padding: '30px', overflowY: 'auto' }}>
        <header style={{ marginBottom: '30px', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <div>
            <h1 style={{ margin: 0, fontSize: '24px' }}>Hệ Thống Phân Loại Chiều Cao</h1>
            <p style={{ margin: '5px 0 0 0', color: '#888', fontSize: '14px' }}>
              Cập nhật lần cuối: {new Date().toLocaleTimeString()}
            </p>
          </div>
          
          {/* Đèn báo trạng thái PLC chung cho toàn hệ thống */}
          <div style={{ 
            padding: '8px 15px', 
            borderRadius: '20px', 
            backgroundColor: isPlcConnected ? 'rgba(0, 242, 195, 0.1)' : 'rgba(255, 77, 77, 0.1)',
            color: isPlcConnected ? '#00f2c3' : '#ff4d4d',
            border: `1px solid ${isPlcConnected ? '#00f2c3' : '#ff4d4d'}`,
            fontSize: '13px', fontWeight: 'bold'
          }}>
            ● PLC S7-1200: {isPlcConnected ? 'Đang kết nối' : 'Mất kết nối'}
          </div>
        </header>

        {/* Render "Phòng" tương ứng với nút bấm */}
        {renderContent()}
      </main>
    </div>
  );
};

export default App;