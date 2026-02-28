import { useState, useEffect } from 'react';
import ppeInventoryApi from '../../services/api/ppeInventory';
import { LoadingSpinner } from '../../components/ui/LoadingSpinner';
import { ErrorMessage } from '../../components/ui/ErrorMessage';
import StatusBadge from '../../components/ui/StatusBadge';
import { Modal } from '../../components/ui/Modal';

const PPEInventoryDashboard = () => {
  const [inventory, setInventory] = useState([]);
  const [alerts, setAlerts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showLowStockOnly, setShowLowStockOnly] = useState(false);
  const [selectedItem, setSelectedItem] = useState(null);
  const [showEditModal, setShowEditModal] = useState(false);
  const [editForm, setEditForm] = useState({
    quantityInStock: 0,
    quantityOnOrder: 0
  });

  useEffect(() => {
    loadInventory();
    loadAlerts();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [showLowStockOnly]);

  const loadInventory = async () => {
    try {
      setLoading(true);
      const data = await ppeInventoryApi.getAllInventory(null, showLowStockOnly);
      setInventory(data);
      setError(null);
    } catch (err) {
      setError('Errore nel caricamento inventario: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const loadAlerts = async () => {
    try {
      const data = await ppeInventoryApi.getLowStockAlerts();
      setAlerts(data);
    } catch (err) {
      console.error('Error loading alerts:', err);
    }
  };

  const handleEditClick = (item) => {
    setSelectedItem(item);
    setEditForm({
      quantityInStock: item.quantityInStock || 0,
      quantityOnOrder: item.quantityOnOrder || 0
    });
    setShowEditModal(true);
  };

  const handleSaveEdit = async () => {
    if (!selectedItem) return;

    try {
      await ppeInventoryApi.updateInventory(selectedItem.id, editForm);
      setShowEditModal(false);
      setSelectedItem(null);
      loadInventory();
      loadAlerts();
    } catch (err) {
      alert('Errore nell\'aggiornamento: ' + err.message);
    }
  };

  const getStockLevel = (item) => {
    const percentage = (item.quantityAvailable / item.totalQuantity) * 100;
    if (percentage <= item.minimumStockPercentage) return 'low';
    if (percentage <= item.reorderStockPercentage) return 'medium';
    return 'good';
  };

  const getStockColor = (level) => {
    return level === 'low' ? 'red' : level === 'medium' ? 'yellow' : 'green';
  };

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

          @keyframes slideInFromLeft {
            from {
              opacity: 0;
              transform: translateX(-30px);
            }
            to {
              opacity: 1;
              transform: translateX(0);
            }
          }

          @keyframes pulse {
            0%, 100% {
              opacity: 1;
            }
            50% {
              opacity: 0.7;
            }
          }

          .safety-header {
            animation: slideInFromTop 0.6s cubic-bezier(0.16, 1, 0.3, 1);
          }

          .stat-card {
            animation: fadeInScale 0.5s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          }

          .stat-card:nth-child(1) { animation-delay: 0.1s; }
          .stat-card:nth-child(2) { animation-delay: 0.15s; }
          .stat-card:nth-child(3) { animation-delay: 0.2s; }
          .stat-card:nth-child(4) { animation-delay: 0.25s; }

          .alert-card {
            animation: slideInFromLeft 0.4s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          }

          .data-row {
            animation: slideInFromLeft 0.4s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          }

          .data-row:nth-child(even) { animation-delay: 0.05s; }

          .safety-button {
            position: relative;
            overflow: hidden;
            transition: all 0.3s cubic-bezier(0.16, 1, 0.3, 1);
          }

          .safety-button::before {
            content: '';
            position: absolute;
            top: 0;
            left: -100%;
            width: 100%;
            height: 100%;
            background: linear-gradient(90deg, transparent, rgba(255,255,255,0.3), transparent);
            transition: left 0.5s;
          }

          .safety-button:hover::before {
            left: 100%;
          }

          .safety-button:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 20px rgba(0,0,0,0.15);
          }

          .safety-button:active {
            transform: translateY(0);
          }

          .table-row-hover:hover {
            transform: translateX(4px);
            transition: all 0.2s ease;
          }

          .diagonal-stripes {
            background-image: repeating-linear-gradient(
              45deg,
              transparent,
              transparent 10px,
              rgba(0,0,0,0.02) 10px,
              rgba(0,0,0,0.02) 20px
            );
          }

          .critical-pulse {
            animation: pulse 2s cubic-bezier(0.4, 0, 0.6, 1) infinite;
          }

          .progress-bar {
            transition: width 1s cubic-bezier(0.16, 1, 0.3, 1);
          }
        `}</style>

        {/* Header */}
        <div className="safety-header mb-8">
          <div className="flex items-center gap-4 mb-3">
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
              📦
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
                Inventario DPI
              </h1>
              <p style={{
                color: '#6B7280',
                fontSize: '16px',
                margin: '4px 0 0 0',
                fontWeight: '500'
              }}>
                Gestione Scorte Dispositivi di Protezione Individuale
              </p>
            </div>
          </div>
        </div>

        {/* Stats Cards */}
        <div className="grid grid-cols-1 md:grid-cols-4 gap-6 mb-8">
          {[
            { label: 'Totale Articoli', value: inventory.length, icon: '📋', color: '#3B82F6', bg: '#DBEAFE' },
            { label: 'Disponibili', value: inventory.reduce((sum, item) => sum + (item.quantityAvailable || 0), 0), icon: '✅', color: '#4CAF50', bg: '#D1FAE5' },
            { label: 'Assegnati', value: inventory.reduce((sum, item) => sum + (item.quantityAssigned || 0), 0), icon: '👤', color: '#F59E0B', bg: '#FEF3C7' },
            { label: 'Scorte Basse', value: alerts.length, icon: '⚠️', color: '#E63946', bg: '#FEE2E2' }
          ].map((stat, index) => (
            <div
              key={index}
              className="stat-card diagonal-stripes"
              style={{
                background: stat.bg,
                borderRadius: '16px',
                padding: '24px',
                borderLeft: `6px solid ${stat.color}`,
                boxShadow: '0 2px 8px rgba(0,0,0,0.08)',
                transition: 'transform 0.2s',
                cursor: 'pointer'
              }}
              onMouseEnter={(e) => e.currentTarget.style.transform = 'translateY(-4px)'}
              onMouseLeave={(e) => e.currentTarget.style.transform = 'translateY(0)'}
            >
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                <div>
                  <p style={{
                    fontSize: '12px',
                    fontWeight: '700',
                    color: '#6B7280',
                    textTransform: 'uppercase',
                    letterSpacing: '0.05em',
                    margin: '0 0 8px 0'
                  }}>
                    {stat.label}
                  </p>
                  <p style={{
                    fontSize: '36px',
                    fontWeight: '700',
                    color: '#2D3142',
                    margin: 0,
                    fontFamily: "'IBM Plex Sans', sans-serif"
                  }}>
                    {stat.value}
                  </p>
                </div>
                <div style={{ fontSize: '40px', opacity: 0.8 }}>{stat.icon}</div>
              </div>
            </div>
          ))}
        </div>

        {/* Alerts */}
        {alerts.length > 0 && (
          <div
            style={{
              background: 'linear-gradient(135deg, #FEE2E2 0%, #FECACA 100%)',
              borderRadius: '20px',
              padding: '32px',
              marginBottom: '32px',
              borderLeft: '8px solid #E63946',
              boxShadow: '0 4px 24px rgba(230, 57, 70, 0.2)',
              border: '2px solid #FCA5A5'
            }}
          >
            <h3 style={{
              fontSize: '24px',
              fontWeight: '700',
              color: '#991B1B',
              margin: '0 0 24px 0',
              display: 'flex',
              alignItems: 'center',
              gap: '12px',
              fontFamily: "'IBM Plex Sans', sans-serif"
            }}>
              <span className="critical-pulse" style={{ fontSize: '32px' }}>⚠️</span>
              Allerte Scorte Basse ({alerts.length})
            </h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {alerts.slice(0, 8).map((alert, idx) => (
                <div
                  key={alert.id}
                  className="alert-card"
                  style={{
                    background: 'white',
                    padding: '20px',
                    borderRadius: '12px',
                    border: '2px solid #E63946',
                    boxShadow: '0 2px 8px rgba(0,0,0,0.1)',
                    animationDelay: `${idx * 0.05}s`
                  }}
                >
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                    <div style={{ flex: 1 }}>
                      <p style={{
                        fontWeight: '700',
                        color: '#2D3142',
                        fontSize: '16px',
                        margin: '0 0 8px 0',
                        fontFamily: "'IBM Plex Sans', sans-serif"
                      }}>
                        {alert.ppeTypeName} {alert.size && <span style={{ color: '#6B7280', fontWeight: '600' }}>({alert.size})</span>}
                      </p>
                      <p style={{
                        fontSize: '14px',
                        color: '#6B7280',
                        margin: 0
                      }}>
                        Disponibili: <span style={{ fontWeight: '700', color: '#E63946', fontSize: '16px' }}>{alert.quantityAvailable}</span> / {alert.totalQuantity}
                      </p>
                    </div>
                    <StatusBadge status="Critico" color="red" />
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}

        {/* Filters */}
        <div
          style={{
            background: 'rgba(255, 255, 255, 0.9)',
            backdropFilter: 'blur(10px)',
            borderRadius: '16px',
            padding: '20px 24px',
            marginBottom: '24px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.05)'
          }}
        >
          <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', flexWrap: 'wrap', gap: '16px' }}>
            <label style={{
              display: 'flex',
              alignItems: 'center',
              gap: '12px',
              fontSize: '16px',
              fontWeight: '600',
              color: '#2D3142',
              cursor: 'pointer',
              fontFamily: "'IBM Plex Sans', sans-serif"
            }}>
              <input
                type="checkbox"
                checked={showLowStockOnly}
                onChange={(e) => setShowLowStockOnly(e.target.checked)}
                style={{
                  width: '24px',
                  height: '24px',
                  cursor: 'pointer',
                  accentColor: '#FF6B35'
                }}
              />
              <span style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                <span style={{ fontSize: '20px' }}>📉</span>
                Mostra solo scorte basse
              </span>
            </label>
            <div style={{
              fontSize: '14px',
              fontWeight: '600',
              color: '#6B7280',
              padding: '8px 16px',
              background: '#F3F4F6',
              borderRadius: '8px'
            }}>
              {inventory.length} articoli trovati
            </div>
          </div>
        </div>

        {/* Inventory Table */}
        <div style={{
          background: 'white',
          borderRadius: '20px',
          overflow: 'hidden',
          boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
          border: '2px solid #E5E7EB'
        }}>
          <table style={{ width: '100%', borderCollapse: 'collapse' }}>
            <thead>
              <tr style={{
                background: 'linear-gradient(135deg, #2D3142 0%, #1a1d2e 100%)',
                color: 'white'
              }}>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>TIPO DPI</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>TAGLIA</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>IN MAGAZZINO</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>DISPONIBILI</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>ASSEGNATE</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>IN ORDINE</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>STATO</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>AZIONI</th>
              </tr>
            </thead>
            <tbody>
              {inventory.length === 0 ? (
                <tr>
                  <td colSpan="8" style={{ padding: '60px 24px', textAlign: 'center' }}>
                    <div style={{ fontSize: '80px', marginBottom: '16px', opacity: 0.3 }}>📭</div>
                    <p style={{ fontSize: '20px', fontWeight: '600', color: '#2D3142', margin: '0 0 8px 0', fontFamily: "'IBM Plex Sans', sans-serif" }}>
                      Nessun articolo trovato
                    </p>
                    <p style={{ color: '#6B7280', fontSize: '15px', margin: 0 }}>
                      Non ci sono articoli nell'inventario DPI
                    </p>
                  </td>
                </tr>
              ) : (
                inventory.map((item, idx) => {
                  const stockLevel = getStockLevel(item);
                  const percentage = ((item.quantityAvailable / item.totalQuantity) * 100).toFixed(0);
                  const barColor = stockLevel === 'low' ? '#E63946' : stockLevel === 'medium' ? '#F59E0B' : '#4CAF50';

                  return (
                    <tr
                      key={item.id}
                      className="table-row-hover data-row"
                      style={{
                        borderBottom: '2px solid #F3F4F6',
                        background: idx % 2 === 0 ? 'white' : '#F9FAFB',
                        animationDelay: `${idx * 0.03}s`
                      }}
                    >
                      <td style={{ padding: '20px 24px' }}>
                        <span style={{ fontWeight: '600', color: '#2D3142', fontSize: '15px' }}>{item.ppeTypeName}</span>
                      </td>
                      <td style={{ padding: '20px 24px' }}>
                        <span style={{
                          padding: '6px 14px',
                          background: '#F3F4F6',
                          color: '#2D3142',
                          borderRadius: '8px',
                          fontSize: '13px',
                          fontWeight: '600',
                          border: '2px solid #E5E7EB'
                        }}>
                          {item.size || 'Standard'}
                        </span>
                      </td>
                      <td style={{ padding: '20px 24px' }}>
                        <span style={{ fontSize: '18px', fontWeight: '700', color: '#2D3142', fontFamily: "'IBM Plex Sans', sans-serif" }}>
                          {item.quantityInStock || 0}
                        </span>
                      </td>
                      <td style={{ padding: '20px 24px' }}>
                        <span style={{ fontSize: '18px', fontWeight: '700', color: '#4CAF50', fontFamily: "'IBM Plex Sans', sans-serif" }}>
                          {item.quantityAvailable || 0}
                        </span>
                      </td>
                      <td style={{ padding: '20px 24px' }}>
                        <span style={{ fontSize: '18px', fontWeight: '700', color: '#F59E0B', fontFamily: "'IBM Plex Sans', sans-serif" }}>
                          {item.quantityAssigned || 0}
                        </span>
                      </td>
                      <td style={{ padding: '20px 24px' }}>
                        <span style={{ fontSize: '18px', fontWeight: '700', color: '#3B82F6', fontFamily: "'IBM Plex Sans', sans-serif" }}>
                          {item.quantityOnOrder || 0}
                        </span>
                      </td>
                      <td style={{ padding: '20px 24px' }}>
                        <div style={{ display: 'flex', flexDirection: 'column', gap: '8px', minWidth: '180px' }}>
                          <StatusBadge
                            status={stockLevel === 'low' ? 'Critico' : stockLevel === 'medium' ? 'Attenzione' : 'OK'}
                            color={getStockColor(stockLevel)}
                          />
                          <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                            <div style={{
                              flex: 1,
                              height: '8px',
                              background: '#E5E7EB',
                              borderRadius: '4px',
                              overflow: 'hidden',
                              border: '2px solid #D1D5DB'
                            }}>
                              <div
                                className="progress-bar"
                                style={{
                                  height: '100%',
                                  width: `${percentage}%`,
                                  background: barColor,
                                  transition: 'width 1s cubic-bezier(0.16, 1, 0.3, 1)'
                                }}
                              ></div>
                            </div>
                            <span style={{
                              fontSize: '13px',
                              fontWeight: '700',
                              color: '#2D3142',
                              minWidth: '45px',
                              fontFamily: "'IBM Plex Sans', sans-serif"
                            }}>
                              {percentage}%
                            </span>
                          </div>
                        </div>
                      </td>
                      <td style={{ padding: '20px 24px' }}>
                        <button
                          onClick={() => handleEditClick(item)}
                          className="safety-button"
                          style={{
                            padding: '10px 20px',
                            background: 'linear-gradient(135deg, #FF6B35 0%, #F7931E 100%)',
                            color: 'white',
                            border: 'none',
                            borderRadius: '10px',
                            fontWeight: '700',
                            fontSize: '14px',
                            cursor: 'pointer',
                            boxShadow: '0 2px 8px rgba(255, 107, 53, 0.3)',
                            fontFamily: "'IBM Plex Sans', sans-serif"
                          }}
                        >
                          ✏️ Modifica
                        </button>
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </div>

        {/* Edit Modal */}
        {showEditModal && selectedItem && (
          <Modal
            isOpen={showEditModal}
            onClose={() => {
              setShowEditModal(false);
              setSelectedItem(null);
            }}
            title={`Modifica Inventario - ${selectedItem.ppeTypeName}`}
          >
            <div className="space-y-6">
              <div className="bg-blue-50 border-l-4 border-blue-500 p-4 rounded">
                <p className="text-sm font-medium text-gray-900">
                  <span className="font-bold">Tipo:</span> {selectedItem.ppeTypeName}
                </p>
                <p className="text-sm font-medium text-gray-900 mt-1">
                  <span className="font-bold">Taglia:</span> {selectedItem.size || 'Standard'}
                </p>
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div className="p-4 bg-gray-50 rounded-lg">
                  <p className="text-sm text-gray-600 mb-1">Disponibili</p>
                  <p className="text-2xl font-bold text-green-600">{selectedItem.quantityAvailable || 0}</p>
                </div>
                <div className="p-4 bg-gray-50 rounded-lg">
                  <p className="text-sm text-gray-600 mb-1">Assegnate</p>
                  <p className="text-2xl font-bold text-orange-600">{selectedItem.quantityAssigned || 0}</p>
                </div>
              </div>

              <div>
                <label className="block text-sm font-bold text-gray-900 mb-2">
                  Quantità in Magazzino
                </label>
                <input
                  type="number"
                  min="0"
                  value={editForm.quantityInStock}
                  onChange={(e) => setEditForm({ ...editForm, quantityInStock: parseInt(e.target.value) || 0 })}
                  className="w-full px-4 py-3 border-2 border-gray-300 rounded-lg focus:border-blue-500 focus:ring-2 focus:ring-blue-200 text-lg font-semibold"
                />
                <p className="text-xs text-gray-600 mt-1">Quantità totale fisica in magazzino</p>
              </div>

              <div>
                <label className="block text-sm font-bold text-gray-900 mb-2">
                  Quantità in Ordine
                </label>
                <input
                  type="number"
                  min="0"
                  value={editForm.quantityOnOrder}
                  onChange={(e) => setEditForm({ ...editForm, quantityOnOrder: parseInt(e.target.value) || 0 })}
                  className="w-full px-4 py-3 border-2 border-gray-300 rounded-lg focus:border-blue-500 focus:ring-2 focus:ring-blue-200 text-lg font-semibold"
                />
                <p className="text-xs text-gray-600 mt-1">Quantità ordinata ai fornitori</p>
              </div>

              <div className="flex gap-3 pt-4 border-t">
                <button
                  onClick={() => {
                    setShowEditModal(false);
                    setSelectedItem(null);
                  }}
                  className="flex-1 px-6 py-3 bg-gray-200 text-gray-800 rounded-lg hover:bg-gray-300 font-semibold transition-colors"
                >
                  Annulla
                </button>
                <button
                  onClick={handleSaveEdit}
                  className="flex-1 px-6 py-3 bg-blue-600 text-white rounded-lg hover:bg-blue-700 font-semibold transition-colors shadow-md"
                >
                  💾 Salva Modifiche
                </button>
              </div>
            </div>
          </Modal>
        )}
      </div>
    </div>
  );
};

export default PPEInventoryDashboard;
