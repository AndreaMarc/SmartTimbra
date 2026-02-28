import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { leaveService } from '../../services/leaveService';

const LeaveDashboard = () => {
  const navigate = useNavigate();
  const [dashboard, setDashboard] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    loadDashboard();
  }, []);

  const loadDashboard = async () => {
    try {
      setLoading(true);
      const data = await leaveService.getDashboard();
      setDashboard(data);
    } catch (err) {
      setError('Errore nel caricamento della dashboard');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleApprove = async (requestId) => {
    try {
      await leaveService.approveRequest(requestId);
      loadDashboard();
    } catch (err) {
      alert('Errore nell\'approvazione');
    }
  };

  const handleReject = async (requestId) => {
    const reason = prompt('Motivo rifiuto:');
    if (!reason) return;

    try {
      await leaveService.rejectRequest(requestId, reason);
      loadDashboard();
    } catch (err) {
      alert('Errore nel rifiuto');
    }
  };

  if (loading) {
    return (
      <div style={{
        minHeight: '100vh',
        background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        fontFamily: "'Inter', sans-serif"
      }}>
        <div style={{ fontSize: '18px', color: '#6B7280', fontWeight: '500' }}>Caricamento...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div style={{
        minHeight: '100vh',
        background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        fontFamily: "'Inter', sans-serif"
      }}>
        <div style={{
          padding: '20px 32px',
          background: '#FEE2E2',
          borderRadius: '12px',
          color: '#E63946',
          fontWeight: '600',
          fontSize: '14px',
          border: '2px solid #E63946'
        }}>
          {error}
        </div>
      </div>
    );
  }

  if (!dashboard) return null;

  return (
    <div style={{
      minHeight: '100vh',
      background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
      fontFamily: "'Inter', -apple-system, BlinkMacSystemFont, sans-serif"
    }}>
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

        .leave-header {
          animation: slideInFromTop 0.6s cubic-bezier(0.16, 1, 0.3, 1);
        }

        .stat-card {
          animation: fadeInScale 0.6s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          transition: all 0.2s ease;
        }

        .stat-card:nth-child(1) { animation-delay: 0.05s; }
        .stat-card:nth-child(2) { animation-delay: 0.1s; }
        .stat-card:nth-child(3) { animation-delay: 0.15s; }
        .stat-card:nth-child(4) { animation-delay: 0.2s; }

        .stat-card:hover {
          transform: translateY(-4px);
          box-shadow: 0 8px 24px rgba(102, 126, 234, 0.15) !important;
        }

        .section-card {
          animation: fadeInScale 0.6s cubic-bezier(0.16, 1, 0.3, 1) backwards;
        }

        .section-card:nth-child(5) { animation-delay: 0.25s; }
        .section-card:nth-child(6) { animation-delay: 0.3s; }
        .section-card:nth-child(7) { animation-delay: 0.35s; }
        .section-card:nth-child(8) { animation-delay: 0.4s; }
      `}</style>

      <div style={{ padding: '24px' }}>
        {/* Header */}
        <div className="leave-header" style={{ marginBottom: '24px' }}>
          <div style={{
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'space-between',
            flexWrap: 'wrap',
            gap: '16px'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
              <div style={{
                width: '48px',
                height: '48px',
                background: 'linear-gradient(135deg, #4CAF50 0%, #2E7D32 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '24px',
                boxShadow: '0 4px 16px rgba(76, 175, 80, 0.25)',
                border: '2px solid white'
              }}>
                📅
              </div>
              <div>
                <h1 style={{
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  fontSize: '28px',
                  fontWeight: '700',
                  color: '#2D3142',
                  letterSpacing: '-0.01em',
                  margin: 0,
                  lineHeight: 1.1
                }}>
                  Gestione Ferie e Permessi
                </h1>
                <p style={{
                  color: '#6B7280',
                  fontSize: '13px',
                  margin: '4px 0 0 0',
                  fontWeight: '500'
                }}>
                  Dashboard Richieste e Saldo
                </p>
              </div>
            </div>
            <button
              onClick={() => window.location.href = '/leave/request'}
              style={{
                padding: '10px 20px',
                background: 'linear-gradient(135deg, #4CAF50 0%, #2E7D32 100%)',
                color: 'white',
                border: 'none',
                borderRadius: '10px',
                fontWeight: '600',
                fontSize: '13px',
                cursor: 'pointer',
                boxShadow: '0 2px 8px rgba(76, 175, 80, 0.3)',
                fontFamily: "'Inter', sans-serif",
                display: 'flex',
                alignItems: 'center',
                gap: '8px',
                transition: 'all 0.2s'
              }}
              onMouseEnter={(e) => {
                e.target.style.transform = 'translateY(-2px)';
                e.target.style.boxShadow = '0 4px 12px rgba(76, 175, 80, 0.4)';
              }}
              onMouseLeave={(e) => {
                e.target.style.transform = 'translateY(0)';
                e.target.style.boxShadow = '0 2px 8px rgba(76, 175, 80, 0.3)';
              }}
            >
              <span style={{ fontSize: '16px' }}>➕</span>
              Nuova Richiesta
            </button>
          </div>
        </div>

        {/* KPI Cards */}
        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))',
          gap: '16px',
          marginBottom: '24px'
        }}>
          <div
            className="stat-card"
            onClick={() => navigate('/leave/requests?status=Pending')}
            style={{
              background: 'white',
              borderRadius: '16px',
              padding: '16px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
              cursor: 'pointer'
            }}
          >
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #F59E0B 0%, #D97706 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(245, 158, 11, 0.25)',
                flexShrink: 0
              }}>
                ⏳
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {dashboard.pendingRequestsCount}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  In Attesa
                </div>
              </div>
            </div>
          </div>

          <div
            className="stat-card"
            onClick={() => navigate('/leave/requests?status=Approved')}
            style={{
              background: 'white',
              borderRadius: '16px',
              padding: '16px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
              cursor: 'pointer'
            }}
          >
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #4CAF50 0%, #2E7D32 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(76, 175, 80, 0.25)',
                flexShrink: 0
              }}>
                ✅
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {dashboard.approvedThisMonthCount}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Approvate (mese)
                </div>
              </div>
            </div>
          </div>

          <div
            className="stat-card"
            style={{
              background: 'white',
              borderRadius: '16px',
              padding: '16px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
              cursor: 'default'
            }}
          >
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #3B82F6 0%, #1D4ED8 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(59, 130, 246, 0.25)',
                flexShrink: 0
              }}>
                🏖️
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {dashboard.averageLeaveBalance}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Giorni Ferie Medi
                </div>
              </div>
            </div>
          </div>

          <div
            className="stat-card"
            onClick={() => navigate('/leave/low-balance')}
            style={{
              background: 'white',
              borderRadius: '16px',
              padding: '16px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
              cursor: 'pointer'
            }}
          >
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #E63946 0%, #C5303C 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(230, 57, 70, 0.25)',
                flexShrink: 0
              }}>
                ⚠️
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {dashboard.lowBalanceCount}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Saldo Basso
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* My Balance */}
        {dashboard.myBalance && (
          <div
            className="section-card"
            style={{
              background: 'white',
              borderRadius: '16px',
              padding: '20px',
              marginBottom: '16px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
            }}
          >
            <h2 style={{
              fontSize: '18px',
              fontWeight: '700',
              color: '#2D3142',
              margin: '0 0 16px 0',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <span style={{ fontSize: '20px' }}>💼</span>
              Il Mio Saldo
            </h2>
            <div style={{
              display: 'grid',
              gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))',
              gap: '12px'
            }}>
              <div style={{
                padding: '12px',
                background: 'linear-gradient(135deg, #EEF2FF 0%, #E0E7FF 100%)',
                borderRadius: '12px',
                border: '2px solid #3B82F6'
              }}>
                <div style={{
                  fontSize: '11px',
                  color: '#6B7280',
                  fontWeight: '600',
                  marginBottom: '4px'
                }}>
                  Ferie Rimanenti
                </div>
                <div style={{
                  fontSize: '22px',
                  fontWeight: '700',
                  color: '#1D4ED8',
                  fontFamily: "'IBM Plex Sans', sans-serif"
                }}>
                  {dashboard.myBalance.vacationDaysRemaining} giorni
                </div>
              </div>

              <div style={{
                padding: '12px',
                background: 'linear-gradient(135deg, #FEF3C7 0%, #FDE68A 100%)',
                borderRadius: '12px',
                border: '2px solid #F59E0B'
              }}>
                <div style={{
                  fontSize: '11px',
                  color: '#6B7280',
                  fontWeight: '600',
                  marginBottom: '4px'
                }}>
                  ROL Rimanenti
                </div>
                <div style={{
                  fontSize: '22px',
                  fontWeight: '700',
                  color: '#D97706',
                  fontFamily: "'IBM Plex Sans', sans-serif"
                }}>
                  {dashboard.myBalance.rolHoursRemaining} ore
                </div>
              </div>

              <div style={{
                padding: '12px',
                background: 'linear-gradient(135deg, #D1FAE5 0%, #A7F3D0 100%)',
                borderRadius: '12px',
                border: '2px solid #4CAF50'
              }}>
                <div style={{
                  fontSize: '11px',
                  color: '#6B7280',
                  fontWeight: '600',
                  marginBottom: '4px'
                }}>
                  Permessi Rimanenti
                </div>
                <div style={{
                  fontSize: '22px',
                  fontWeight: '700',
                  color: '#2E7D32',
                  fontFamily: "'IBM Plex Sans', sans-serif"
                }}>
                  {dashboard.myBalance.permitHoursRemaining} ore
                </div>
              </div>
            </div>
          </div>
        )}

        {/* Pending Requests (for Managers) */}
        {dashboard.pendingRequests && dashboard.pendingRequests.length > 0 && (
          <div
            className="section-card"
            style={{
              background: 'white',
              borderRadius: '16px',
              padding: '20px',
              marginBottom: '16px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
            }}
          >
            <h2 style={{
              fontSize: '18px',
              fontWeight: '700',
              color: '#2D3142',
              margin: '0 0 16px 0',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <span style={{ fontSize: '20px' }}>📋</span>
              Richieste da Approvare
            </h2>
            <div style={{ overflowX: 'auto' }}>
              <table style={{
                width: '100%',
                borderCollapse: 'separate',
                borderSpacing: 0
              }}>
                <thead>
                  <tr style={{ background: '#F9FAFB' }}>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Dipendente
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Tipo
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Dal
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Al
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Giorni
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'right',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Azioni
                    </th>
                  </tr>
                </thead>
                <tbody>
                  {dashboard.pendingRequests.map(req => (
                    <tr
                      key={req.id}
                      style={{
                        borderBottom: '1px solid #F3F4F6',
                        transition: 'background 0.2s'
                      }}
                      onMouseEnter={(e) => e.currentTarget.style.background = '#F9FAFB'}
                      onMouseLeave={(e) => e.currentTarget.style.background = 'transparent'}
                    >
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        fontWeight: '600',
                        color: '#2D3142'
                      }}>
                        {req.employeeName}
                      </td>
                      <td style={{ padding: '12px' }}>
                        <span style={{
                          padding: '4px 10px',
                          background: req.leaveTypeColor || '#E5E7EB',
                          color: 'white',
                          fontSize: '11px',
                          fontWeight: '700',
                          borderRadius: '6px',
                          display: 'inline-block'
                        }}>
                          {req.leaveTypeName}
                        </span>
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        color: '#6B7280'
                      }}>
                        {new Date(req.startDate).toLocaleDateString('it-IT')}
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        color: '#6B7280'
                      }}>
                        {new Date(req.endDate).toLocaleDateString('it-IT')}
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        fontWeight: '600',
                        color: '#2D3142'
                      }}>
                        {req.totalDays}
                      </td>
                      <td style={{
                        padding: '12px',
                        textAlign: 'right'
                      }}>
                        <button
                          onClick={() => handleApprove(req.id)}
                          style={{
                            padding: '6px 12px',
                            background: 'linear-gradient(135deg, #4CAF50 0%, #2E7D32 100%)',
                            color: 'white',
                            border: 'none',
                            borderRadius: '6px',
                            fontSize: '11px',
                            fontWeight: '600',
                            cursor: 'pointer',
                            marginRight: '6px',
                            transition: 'all 0.2s'
                          }}
                          onMouseEnter={(e) => e.target.style.transform = 'translateY(-2px)'}
                          onMouseLeave={(e) => e.target.style.transform = 'translateY(0)'}
                        >
                          ✓ Approva
                        </button>
                        <button
                          onClick={() => handleReject(req.id)}
                          style={{
                            padding: '6px 12px',
                            background: 'linear-gradient(135deg, #E63946 0%, #C5303C 100%)',
                            color: 'white',
                            border: 'none',
                            borderRadius: '6px',
                            fontSize: '11px',
                            fontWeight: '600',
                            cursor: 'pointer',
                            transition: 'all 0.2s'
                          }}
                          onMouseEnter={(e) => e.target.style.transform = 'translateY(-2px)'}
                          onMouseLeave={(e) => e.target.style.transform = 'translateY(0)'}
                        >
                          ✗ Rifiuta
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* My Requests */}
        {dashboard.myRecentRequests && dashboard.myRecentRequests.length > 0 && (
          <div
            className="section-card"
            style={{
              background: 'white',
              borderRadius: '16px',
              padding: '20px',
              marginBottom: '16px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
            }}
          >
            <h2 style={{
              fontSize: '18px',
              fontWeight: '700',
              color: '#2D3142',
              margin: '0 0 16px 0',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <span style={{ fontSize: '20px' }}>📝</span>
              Le Mie Richieste Recenti
            </h2>
            <div style={{ overflowX: 'auto' }}>
              <table style={{
                width: '100%',
                borderCollapse: 'separate',
                borderSpacing: 0
              }}>
                <thead>
                  <tr style={{ background: '#F9FAFB' }}>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Tipo
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Dal
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Al
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Giorni
                    </th>
                    <th style={{
                      padding: '10px 12px',
                      textAlign: 'left',
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#6B7280',
                      borderBottom: '2px solid #E5E7EB',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      Stato
                    </th>
                  </tr>
                </thead>
                <tbody>
                  {dashboard.myRecentRequests.map(req => (
                    <tr
                      key={req.id}
                      style={{
                        borderBottom: '1px solid #F3F4F6',
                        transition: 'background 0.2s'
                      }}
                      onMouseEnter={(e) => e.currentTarget.style.background = '#F9FAFB'}
                      onMouseLeave={(e) => e.currentTarget.style.background = 'transparent'}
                    >
                      <td style={{ padding: '12px' }}>
                        <span style={{
                          padding: '4px 10px',
                          background: req.leaveTypeColor || '#E5E7EB',
                          color: 'white',
                          fontSize: '11px',
                          fontWeight: '700',
                          borderRadius: '6px',
                          display: 'inline-block'
                        }}>
                          {req.leaveTypeName}
                        </span>
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        color: '#6B7280'
                      }}>
                        {new Date(req.startDate).toLocaleDateString('it-IT')}
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        color: '#6B7280'
                      }}>
                        {new Date(req.endDate).toLocaleDateString('it-IT')}
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        fontWeight: '600',
                        color: '#2D3142'
                      }}>
                        {req.totalDays}
                      </td>
                      <td style={{ padding: '12px' }}>
                        <span style={{
                          padding: '4px 10px',
                          background: req.status === 'Approved' ? '#D1FAE5' :
                                     req.status === 'Rejected' ? '#FEE2E2' :
                                     req.status === 'Pending' ? '#FEF3C7' : '#F3F4F6',
                          color: req.status === 'Approved' ? '#065F46' :
                                req.status === 'Rejected' ? '#991B1B' :
                                req.status === 'Pending' ? '#92400E' : '#6B7280',
                          fontSize: '11px',
                          fontWeight: '700',
                          borderRadius: '6px',
                          display: 'inline-block',
                          border: `2px solid ${
                            req.status === 'Approved' ? '#4CAF50' :
                            req.status === 'Rejected' ? '#E63946' :
                            req.status === 'Pending' ? '#F59E0B' : '#9CA3AF'
                          }`
                        }}>
                          {req.status}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* Upcoming Holidays */}
        {dashboard.upcomingHolidays && dashboard.upcomingHolidays.length > 0 && (
          <div
            className="section-card"
            style={{
              background: 'white',
              borderRadius: '16px',
              padding: '20px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
            }}
          >
            <h2 style={{
              fontSize: '18px',
              fontWeight: '700',
              color: '#2D3142',
              margin: '0 0 16px 0',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <span style={{ fontSize: '20px' }}>🎉</span>
              Prossime Festività
            </h2>
            <div style={{
              display: 'grid',
              gridTemplateColumns: 'repeat(auto-fill, minmax(140px, 1fr))',
              gap: '12px'
            }}>
              {dashboard.upcomingHolidays.map(holiday => (
                <div
                  key={holiday.id}
                  style={{
                    padding: '12px',
                    background: 'linear-gradient(135deg, #EEF2FF 0%, #E0E7FF 100%)',
                    borderRadius: '12px',
                    border: '2px solid #667EEA',
                    textAlign: 'center'
                  }}
                >
                  <div style={{
                    fontSize: '20px',
                    fontWeight: '700',
                    color: '#5568D3',
                    marginBottom: '4px',
                    fontFamily: "'IBM Plex Sans', sans-serif"
                  }}>
                    {new Date(holiday.date).toLocaleDateString('it-IT', {
                      day: 'numeric',
                      month: 'short'
                    })}
                  </div>
                  <div style={{
                    fontSize: '11px',
                    color: '#6B7280',
                    fontWeight: '600'
                  }}>
                    {holiday.name}
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default LeaveDashboard;
