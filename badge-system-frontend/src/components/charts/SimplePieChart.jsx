import React from 'react';

const SimplePieChart = ({ data, title, size = 200 }) => {
  if (!data || data.length === 0) {
    return <div className="text-gray-500 text-center p-4">Nessun dato disponibile</div>;
  }

  const total = data.reduce((sum, item) => sum + item.value, 0);
  let currentAngle = -90; // Start at top

  const slices = data.map((item, index) => {
    const percentage = (item.value / total) * 100;
    const sliceAngle = (item.value / total) * 360;
    const startAngle = currentAngle;
    const endAngle = currentAngle + sliceAngle;
    currentAngle = endAngle;

    // Calculate path for pie slice
    const radius = size / 2 - 10;
    const centerX = size / 2;
    const centerY = size / 2;

    const startX = centerX + radius * Math.cos((startAngle * Math.PI) / 180);
    const startY = centerY + radius * Math.sin((startAngle * Math.PI) / 180);
    const endX = centerX + radius * Math.cos((endAngle * Math.PI) / 180);
    const endY = centerY + radius * Math.sin((endAngle * Math.PI) / 180);

    const largeArcFlag = sliceAngle > 180 ? 1 : 0;

    const pathData = [
      `M ${centerX} ${centerY}`,
      `L ${startX} ${startY}`,
      `A ${radius} ${radius} 0 ${largeArcFlag} 1 ${endX} ${endY}`,
      'Z'
    ].join(' ');

    return {
      ...item,
      pathData,
      percentage: percentage.toFixed(1)
    };
  });

  return (
    <div className="bg-white p-4 rounded shadow">
      {title && <h3 className="text-lg font-semibold mb-4">{title}</h3>}

      <div style={{ display: 'flex', justifyContent: 'space-around', alignItems: 'center', flexWrap: 'wrap' }}>
        {/* Pie Chart SVG */}
        <svg width={size} height={size} style={{ marginBottom: '10px' }}>
          {slices.map((slice, index) => (
            <path
              key={index}
              d={slice.pathData}
              fill={slice.color || `hsl(${index * 60}, 70%, 50%)`}
              stroke="white"
              strokeWidth="2"
              style={{ cursor: 'pointer' }}
              title={`${slice.label}: ${slice.value} (${slice.percentage}%)`}
            />
          ))}
        </svg>

        {/* Legend */}
        <div style={{ marginLeft: '20px' }}>
          {slices.map((slice, index) => (
            <div key={index} style={{ display: 'flex', alignItems: 'center', marginBottom: '8px' }}>
              <div
                style={{
                  width: '16px',
                  height: '16px',
                  backgroundColor: slice.color || `hsl(${index * 60}, 70%, 50%)`,
                  marginRight: '8px',
                  borderRadius: '2px'
                }}
              ></div>
              <span className="text-sm">
                {slice.label}: <strong>{slice.value}</strong> ({slice.percentage}%)
              </span>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

export default SimplePieChart;
