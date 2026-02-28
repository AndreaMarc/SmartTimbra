import { useState, useEffect } from 'react';
import ppeRequestsApi from '../../services/api/ppeRequests';
import { LoadingSpinner } from '../../components/ui/LoadingSpinner';
import { ErrorMessage } from '../../components/ui/ErrorMessage';
import StatusBadge from '../../components/ui/StatusBadge';
import { Modal } from '../../components/ui/Modal';
import { useAuth } from '../../context/AuthContext';
import PPERequestForm from '../../components/safety/PPERequestForm';

const PPERequestsDashboard = () => {
  const { user } = useAuth();
  const [requests, setRequests] = useState([]);
  const [statistics, setStatistics] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [selectedRequest, setSelectedRequest] = useState(null);
  const [showNewRequestModal, setShowNewRequestModal] = useState(false);
  const [filterStatus, setFilterStatus] = useState('');

  const isAdminOrManager = ['Admin', 'Manager'].includes(user?.role);

  useEffect(() => {
    loadRequests();
    if (isAdminOrManager) {
      loadStatistics();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [filterStatus]);

  const loadRequests = async () => {
    try {
      setLoading(true);
      const data = isAdminOrManager
        ? await ppeRequestsApi.getAllRequests(filterStatus || null)
        : await ppeRequestsApi.getMyRequests();
      setRequests(data);
      setError(null);
    } catch (err) {
      setError('Errore nel caricamento delle richieste: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const loadStatistics = async () => {
    try {
      const stats = await ppeRequestsApi.getStatistics();
      setStatistics(stats);
    } catch (err) {
      console.error('Error loading statistics:', err);
    }
  };

  const handleApprove = async (id) => {
    if (!window.confirm('Vuoi approvare questa richiesta?')) return;
    try {
      await ppeRequestsApi.approveRequest(id, { approvalNotes: 'Approvato' });
      loadRequests();
      loadStatistics();
    } catch (err) {
      alert('Errore: ' + err.message);
    }
  };

  const handleReject = async (id) => {
    const reason = prompt('Motivo del rifiuto:');
    if (!reason) return;
    try {
      await ppeRequestsApi.rejectRequest(id, { rejectionReason: reason });
      loadRequests();
      loadStatistics();
    } catch (err) {
      alert('Errore: ' + err.message);
    }
  };

  const handleFulfill = async (id) => {
    if (!window.confirm('Segnare come consegnata?')) return;
    try {
      await ppeRequestsApi.fulfillRequest(id, { fulfillmentNotes: 'Consegnato' });
      loadRequests();
      loadStatistics();
    } catch (err) {
      alert('Errore: ' + err.message);
    }
  };

  const getStatusColor = (status) => {
    const colors = {
      Pending: 'yellow',
      Approved: 'blue',
      Rejected: 'red',
      Fulfilled: 'green',
      Cancelled: 'gray'
    };
    return colors[status] || 'gray';
  };

  const getStatusIcon = (status) => {
    const icons = {
      Pending: '⏳',
      Approved: '✅',
      Rejected: '❌',
      Fulfilled: '📦',
      Cancelled: '🚫'
    };
    return icons[status] || '📋';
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
          .stat-card:nth-child(5) { animation-delay: 0.3s; }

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

          .filter-section {
            backdrop-filter: blur(10px);
            background: rgba(255, 255, 255, 0.9);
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
        `}</style>

        {/* Header */}
        <div className="safety-header flex justify-between items-start mb-8">
          <div>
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
                🦺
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
                  Richieste DPI
                </h1>
                <p style={{
                  color: '#6B7280',
                  fontSize: '16px',
                  margin: '4px 0 0 0',
                  fontWeight: '500'
                }}>
                  Gestione Dispositivi di Protezione Individuale
                </p>
              </div>
            </div>
          </div>
          <button
            onClick={() => setShowNewRequestModal(true)}
            className="safety-button"
            style={{
              padding: '16px 32px',
              background: 'linear-gradient(135deg, #FF6B35 0%, #F7931E 100%)',
              color: 'white',
              border: 'none',
              borderRadius: '12px',
              fontWeight: '700',
              fontSize: '16px',
              cursor: 'pointer',
              boxShadow: '0 4px 16px rgba(255, 107, 53, 0.3)',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '10px'
            }}
          >
            <span style={{ fontSize: '20px' }}>➕</span>
            Nuova Richiesta
          </button>
        </div>

        {/* Statistics for Admin/Manager */}
        {isAdminOrManager && statistics && (
          <div className="grid grid-cols-1 md:grid-cols-5 gap-6 mb-8">
            {[
              { label: 'Totali', value: statistics.totalRequests, icon: '📋', color: '#6B7280', bg: '#F3F4F6' },
              { label: 'In Attesa', value: statistics.pendingRequests, icon: '⏳', color: '#F59E0B', bg: '#FEF3C7' },
              { label: 'Approvate', value: statistics.approvedRequests, icon: '✅', color: '#3B82F6', bg: '#DBEAFE' },
              { label: 'Consegnate', value: statistics.fulfilledRequests, icon: '📦', color: '#4CAF50', bg: '#D1FAE5' },
              { label: 'Rifiutate', value: statistics.rejectedRequests, icon: '❌', color: '#E63946', bg: '#FEE2E2' }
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
        )}

        {/* Filters */}
        <div
          className="filter-section"
          style={{
            borderRadius: '16px',
            padding: '20px 24px',
            marginBottom: '24px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.05)'
          }}
        >
          <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', flexWrap: 'wrap', gap: '16px' }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
              <label style={{
                fontSize: '15px',
                fontWeight: '600',
                color: '#2D3142',
                fontFamily: "'IBM Plex Sans', sans-serif"
              }}>
                Filtra per stato:
              </label>
              <select
                value={filterStatus}
                onChange={(e) => setFilterStatus(e.target.value)}
                style={{
                  padding: '12px 20px',
                  border: '2px solid #FF6B35',
                  borderRadius: '10px',
                  fontSize: '15px',
                  fontWeight: '600',
                  color: '#2D3142',
                  background: 'white',
                  cursor: 'pointer',
                  fontFamily: "'Inter', sans-serif",
                  outline: 'none',
                  boxShadow: '0 2px 4px rgba(255, 107, 53, 0.1)'
                }}
              >
                <option value="">Tutti gli stati</option>
                <option value="Pending">⏳ In Attesa</option>
                <option value="Approved">✅ Approvate</option>
                <option value="Fulfilled">📦 Consegnate</option>
                <option value="Rejected">❌ Rifiutate</option>
                <option value="Cancelled">🚫 Annullate</option>
              </select>
            </div>
            <div style={{
              fontSize: '14px',
              fontWeight: '600',
              color: '#6B7280',
              padding: '8px 16px',
              background: '#F3F4F6',
              borderRadius: '8px'
            }}>
              {requests.length} richieste trovate
            </div>
          </div>
        </div>

        {/* Requests Table */}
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
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>ID</th>
                {isAdminOrManager && <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>UTENTE</th>}
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>TIPO DPI</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>TAGLIA</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>QTÀ</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>STATO</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>DATA</th>
                <th style={{ padding: '20px 24px', textAlign: 'left', fontWeight: '700', fontSize: '13px', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>AZIONI</th>
              </tr>
            </thead>
            <tbody>
              {requests.length === 0 ? (
                <tr>
                  <td colSpan={isAdminOrManager ? "8" : "7"} style={{ padding: '60px 24px', textAlign: 'center' }}>
                    <div style={{ fontSize: '80px', marginBottom: '16px', opacity: 0.3 }}>📭</div>
                    <p style={{ fontSize: '20px', fontWeight: '600', color: '#2D3142', margin: '0 0 8px 0', fontFamily: "'IBM Plex Sans', sans-serif" }}>
                      Nessuna richiesta trovata
                    </p>
                    <p style={{ color: '#6B7280', fontSize: '15px', margin: 0 }}>
                      Non ci sono richieste DPI con i filtri selezionati
                    </p>
                  </td>
                </tr>
              ) : (
                requests.map((req, idx) => (
                  <tr
                    key={req.id}
                    className="table-row-hover data-row"
                    style={{
                      borderBottom: '2px solid #F3F4F6',
                      background: idx % 2 === 0 ? 'white' : '#F9FAFB',
                      animationDelay: `${idx * 0.03}s`
                    }}
                  >
                    <td style={{ padding: '20px 24px' }}>
                      <span style={{
                        fontWeight: '700',
                        color: '#FF6B35',
                        fontSize: '15px',
                        fontFamily: "'IBM Plex Sans', sans-serif"
                      }}>
                        #{req.id}
                      </span>
                    </td>
                    {isAdminOrManager && (
                      <td style={{ padding: '20px 24px' }}>
                        <span style={{ fontWeight: '600', color: '#2D3142', fontSize: '15px' }}>{req.userName}</span>
                      </td>
                    )}
                    <td style={{ padding: '20px 24px' }}>
                      <span style={{ fontWeight: '600', color: '#2D3142', fontSize: '15px' }}>{req.ppeTypeName}</span>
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
                        {req.requestedSize || 'N/A'}
                      </span>
                    </td>
                    <td style={{ padding: '20px 24px' }}>
                      <span style={{ fontSize: '18px', fontWeight: '700', color: '#2D3142', fontFamily: "'IBM Plex Sans', sans-serif" }}>
                        {req.quantity}
                      </span>
                    </td>
                    <td style={{ padding: '20px 24px' }}>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                        <span style={{ fontSize: '20px' }}>{getStatusIcon(req.status)}</span>
                        <StatusBadge status={req.status} color={getStatusColor(req.status)} />
                      </div>
                    </td>
                    <td style={{ padding: '20px 24px' }}>
                      <span style={{ fontSize: '14px', color: '#6B7280', fontWeight: '500' }}>
                        {new Date(req.requestDate).toLocaleDateString('it-IT')}
                      </span>
                    </td>
                    <td style={{ padding: '20px 24px' }}>
                      <div style={{ display: 'flex', gap: '8px', flexWrap: 'wrap' }}>
                        <button
                          onClick={() => setSelectedRequest(req)}
                          className="safety-button"
                          style={{
                            padding: '8px 16px',
                            background: '#F3F4F6',
                            color: '#2D3142',
                            border: '2px solid #E5E7EB',
                            borderRadius: '8px',
                            fontWeight: '600',
                            fontSize: '13px',
                            cursor: 'pointer'
                          }}
                        >
                          👁️ Dettagli
                        </button>
                        {isAdminOrManager && req.status === 'Pending' && (
                          <>
                            <button
                              onClick={() => handleApprove(req.id)}
                              className="safety-button"
                              style={{
                                padding: '8px 16px',
                                background: '#D1FAE5',
                                color: '#065F46',
                                border: '2px solid #4CAF50',
                                borderRadius: '8px',
                                fontWeight: '600',
                                fontSize: '13px',
                                cursor: 'pointer'
                              }}
                            >
                              ✅ Approva
                            </button>
                            <button
                              onClick={() => handleReject(req.id)}
                              className="safety-button"
                              style={{
                                padding: '8px 16px',
                                background: '#FEE2E2',
                                color: '#991B1B',
                                border: '2px solid #E63946',
                                borderRadius: '8px',
                                fontWeight: '600',
                                fontSize: '13px',
                                cursor: 'pointer'
                              }}
                            >
                              ❌ Rifiuta
                            </button>
                          </>
                        )}
                        {isAdminOrManager && req.status === 'Approved' && (
                          <button
                            onClick={() => handleFulfill(req.id)}
                            className="safety-button"
                            style={{
                              padding: '8px 16px',
                              background: '#DBEAFE',
                              color: '#1E40AF',
                              border: '2px solid #3B82F6',
                              borderRadius: '8px',
                              fontWeight: '600',
                              fontSize: '13px',
                              cursor: 'pointer'
                            }}
                          >
                            📦 Consegna
                            </button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>

        {/* Request Detail Modal */}
        {selectedRequest && (
          <Modal
            isOpen={!!selectedRequest}
            onClose={() => setSelectedRequest(null)}
            title={`Dettagli Richiesta #${selectedRequest.id}`}
          >
            <div className="space-y-4">
              <div className="grid grid-cols-2 gap-4">
                <div className="p-4 bg-blue-50 rounded-lg border-l-4 border-blue-500">
                  <p className="text-sm text-gray-600 mb-1">ID Richiesta</p>
                  <p className="text-xl font-bold text-gray-900">#{selectedRequest.id}</p>
                </div>
                <div className="p-4 bg-gray-50 rounded-lg">
                  <p className="text-sm text-gray-600 mb-1">Stato</p>
                  <div className="flex items-center gap-2 mt-1">
                    <span className="text-2xl">{getStatusIcon(selectedRequest.status)}</span>
                    <StatusBadge status={selectedRequest.status} color={getStatusColor(selectedRequest.status)} />
                  </div>
                </div>
              </div>

              <div className="p-4 bg-gray-50 rounded-lg">
                <p className="text-sm font-bold text-gray-900 mb-2">Informazioni DPI</p>
                <div className="space-y-2">
                  <p className="text-gray-900"><span className="font-semibold">Tipo:</span> {selectedRequest.ppeTypeName}</p>
                  <p className="text-gray-900"><span className="font-semibold">Taglia:</span> {selectedRequest.requestedSize || 'N/A'}</p>
                  <p className="text-gray-900"><span className="font-semibold">Quantità:</span> {selectedRequest.quantity}</p>
                </div>
              </div>

              {selectedRequest.urgency && (
                <div className="p-4 bg-yellow-50 rounded-lg border-l-4 border-yellow-500">
                  <p className="text-sm font-bold text-gray-900 mb-1">Urgenza</p>
                  <StatusBadge
                    status={selectedRequest.urgency}
                    color={selectedRequest.urgency === 'High' ? 'red' : selectedRequest.urgency === 'Medium' ? 'yellow' : 'green'}
                  />
                </div>
              )}

              {selectedRequest.reason && (
                <div className="p-4 bg-gray-50 rounded-lg">
                  <p className="text-sm font-bold text-gray-900 mb-2">Motivazione</p>
                  <p className="text-gray-700">{selectedRequest.reason}</p>
                </div>
              )}

              <div className="p-4 bg-gray-50 rounded-lg">
                <p className="text-sm font-bold text-gray-900 mb-2">Timeline</p>
                <div className="space-y-2 text-sm">
                  <p className="text-gray-700">
                    <span className="font-semibold">Richiesta:</span> {new Date(selectedRequest.requestDate).toLocaleString('it-IT')}
                  </p>
                  {selectedRequest.approvalDate && (
                    <p className="text-gray-700">
                      <span className="font-semibold">Approvazione:</span> {new Date(selectedRequest.approvalDate).toLocaleString('it-IT')}
                    </p>
                  )}
                </div>
              </div>

              {selectedRequest.approvalNotes && (
                <div className="p-4 bg-green-50 rounded-lg border-l-4 border-green-500">
                  <p className="text-sm font-bold text-gray-900 mb-1">Note Approvazione</p>
                  <p className="text-gray-700">{selectedRequest.approvalNotes}</p>
                </div>
              )}

              {selectedRequest.rejectionReason && (
                <div className="p-4 bg-red-50 rounded-lg border-l-4 border-red-500">
                  <p className="text-sm font-bold text-gray-900 mb-1">Motivo Rifiuto</p>
                  <p className="text-gray-700">{selectedRequest.rejectionReason}</p>
                </div>
              )}
            </div>
          </Modal>
        )}

        {/* New Request Modal */}
        {showNewRequestModal && (
          <Modal
            isOpen={showNewRequestModal}
            onClose={() => setShowNewRequestModal(false)}
            title="Nuova Richiesta DPI"
          >
            <PPERequestForm
              onSuccess={() => {
                setShowNewRequestModal(false);
                loadRequests();
                if (isAdminOrManager) loadStatistics();
              }}
              onCancel={() => setShowNewRequestModal(false)}
            />
          </Modal>
        )}
      </div>
    </div>
  );
};

export default PPERequestsDashboard;
