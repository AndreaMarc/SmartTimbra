import { useState, useEffect } from 'react';
import ppeInventoryApi from '../../services/api/ppeInventory';
import SimpleBarChart from '../../components/charts/SimpleBarChart';
import SimplePieChart from '../../components/charts/SimplePieChart';
import { LoadingSpinner } from '../../components/ui/LoadingSpinner';
import { ErrorMessage } from '../../components/ui/ErrorMessage';

const PPEInventoryCharts = () => {
  const [inventory, setInventory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    loadInventory();
  }, []);

  const loadInventory = async () => {
    try {
      setLoading(true);
      const data = await ppeInventoryApi.getAllInventory(null, false);
      setInventory(data);
      setError(null);
    } catch (err) {
      setError('Errore nel caricamento inventario: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const getStockLevel = (item) => {
    const percentage = (item.quantityAvailable / item.totalQuantity) * 100;
    if (percentage <= item.minimumStockPercentage) return 'low';
    if (percentage <= item.reorderStockPercentage) return 'medium';
    return 'good';
  };

  // Chart 1: Stock levels by PPE type
  const stockByType = inventory.map(item => ({
    label: item.ppeTypeName,
    value: item.totalQuantity,
    color: '#FF6B35'
  }));

  // Chart 2: Stock status distribution
  const stockStatusCounts = inventory.reduce((acc, item) => {
    const level = getStockLevel(item);
    acc[level] = (acc[level] || 0) + 1;
    return acc;
  }, {});

  const stockStatusData = [
    { label: 'Critico', value: stockStatusCounts.low || 0, color: '#E63946' },
    { label: 'Attenzione', value: stockStatusCounts.medium || 0, color: '#F59E0B' },
    { label: 'OK', value: stockStatusCounts.good || 0, color: '#4CAF50' }
  ].filter(item => item.value > 0);

  // Chart 3: Available vs Assigned
  const availableVsAssigned = [
    { label: 'Disponibili', value: inventory.reduce((sum, item) => sum + item.quantityAvailable, 0), color: '#4CAF50' },
    { label: 'Assegnate', value: inventory.reduce((sum, item) => sum + item.quantityAssigned, 0), color: '#F59E0B' }
  ];

  // Chart 4: Top 10 items by quantity
  const top10Items = [...inventory]
    .sort((a, b) => b.totalQuantity - a.totalQuantity)
    .slice(0, 10)
    .map((item, index) => ({
      label: `${item.ppeTypeName} ${item.size || ''}`.trim(),
      value: item.totalQuantity,
      color: `hsl(${20 + index * 15}, 80%, ${50 + index * 2}%)`
    }));

  if (loading) return <LoadingSpinner />;
  if (error) return <ErrorMessage message={error} />;

  return (
    <div className="min-h-screen" style={{
      background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
      fontFamily: "'Inter', -apple-system, BlinkMacSystemFont, sans-serif"
    }}>
      <div className="p-8">
        <style>{`
          @import url('https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:wght@400;600;700&family=Inter:wght@400;500;600;700&display=swap');

          @keyframes slideInFromTop {
            from {
              opacity: 0;
              transform: translateY(-20px);
            }
            to {
              opacity: 1;
              transform: translateY(0);
            }
          }

          @keyframes fadeInScale {
            from {
              opacity: 0;
              transform: scale(0.95);
            }
            to {
              opacity: 1;
              transform: scale(1);
            }
          }

          .safety-header {
            animation: slideInFromTop 0.6s cubic-bezier(0.16, 1, 0.3, 1);
          }

          .chart-card {
            animation: fadeInScale 0.6s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          }

          .chart-card:nth-child(1) { animation-delay: 0.1s; }
          .chart-card:nth-child(2) { animation-delay: 0.2s; }
          .chart-card:nth-child(3) { animation-delay: 0.3s; }
          .chart-card:nth-child(4) { animation-delay: 0.4s; }
        `}</style>

        {/* Header */}
        <div className="safety-header mb-8">
          <div className="flex items-center gap-4">
            <div
              style={{
                width: '64px',
                height: '64px',
                background: 'linear-gradient(135deg, #FF6B35 0%, #F7931E 100%)',
                borderRadius: '16px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '32px',
                boxShadow: '0 8px 24px rgba(255, 107, 53, 0.3)',
                border: '3px solid #fff'
              }}
            >
              📊
            </div>
            <div>
              <h1
                style={{
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  fontSize: '42px',
                  fontWeight: '700',
                  color: '#2D3142',
                  letterSpacing: '-0.02em',
                  margin: 0,
                  lineHeight: 1.1
                }}
              >
                Statistiche Inventario
              </h1>
              <p style={{
                color: '#6B7280',
                fontSize: '16px',
                margin: '4px 0 0 0',
                fontWeight: '500'
              }}>
                Analisi e Visualizzazione Dati DPI
              </p>
            </div>
          </div>
        </div>

        {/* Pie Charts Row */}
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-6">
          <div
            className="chart-card"
            style={{
              background: 'white',
              borderRadius: '20px',
              padding: '32px',
              boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
              border: '2px solid #E5E7EB'
            }}
          >
            <h3 style={{
              fontSize: '20px',
              fontWeight: '700',
              color: '#2D3142',
              marginBottom: '24px',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '10px'
            }}>
              <span style={{ fontSize: '24px' }}>🎯</span>
              Distribuzione Stato Scorte
            </h3>
            <SimplePieChart
              data={stockStatusData}
              title=""
              size={280}
            />
          </div>

          <div
            className="chart-card"
            style={{
              background: 'white',
              borderRadius: '20px',
              padding: '32px',
              boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
              border: '2px solid #E5E7EB'
            }}
          >
            <h3 style={{
              fontSize: '20px',
              fontWeight: '700',
              color: '#2D3142',
              marginBottom: '24px',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '10px'
            }}>
              <span style={{ fontSize: '24px' }}>⚖️</span>
              Disponibili vs Assegnate
            </h3>
            <SimplePieChart
              data={availableVsAssigned}
              title=""
              size={280}
            />
          </div>
        </div>

        {/* Top 10 Bar Chart */}
        <div
          className="chart-card"
          style={{
            background: 'white',
            borderRadius: '20px',
            padding: '32px',
            marginBottom: '24px',
            boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
            border: '2px solid #E5E7EB'
          }}
        >
          <h3 style={{
            fontSize: '20px',
            fontWeight: '700',
            color: '#2D3142',
            marginBottom: '24px',
            fontFamily: "'IBM Plex Sans', sans-serif",
            display: 'flex',
            alignItems: 'center',
            gap: '10px'
          }}>
            <span style={{ fontSize: '24px' }}>🏆</span>
            Top 10 Articoli per Quantità
          </h3>
          <SimpleBarChart
            data={top10Items}
            title=""
            height={350}
          />
        </div>

        {/* All Items Bar Chart */}
        {stockByType.length > 0 && (
          <div
            className="chart-card"
            style={{
              background: 'white',
              borderRadius: '20px',
              padding: '32px',
              boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
              border: '2px solid #E5E7EB',
              overflowX: 'auto'
            }}
          >
            <h3 style={{
              fontSize: '20px',
              fontWeight: '700',
              color: '#2D3142',
              marginBottom: '24px',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '10px'
            }}>
              <span style={{ fontSize: '24px' }}>📦</span>
              Quantità per Tipo DPI (Tutti gli Articoli)
            </h3>
            <div style={{ minWidth: `${stockByType.length * 80}px` }}>
              <SimpleBarChart
                data={stockByType}
                title=""
                height={300}
              />
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default PPEInventoryCharts;
