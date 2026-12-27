import React from 'react';

const KpiCard = ({ title, value, subtext, color, isAi }) => {
  return (
    <div style={{
      backgroundColor: '#27293d', // Khớp với màu Sidebar của bạn
      padding: '20px',
      borderRadius: '8px',
      borderTop: `4px solid ${color}`,
      boxShadow: '0 4px 6px rgba(0,0,0,0.2)',
      display: 'flex',
      flexDirection: 'column'
    }}>
      <h4 style={{ margin: '0 0 10px 0', color: '#a0aec0', fontSize: '13px', display: 'flex', justifyContent: 'space-between' }}>
        {title} {isAi && <span style={{ color: color }}>🤖 AI</span>}
      </h4>
      <div style={{ fontSize: '32px', fontWeight: 'bold', color: color || '#fff', marginBottom: '5px' }}>
        {value}
      </div>
      <div style={{ fontSize: '12px', color: '#718096' }}>
        {subtext}
      </div>
    </div>
  );
};

export default KpiCard;