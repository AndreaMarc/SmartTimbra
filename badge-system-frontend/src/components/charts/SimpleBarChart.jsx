import React from 'react';

const SimpleBarChart = ({ data, title, height = 200 }) => {
  if (!data || data.length === 0) {
    return <div className="text-gray-500 text-center p-4">Nessun dato disponibile</div>;
  }

  const maxValue = Math.max(...data.map(d => d.value));
  const barWidth = 100 / data.length;

  return (
    <div className="bg-white p-4 rounded shadow">
      {title && <h3 className="text-lg font-semibold mb-4">{title}</h3>}

      <div style={{ height: `${height}px`, position: 'relative', display: 'flex', alignItems: 'flex-end', justifyContent: 'space-around' }}>
        {data.map((item, index) => {
          const barHeight = (item.value / maxValue) * (height - 40);
          return (
            <div key={index} style={{ flex: 1, display: 'flex', flexDirection: 'column', alignItems: 'center', margin: '0 5px' }}>
              <div className="text-sm font-bold mb-1" style={{ height: '20px' }}>
                {item.value}
              </div>
              <div
                style={{
                  width: '100%',
                  maxWidth: '60px',
                  height: `${barHeight}px`,
                  backgroundColor: item.color || '#3b82f6',
                  borderRadius: '4px 4px 0 0',
                  transition: 'height 0.3s ease'
                }}
                title={`${item.label}: ${item.value}`}
              ></div>
              <div className="text-xs text-gray-600 mt-2 text-center" style={{ wordBreak: 'break-word', maxWidth: '80px' }}>
                {item.label}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
};

export default SimpleBarChart;
