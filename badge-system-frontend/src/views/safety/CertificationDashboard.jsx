import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { certificationService } from '../../services/certificationService';

function CertificationDashboard() {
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
      const data = await certificationService.getDashboard();
      setDashboard(data);
      setError(null);
    } catch (err) {
      console.error('Error loading certification dashboard:', err);
      setError('Errore nel caricamento della dashboard certificazioni');
    } finally {
      setLoading(false);
    }
  };

  const formatDate = (date) => {
    return new Date(date).toLocaleDateString('it-IT');
  };

  const getStatusBadge = (status) => {
    const statusConfig = {
      'Valid': { label: 'Valida', bg: '#D1FAE5', color: '#065F46', border: '#4CAF50' },
      'Expired': { label: 'Scaduta', bg: '#FEE2E2', color: '#991B1B', border: '#E63946' },
      'Suspended': { label: 'Sospesa', bg: '#FEF3C7', color: '#92400E', border: '#F59E0B' },
      'Revoked': { label: 'Revocata', bg: '#FEE2E2', color: '#991B1B', border: '#E63946' },
      'PendingRenewal': { label: 'In Rinnovo', bg: '#DBEAFE', color: '#1E40AF', border: '#3B82F6' }
    };
    const config = statusConfig[status] || { label: status, bg: '#F3F4F6', color: '#6B7280', border: '#9CA3AF' };

    return (
      <span style={{
        padding: '6px 12px',
        background: config.bg,
        color: config.color,
        borderRadius: '8px',
        fontSize: '13px',
        fontWeight: '700',
        border: `2px solid ${config.border}`,
        fontFamily: "'IBM Plex Sans', sans-serif"
      }}>
        {config.label}
      </span>
    );
  };

  const getComplianceBadge = (rate) => {
    const config = rate >= 90
      ? { bg: '#D1FAE5', color: '#065F46', border: '#4CAF50', icon: '✓' }
      : rate >= 70
      ? { bg: '#FEF3C7', color: '#92400E', border: '#F59E0B', icon: '⚠' }
      : { bg: '#FEE2E2', color: '#991B1B', border: '#E63946', icon: '✗' };

    return (
      <span style={{
        padding: '6px 14px',
        background: config.bg,
        color: config.color,
        borderRadius: '8px',
        fontSize: '14px',
        fontWeight: '700',
        border: `2px solid ${config.border}`,
        fontFamily: "'IBM Plex Sans', sans-serif",
        display: 'inline-flex',
        alignItems: 'center',
        gap: '6px'
      }}>
        {config.icon} {rate}%
      </span>
    );
  };

  if (loading) {
    return (
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', minHeight: '400px' }}>
        <div style={{ textAlign: 'center' }}>
          <div style={{ fontSize: '48px', marginBottom: '16px' }}>⏳</div>
          <p style={{ color: '#6B7280', fontWeight: '600' }}>Caricamento dashboard certificazioni...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', minHeight: '400px' }}>
        <div style={{
          background: '#FEE2E2',
          border: '3px solid #E63946',
          borderRadius: '16px',
          padding: '32px',
          textAlign: 'center',
          maxWidth: '500px'
        }}>
          <div style={{ fontSize: '64px', marginBottom: '16px' }}>⚠️</div>
          <p style={{ fontSize: '18px', fontWeight: '700', color: '#991B1B', marginBottom: '16px' }}>{error}</p>
          <button
            onClick={loadDashboard}
            style={{
              padding: '12px 24px',
              background: '#E63946',
              color: 'white',
              border: 'none',
              borderRadius: '10px',
              fontWeight: '700',
              cursor: 'pointer',
              fontSize: '15px'
            }}
          >
            Riprova
          </button>
        </div>
      </div>
    );
  }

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

          .stat-card:nth-child(1) { animation-delay: 0.05s; }
          .stat-card:nth-child(2) { animation-delay: 0.1s; }
          .stat-card:nth-child(3) { animation-delay: 0.15s; }
          .stat-card:nth-child(4) { animation-delay: 0.2s; }
          .stat-card:nth-child(5) { animation-delay: 0.25s; }
          .stat-card:nth-child(6) { animation-delay: 0.3s; }

          .section-card {
            animation: slideInFromLeft 0.5s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          }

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

          .diagonal-stripes {
            background-image: repeating-linear-gradient(
              45deg,
              transparent,
              transparent 10px,
              rgba(0,0,0,0.02) 10px,
              rgba(0,0,0,0.02) 20px
            );
          }

          .table-row:hover {
            transform: translateX(2px);
            transition: all 0.2s ease;
          }
        `}</style>

        {/* Header */}
        <div className="safety-header mb-8">
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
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
                🎓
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
                  Dashboard Certificazioni
                </h1>
                <p style={{
                  color: '#6B7280',
                  fontSize: '16px',
                  margin: '4px 0 0 0',
                  fontWeight: '500'
                }}>
                  Gestione e Monitoraggio Certificazioni Dipendenti
                </p>
              </div>
            </div>
            <div style={{ display: 'flex', gap: '12px' }}>
              <button
                className="safety-button"
                onClick={() => navigate('/safety/certifications/types')}
                style={{
                  padding: '14px 24px',
                  background: 'white',
                  color: '#2D3142',
                  border: '2px solid #E5E7EB',
                  borderRadius: '12px',
                  fontWeight: '700',
                  fontSize: '15px',
                  cursor: 'pointer',
                  fontFamily: "'IBM Plex Sans', sans-serif"
                }}
              >
                Gestisci Tipologie
              </button>
              <button
                className="safety-button"
                onClick={() => navigate('/safety/certifications')}
                style={{
                  padding: '14px 24px',
                  background: 'linear-gradient(135deg, #FF6B35 0%, #F7931E 100%)',
                  color: 'white',
                  border: 'none',
                  borderRadius: '12px',
                  fontWeight: '700',
                  fontSize: '15px',
                  cursor: 'pointer',
                  boxShadow: '0 4px 16px rgba(255, 107, 53, 0.3)',
                  fontFamily: "'IBM Plex Sans', sans-serif"
                }}
              >
                Gestisci Certificazioni
              </button>
            </div>
          </div>
        </div>

        {/* Stats Cards */}
        <div className="grid grid-cols-1 md:grid-cols-6 gap-4 mb-8">
          {[
            { label: 'Certificazioni Totali', value: dashboard.totalCertifications, icon: '📋', color: '#6B7280', bg: '#F3F4F6' },
            { label: 'Valide', value: dashboard.validCertifications, icon: '✅', color: '#4CAF50', bg: '#D1FAE5' },
            { label: 'In Scadenza', value: dashboard.expiringCertifications, icon: '⏰', color: '#F59E0B', bg: '#FEF3C7' },
            { label: 'Scadute', value: dashboard.expiredCertifications, icon: '❌', color: '#E63946', bg: '#FEE2E2' },
            { label: 'Dipendenti', value: dashboard.totalEmployees, icon: '👥', color: '#3B82F6', bg: '#DBEAFE' },
            { label: 'Tipologie', value: dashboard.totalTypes, icon: '📚', color: '#8B5CF6', bg: '#EDE9FE' }
          ].map((stat, index) => (
            <div
              key={index}
              className="stat-card diagonal-stripes"
              style={{
                background: stat.bg,
                borderRadius: '14px',
                padding: '20px',
                borderLeft: `5px solid ${stat.color}`,
                boxShadow: '0 2px 8px rgba(0,0,0,0.08)',
                transition: 'transform 0.2s',
                cursor: 'pointer'
              }}
              onMouseEnter={(e) => e.currentTarget.style.transform = 'translateY(-3px)'}
              onMouseLeave={(e) => e.currentTarget.style.transform = 'translateY(0)'}
            >
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                <div style={{ flex: 1 }}>
                  <p style={{
                    fontSize: '11px',
                    fontWeight: '700',
                    color: '#6B7280',
                    textTransform: 'uppercase',
                    letterSpacing: '0.05em',
                    margin: '0 0 6px 0'
                  }}>
                    {stat.label}
                  </p>
                  <p style={{
                    fontSize: '28px',
                    fontWeight: '700',
                    color: '#2D3142',
                    margin: 0,
                    fontFamily: "'IBM Plex Sans', sans-serif"
                  }}>
                    {stat.value}
                  </p>
                </div>
                <div style={{ fontSize: '32px', opacity: 0.8 }}>{stat.icon}</div>
              </div>
            </div>
          ))}
        </div>

        {/* Compliance by Type */}
        {dashboard.complianceByType && dashboard.complianceByType.length > 0 && (
          <div
            className="section-card"
            style={{
              background: 'white',
              borderRadius: '20px',
              overflow: 'hidden',
              boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
              border: '2px solid #E5E7EB',
              marginBottom: '24px',
              animationDelay: '0.4s'
            }}
          >
            <div style={{
              padding: '24px 32px',
              borderBottom: '2px solid #F3F4F6',
              background: 'linear-gradient(135deg, #F9FAFB 0%, #F3F4F6 100%)'
            }}>
              <h2 style={{
                fontSize: '22px',
                fontWeight: '700',
                color: '#2D3142',
                margin: 0,
                fontFamily: "'IBM Plex Sans', sans-serif",
                display: 'flex',
                alignItems: 'center',
                gap: '10px'
              }}>
                <span style={{ fontSize: '26px' }}>📊</span>
                Conformità per Tipologia
              </h2>
            </div>
            <div style={{ overflow: 'auto' }}>
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead>
                  <tr style={{ background: 'linear-gradient(135deg, #2D3142 0%, #1a1d2e 100%)', color: 'white' }}>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>TIPOLOGIA</th>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>CATEGORIA</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>OBBLIGATORIO</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>TOT. DIP.</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>CON CERT.</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>VALIDE</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>SCADUTE</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em', fontFamily: "'IBM Plex Sans', sans-serif" }}>CONFORMITÀ</th>
                  </tr>
                </thead>
                <tbody>
                  {dashboard.complianceByType.map((item, idx) => (
                    <tr
                      key={item.certificationTypeId}
                      className="table-row"
                      style={{
                        borderBottom: '2px solid #F3F4F6',
                        background: idx % 2 === 0 ? 'white' : '#F9FAFB'
                      }}
                    >
                      <td style={{ padding: '18px 24px' }}>
                        <span style={{ fontWeight: '700', color: '#2D3142', fontSize: '15px', fontFamily: "'IBM Plex Sans', sans-serif" }}>
                          {item.certificationTypeName}
                        </span>
                      </td>
                      <td style={{ padding: '18px 24px' }}>
                        <span style={{
                          padding: '5px 12px',
                          background: '#DBEAFE',
                          color: '#1E40AF',
                          borderRadius: '6px',
                          fontSize: '13px',
                          fontWeight: '600'
                        }}>
                          {item.category}
                        </span>
                      </td>
                      <td style={{ padding: '18px 24px', textAlign: 'center' }}>
                        {item.isMandatory ? (
                          <span style={{ color: '#E63946', fontWeight: '700', fontSize: '18px' }}>⚠️ Sì</span>
                        ) : (
                          <span style={{ color: '#6B7280', fontSize: '14px', fontWeight: '600' }}>No</span>
                        )}
                      </td>
                      <td style={{ padding: '18px 24px', textAlign: 'center', fontWeight: '700', fontSize: '16px', color: '#2D3142', fontFamily: "'IBM Plex Sans', sans-serif" }}>{item.totalEmployees}</td>
                      <td style={{ padding: '18px 24px', textAlign: 'center', fontWeight: '700', fontSize: '16px', color: '#3B82F6', fontFamily: "'IBM Plex Sans', sans-serif" }}>{item.employeesWithCertification}</td>
                      <td style={{ padding: '18px 24px', textAlign: 'center', fontWeight: '700', fontSize: '16px', color: '#4CAF50', fontFamily: "'IBM Plex Sans', sans-serif" }}>{item.validCertifications}</td>
                      <td style={{ padding: '18px 24px', textAlign: 'center', fontWeight: '700', fontSize: '16px', color: '#E63946', fontFamily: "'IBM Plex Sans', sans-serif" }}>{item.expiredCertifications}</td>
                      <td style={{ padding: '18px 24px', textAlign: 'center' }}>{getComplianceBadge(item.complianceRate)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* Expiring Certifications */}
        {dashboard.expiringCertificationsList && dashboard.expiringCertificationsList.length > 0 && (
          <div
            className="section-card"
            style={{
              background: 'white',
              borderRadius: '20px',
              overflow: 'hidden',
              boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
              border: '2px solid #F59E0B',
              marginBottom: '24px',
              animationDelay: '0.5s'
            }}
          >
            <div style={{
              padding: '24px 32px',
              borderBottom: '2px solid #FEF3C7',
              background: 'linear-gradient(135deg, #FEF3C7 0%, #FDE68A 100%)'
            }}>
              <h2 style={{
                fontSize: '22px',
                fontWeight: '700',
                color: '#92400E',
                margin: 0,
                fontFamily: "'IBM Plex Sans', sans-serif",
                display: 'flex',
                alignItems: 'center',
                gap: '10px'
              }}>
                <span style={{ fontSize: '26px' }}>⏰</span>
                Certificazioni in Scadenza (prossimi 30 giorni)
                <span style={{
                  marginLeft: 'auto',
                  padding: '6px 14px',
                  background: '#F59E0B',
                  color: 'white',
                  borderRadius: '10px',
                  fontSize: '16px'
                }}>
                  {dashboard.expiringCertificationsList.length}
                </span>
              </h2>
            </div>
            <div style={{ overflow: 'auto', maxHeight: '400px' }}>
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead style={{ position: 'sticky', top: 0, zIndex: 1 }}>
                  <tr style={{ background: 'linear-gradient(135deg, #2D3142 0%, #1a1d2e 100%)', color: 'white' }}>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>DIPENDENTE</th>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>CERTIFICAZIONE</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>SCADENZA</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>GIORNI RIM.</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>STATO</th>
                  </tr>
                </thead>
                <tbody>
                  {dashboard.expiringCertificationsList.map((cert, idx) => (
                    <tr
                      key={cert.id}
                      className="table-row"
                      style={{
                        borderBottom: '2px solid #F3F4F6',
                        background: idx % 2 === 0 ? 'white' : '#FFFBEB'
                      }}
                    >
                      <td style={{ padding: '16px 24px' }}>
                        <div>
                          <div style={{ fontWeight: '700', color: '#2D3142', fontSize: '15px' }}>{cert.userFullName}</div>
                          <div style={{ fontSize: '13px', color: '#6B7280', marginTop: '2px' }}>{cert.departmentName || '-'}</div>
                        </div>
                      </td>
                      <td style={{ padding: '16px 24px' }}>
                        <div>
                          <div style={{ fontWeight: '600', color: '#2D3142' }}>{cert.certificationTypeName}</div>
                          <div style={{
                            marginTop: '4px',
                            padding: '3px 8px',
                            background: '#DBEAFE',
                            color: '#1E40AF',
                            borderRadius: '4px',
                            fontSize: '11px',
                            fontWeight: '600',
                            display: 'inline-block'
                          }}>
                            {cert.certificationTypeCategory}
                          </div>
                        </div>
                      </td>
                      <td style={{ padding: '16px 24px', textAlign: 'center', fontSize: '14px', fontWeight: '600', color: '#6B7280' }}>
                        {formatDate(cert.expiryDate)}
                      </td>
                      <td style={{ padding: '16px 24px', textAlign: 'center' }}>
                        <span style={{
                          padding: '6px 12px',
                          background: cert.daysUntilExpiry <= 7 ? '#FEE2E2' : '#FEF3C7',
                          color: cert.daysUntilExpiry <= 7 ? '#991B1B' : '#92400E',
                          borderRadius: '8px',
                          fontSize: '14px',
                          fontWeight: '700',
                          border: `2px solid ${cert.daysUntilExpiry <= 7 ? '#E63946' : '#F59E0B'}`,
                          fontFamily: "'IBM Plex Sans', sans-serif"
                        }}>
                          {cert.daysUntilExpiry} giorni
                        </span>
                      </td>
                      <td style={{ padding: '16px 24px', textAlign: 'center' }}>{getStatusBadge(cert.status)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* Expired Certifications */}
        {dashboard.expiredCertificationsList && dashboard.expiredCertificationsList.length > 0 && (
          <div
            className="section-card"
            style={{
              background: 'white',
              borderRadius: '20px',
              overflow: 'hidden',
              boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
              border: '2px solid #E63946',
              marginBottom: '24px',
              animationDelay: '0.6s'
            }}
          >
            <div style={{
              padding: '24px 32px',
              borderBottom: '2px solid #FEE2E2',
              background: 'linear-gradient(135deg, #FEE2E2 0%, #FECACA 100%)'
            }}>
              <h2 style={{
                fontSize: '22px',
                fontWeight: '700',
                color: '#991B1B',
                margin: 0,
                fontFamily: "'IBM Plex Sans', sans-serif",
                display: 'flex',
                alignItems: 'center',
                gap: '10px'
              }}>
                <span style={{ fontSize: '26px' }}>❌</span>
                Certificazioni Scadute
                <span style={{
                  marginLeft: 'auto',
                  padding: '6px 14px',
                  background: '#E63946',
                  color: 'white',
                  borderRadius: '10px',
                  fontSize: '16px'
                }}>
                  {dashboard.expiredCertificationsList.length}
                </span>
              </h2>
            </div>
            <div style={{ overflow: 'auto', maxHeight: '400px' }}>
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead style={{ position: 'sticky', top: 0, zIndex: 1 }}>
                  <tr style={{ background: 'linear-gradient(135deg, #2D3142 0%, #1a1d2e 100%)', color: 'white' }}>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>DIPENDENTE</th>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>CERTIFICAZIONE</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>SCADUTA IL</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>GIORNI FA</th>
                    <th style={{ padding: '16px 24px', textAlign: 'center', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>OBBLIGATORIA</th>
                  </tr>
                </thead>
                <tbody>
                  {dashboard.expiredCertificationsList.map((cert, idx) => (
                    <tr
                      key={cert.id}
                      className="table-row"
                      style={{
                        borderBottom: '2px solid #F3F4F6',
                        background: idx % 2 === 0 ? '#FEF2F2' : '#FEE2E2'
                      }}
                    >
                      <td style={{ padding: '16px 24px' }}>
                        <div>
                          <div style={{ fontWeight: '700', color: '#2D3142', fontSize: '15px' }}>{cert.userFullName}</div>
                          <div style={{ fontSize: '13px', color: '#6B7280', marginTop: '2px' }}>{cert.departmentName || '-'}</div>
                        </div>
                      </td>
                      <td style={{ padding: '16px 24px' }}>
                        <div>
                          <div style={{ fontWeight: '600', color: '#2D3142' }}>{cert.certificationTypeName}</div>
                          <div style={{
                            marginTop: '4px',
                            padding: '3px 8px',
                            background: '#DBEAFE',
                            color: '#1E40AF',
                            borderRadius: '4px',
                            fontSize: '11px',
                            fontWeight: '600',
                            display: 'inline-block'
                          }}>
                            {cert.certificationTypeCategory}
                          </div>
                        </div>
                      </td>
                      <td style={{ padding: '16px 24px', textAlign: 'center', fontSize: '14px', fontWeight: '600', color: '#6B7280' }}>
                        {formatDate(cert.expiryDate)}
                      </td>
                      <td style={{ padding: '16px 24px', textAlign: 'center' }}>
                        <span style={{
                          padding: '6px 12px',
                          background: '#FEE2E2',
                          color: '#991B1B',
                          borderRadius: '8px',
                          fontSize: '14px',
                          fontWeight: '700',
                          border: '2px solid #E63946',
                          fontFamily: "'IBM Plex Sans', sans-serif"
                        }}>
                          {Math.abs(cert.daysUntilExpiry)} giorni fa
                        </span>
                      </td>
                      <td style={{ padding: '16px 24px', textAlign: 'center' }}>
                        {cert.certificationTypeIsMandatory && (
                          <span style={{ color: '#E63946', fontWeight: '700', fontSize: '18px' }}>⚠️ Sì</span>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* Employees Without Mandatory Certifications */}
        {dashboard.employeesWithoutMandatoryCertifications &&
         dashboard.employeesWithoutMandatoryCertifications.length > 0 && (
          <div
            className="section-card"
            style={{
              background: 'white',
              borderRadius: '20px',
              overflow: 'hidden',
              boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
              border: '2px solid #F59E0B',
              animationDelay: '0.7s'
            }}
          >
            <div style={{
              padding: '24px 32px',
              borderBottom: '2px solid #FEF3C7',
              background: 'linear-gradient(135deg, #FFFBEB 0%, #FEF3C7 100%)'
            }}>
              <h2 style={{
                fontSize: '22px',
                fontWeight: '700',
                color: '#92400E',
                margin: 0,
                fontFamily: "'IBM Plex Sans', sans-serif",
                display: 'flex',
                alignItems: 'center',
                gap: '10px'
              }}>
                <span style={{ fontSize: '26px' }}>⚠️</span>
                Dipendenti senza Certificazioni Obbligatorie
                <span style={{
                  marginLeft: 'auto',
                  padding: '6px 14px',
                  background: '#F59E0B',
                  color: 'white',
                  borderRadius: '10px',
                  fontSize: '16px'
                }}>
                  {dashboard.employeesWithoutMandatoryCertifications.length}
                </span>
              </h2>
            </div>
            <div style={{ overflow: 'auto', maxHeight: '400px' }}>
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead style={{ position: 'sticky', top: 0, zIndex: 1 }}>
                  <tr style={{ background: 'linear-gradient(135deg, #2D3142 0%, #1a1d2e 100%)', color: 'white' }}>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>DIPENDENTE</th>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>DIPARTIMENTO</th>
                    <th style={{ padding: '16px 24px', textAlign: 'left', fontSize: '12px', fontWeight: '700', letterSpacing: '0.05em' }}>CERTIFICAZIONI MANCANTI</th>
                  </tr>
                </thead>
                <tbody>
                  {dashboard.employeesWithoutMandatoryCertifications.map((item, idx) => (
                    <tr
                      key={`${item.userId}-${item.certificationTypeId}`}
                      className="table-row"
                      style={{
                        borderBottom: '2px solid #F3F4F6',
                        background: idx % 2 === 0 ? 'white' : '#FFFBEB'
                      }}
                    >
                      <td style={{ padding: '16px 24px' }}>
                        <span style={{ fontWeight: '700', color: '#2D3142', fontSize: '15px' }}>{item.userFullName}</span>
                      </td>
                      <td style={{ padding: '16px 24px', color: '#6B7280', fontSize: '14px', fontWeight: '500' }}>
                        {item.departmentName || '-'}
                      </td>
                      <td style={{ padding: '16px 24px' }}>
                        <span style={{
                          padding: '6px 12px',
                          background: '#FEF3C7',
                          color: '#92400E',
                          borderRadius: '6px',
                          fontSize: '14px',
                          fontWeight: '600',
                          border: '2px solid #F59E0B'
                        }}>
                          {item.certificationTypeName}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default CertificationDashboard;
