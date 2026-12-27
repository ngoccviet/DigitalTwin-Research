export default function Sidebar({ activeTab, setActiveTab, isPlcConnected }) {
  return (
    <div className="sidebar">
      <div className="sidebar-header">
        <h2>Digital Twin</h2>
        
        
      </div>

      <ul>
        <li 
          className={activeTab === 'dashboard' ? 'active' : ''} 
          onClick={() => setActiveTab('dashboard')}
        > 
          Tổng quan 
        </li>
        
        <li 
          className={activeTab === 'history' ? 'active' : ''} 
          onClick={() => setActiveTab('history')}
        > 
          Lịch sử dữ liệu 
        </li>
        
        <li 
          className={activeTab === 'ai' ? 'active' : ''} 
          onClick={() => setActiveTab('ai')}
        > 
          Cấu hình AI 
        </li>
      </ul>

      <div className="sidebar-footer" style={{ marginTop: 'auto', padding: '20px', fontSize: '12px', color: '#666' }}>
      </div>
    </div>
  );
}