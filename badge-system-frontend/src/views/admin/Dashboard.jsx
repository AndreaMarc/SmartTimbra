import React, { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { statisticsService } from '../../services/statistics';
import { timeEntriesService } from '../../services/timeentries';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, PieChart, Pie, Cell } from 'recharts';

const COLORS = ['#4CAF50', '#E63946', '#FF6B35', '#3B82F6'];

const AdminDashboard = () => {
  const navigate = useNavigate();
  const [stats, setStats] = useState(null);
  const [presentEmployees, setPresentEmployees] = useState([]);
  const [recentEntries, setRecentEntries] = useState([]);
  const [loading, setLoading] = useState(true);
  const [currentTime, setCurrentTime] = useState(new Date());

  useEffect(() => {
    loadData();
    const interval = setInterval(() => {
      setCurrentTime(new Date());
    }, 1000);
    return () => clearInterval(interval);
  }, []);

  const loadData = async () => {
    try {
      const [statsData, presentData, entriesData] = await Promise.all([
        statisticsService.getDashboardStats(),
        statisticsService.getPresentEmployees(),
        timeEntriesService.getAllTimeEntries(),
      ]);

      setStats(statsData);
      setPresentEmployees(presentData);
      setRecentEntries(entriesData.slice(0, 10));
    } catch (error) {
      console.error('Errore nel caricamento dei dati:', error);
    } finally {
      setLoading(false);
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
        fontFamily: "'IBM Plex Sans', sans-serif"
      }}>
        <div style={{ textAlign: 'center' }}>
          <div style={{ fontSize: '64px', marginBottom: '20px' }}>⚡</div>
          <div style={{ fontSize: '20px', fontWeight: '600', color: '#2D3142' }}>
            Caricamento dashboard...
          </div>
        </div>
      </div>
    );
  }

  const presenceData = [
    { name: 'Presenti', value: stats.presentToday, color: '#4CAF50' },
    { name: 'Assenti', value: stats.absentToday, color: '#E63946' },
  ];

  const entryTypeData = recentEntries.reduce((acc, entry) => {
    const type = entry.entryType === 'Entry' ? 'Entrate' : 'Uscite';
    const existing = acc.find((item) => item.name === type);
    if (existing) {
      existing.count++;
    } else {
      acc.push({ name: type, count: 1 });
    }
    return acc;
  }, []);

  const attendancePercentage = Math.round((stats.presentToday / stats.totalEmployees) * 100) || 0;

  return (
    <div style={{
      minHeight: '100vh',
      background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
      fontFamily: "'Inter', -apple-system, BlinkMacSystemFont, sans-serif",
      padding: '32px 24px'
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

        .admin-header {
          animation: slideInFromTop 0.6s cubic-bezier(0.16, 1, 0.3, 1);
        }

        .stat-card {
          animation: fadeInScale 0.6s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          transition: all 0.3s ease;
        }

        .stat-card:nth-child(1) { animation-delay: 0.1s; }
        .stat-card:nth-child(2) { animation-delay: 0.15s; }
        .stat-card:nth-child(3) { animation-delay: 0.2s; }
        .stat-card:nth-child(4) { animation-delay: 0.25s; }

        .stat-card:hover {
          transform: translateY(-4px);
          box-shadow: 0 12px 32px rgba(0,0,0,0.12) !important;
        }

        .chart-card {
          animation: fadeInScale 0.6s cubic-bezier(0.16, 1, 0.3, 1) 0.3s backwards;
          transition: all 0.3s ease;
        }

        .chart-card:hover {
          transform: translateY(-2px);
        }

        .action-card {
          transition: all 0.3s ease;
        }

        .action-card:hover {
          transform: translateY(-4px);
          box-shadow: 0 8px 24px rgba(0,0,0,0.12);
        }

        .employee-item {
          animation: fadeInScale 0.4s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          transition: all 0.2s ease;
        }

        .employee-item:nth-child(1) { animation-delay: 0.05s; }
        .employee-item:nth-child(2) { animation-delay: 0.1s; }
        .employee-item:nth-child(3) { animation-delay: 0.15s; }
        .employee-item:nth-child(n+4) { animation-delay: 0.2s; }

        .employee-item:hover {
          background: #F9FAFB !important;
          transform: translateX(4px);
        }
      `}</style>

      <div style={{ maxWidth: '1400px', margin: '0 auto' }}>
        {/* Header */}
        <div className="admin-header" style={{
          marginBottom: '24px',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
          flexWrap: 'wrap',
          gap: '16px'
        }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
            <div style={{
              width: '48px',
              height: '48px',
              background: 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)',
              borderRadius: '12px',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              fontSize: '24px',
              boxShadow: '0 4px 16px rgba(102, 126, 234, 0.25)',
              border: '2px solid white'
            }}>
              📊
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
                Dashboard Amministratore
              </h1>
              <p style={{
                color: '#6B7280',
                fontSize: '13px',
                margin: '2px 0 0 0',
                fontWeight: '500'
              }}>
                Panoramica sistema
              </p>
            </div>
          </div>

          {/* Live Clock */}
          <div style={{
            background: 'white',
            border: '2px solid #E5E7EB',
            borderRadius: '10px',
            padding: '8px 16px',
            boxShadow: '0 2px 8px rgba(0,0,0,0.06)'
          }}>
            <div style={{
              fontFamily: "'IBM Plex Sans', monospace",
              fontSize: '18px',
              fontWeight: '700',
              color: '#667EEA',
              letterSpacing: '0.5px'
            }}>
              {currentTime.toLocaleTimeString('it-IT')}
            </div>
            <div style={{
              fontSize: '10px',
              color: '#9CA3AF',
              textAlign: 'center',
              marginTop: '2px',
              fontWeight: '600'
            }}>
              {currentTime.toLocaleDateString('it-IT', { weekday: 'short', day: '2-digit', month: 'short' }).toUpperCase()}
            </div>
          </div>
        </div>

        {/* Stat Cards - Layout a 2 colonne più compatto */}
        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(2, 1fr)',
          gap: '16px',
          marginBottom: '24px'
        }}>
          <div className="stat-card" style={{
            background: 'white',
            borderRadius: '16px',
            padding: '16px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
            cursor: 'default'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(102, 126, 234, 0.25)',
                flexShrink: 0
              }}>
                👥
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {stats.totalEmployees}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Dipendenti
                </div>
              </div>
            </div>
          </div>

          <div className="stat-card" onClick={() => navigate('/attendance/live')} style={{
            background: 'white',
            borderRadius: '16px',
            padding: '16px',
            border: '2px solid #D1FAE5',
            boxShadow: '0 2px 8px rgba(76, 175, 80, 0.1)',
            cursor: 'pointer'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #4CAF50 0%, #45A049 100%)',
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
                  {stats.presentToday}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Presenti ({attendancePercentage}%)
                </div>
              </div>
            </div>
          </div>

          <div className="stat-card" onClick={() => navigate('/attendance/live')} style={{
            background: 'white',
            borderRadius: '16px',
            padding: '16px',
            border: '2px solid #FEE2E2',
            boxShadow: '0 2px 8px rgba(230, 57, 70, 0.1)',
            cursor: 'pointer'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #E63946 0%, #DC2626 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(230, 57, 70, 0.25)',
                flexShrink: 0
              }}>
                ❌
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {stats.absentToday}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Assenti
                </div>
              </div>
            </div>
          </div>

          <div className="stat-card" style={{
            background: 'white',
            borderRadius: '16px',
            padding: '16px',
            border: '2px solid #FEF3C7',
            boxShadow: '0 2px 8px rgba(255, 107, 53, 0.1)',
            cursor: 'default'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #FF6B35 0%, #F7931E 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(255, 107, 53, 0.25)',
                flexShrink: 0
              }}>
                ⏰
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {stats.totalEntriesToday}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Timbrature
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Charts + Quick Actions in 2 columns */}
        <div style={{
          display: 'grid',
          gridTemplateColumns: '1fr 1fr',
          gap: '16px',
          marginBottom: '24px'
        }}>
          {/* Charts in left column */}
          <div style={{ display: 'flex', flexDirection: 'column', gap: '16px' }}>
            <div className="chart-card" style={{
              background: 'white',
              borderRadius: '16px',
              padding: '20px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
            }}>
              <h3 style={{
                fontFamily: "'IBM Plex Sans', sans-serif",
                fontSize: '16px',
                fontWeight: '700',
                color: '#2D3142',
                margin: '0 0 16px 0',
                display: 'flex',
                alignItems: 'center',
                gap: '8px'
              }}>
                <span style={{ fontSize: '20px' }}>📊</span>
                Presenze Odierne
              </h3>
              <ResponsiveContainer width="100%" height={220}>
                <PieChart>
                  <Pie
                    data={presenceData}
                    cx="50%"
                    cy="50%"
                    labelLine={false}
                    label={({ name, value }) => `${name}: ${value}`}
                    outerRadius={70}
                    fill="#8884d8"
                    dataKey="value"
                    stroke="white"
                    strokeWidth={2}
                  >
                    {presenceData.map((entry, index) => (
                      <Cell key={`cell-${index}`} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip
                    contentStyle={{
                      background: 'white',
                      border: '2px solid #E5E7EB',
                      borderRadius: '8px',
                      fontSize: '13px',
                      fontFamily: "'Inter', sans-serif",
                      fontWeight: '600'
                    }}
                  />
                </PieChart>
              </ResponsiveContainer>
            </div>

            <div className="chart-card" style={{
              background: 'white',
              borderRadius: '16px',
              padding: '20px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
            }}>
              <h3 style={{
                fontFamily: "'IBM Plex Sans', sans-serif",
                fontSize: '16px',
                fontWeight: '700',
                color: '#2D3142',
                margin: '0 0 16px 0',
                display: 'flex',
                alignItems: 'center',
                gap: '8px'
              }}>
                <span style={{ fontSize: '20px' }}>📈</span>
                Timbrature Recenti
              </h3>
              <ResponsiveContainer width="100%" height={220}>
                <BarChart data={entryTypeData}>
                  <CartesianGrid strokeDasharray="3 3" stroke="#F3F4F6" />
                  <XAxis
                    dataKey="name"
                    stroke="#9CA3AF"
                    style={{ fontFamily: "'Inter', sans-serif", fontSize: '11px', fontWeight: '600' }}
                  />
                  <YAxis
                    stroke="#9CA3AF"
                    style={{ fontFamily: "'Inter', sans-serif", fontSize: '11px', fontWeight: '600' }}
                  />
                  <Tooltip
                    contentStyle={{
                      background: 'white',
                      border: '2px solid #E5E7EB',
                      borderRadius: '8px',
                      fontSize: '13px',
                      fontFamily: "'Inter', sans-serif",
                      fontWeight: '600'
                    }}
                  />
                  <Bar dataKey="count" fill="#667EEA" radius={[6, 6, 0, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </div>

          {/* Quick Actions + Employees in right column */}
          <div style={{ display: 'flex', flexDirection: 'column', gap: '16px' }}>
            <div style={{
              background: 'white',
              borderRadius: '16px',
              padding: '20px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
            }}>
              <h3 style={{
                fontFamily: "'IBM Plex Sans', sans-serif",
                fontSize: '16px',
                fontWeight: '700',
                color: '#2D3142',
                margin: '0 0 16px 0',
                display: 'flex',
                alignItems: 'center',
                gap: '8px'
              }}>
                <span style={{ fontSize: '20px' }}>⚡</span>
                Azioni Rapide
              </h3>
              <div style={{
                display: 'grid',
                gridTemplateColumns: 'repeat(2, 1fr)',
                gap: '12px'
              }}>
                {[
                  { to: '/admin/users', icon: '👥', label: 'Utenti' },
                  { to: '/admin/departments', icon: '🏢', label: 'Reparti' },
                  { to: '/admin/timeentries', icon: '⏰', label: 'Timbrature' },
                  { to: '/scanner', icon: '📷', label: 'Lettore QR' }
                ].map((action, index) => (
                  <Link key={index} to={action.to} className="action-card" style={{
                    background: 'linear-gradient(135deg, #F9FAFB 0%, #FFFFFF 100%)',
                    border: '2px solid #E5E7EB',
                    borderRadius: '12px',
                    padding: '14px',
                    textDecoration: 'none',
                    display: 'flex',
                    flexDirection: 'column',
                    alignItems: 'center',
                    gap: '8px',
                    textAlign: 'center'
                  }}>
                    <div style={{ fontSize: '32px' }}>
                      {action.icon}
                    </div>
                    <div style={{
                      fontSize: '12px',
                      fontWeight: '700',
                      color: '#2D3142',
                      fontFamily: "'Inter', sans-serif"
                    }}>
                      {action.label}
                    </div>
                  </Link>
                ))}
              </div>
            </div>

            {/* Present Employees - compact */}
            <div style={{
              background: 'white',
              borderRadius: '16px',
              padding: '20px',
              border: '2px solid #E5E7EB',
              boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
              flex: 1,
              overflow: 'hidden'
            }}>
              <h3 style={{
                fontFamily: "'IBM Plex Sans', sans-serif",
                fontSize: '16px',
                fontWeight: '700',
                color: '#2D3142',
                margin: '0 0 16px 0',
                display: 'flex',
                alignItems: 'center',
                gap: '8px'
              }}>
                <span style={{ fontSize: '20px' }}>👤</span>
                In Sede ({presentEmployees.length})
              </h3>
              <div style={{
                display: 'flex',
                flexDirection: 'column',
                gap: '10px',
                maxHeight: '300px',
                overflowY: 'auto'
              }}>
                {presentEmployees.length === 0 ? (
                  <div style={{
                    padding: '32px',
                    textAlign: 'center',
                    color: '#9CA3AF',
                    fontSize: '14px',
                    fontWeight: '500'
                  }}>
                    <div style={{ fontSize: '48px', marginBottom: '12px', opacity: 0.5 }}>🏢</div>
                    Nessuno in sede
                  </div>
                ) : (
                  presentEmployees.map((emp) => (
                    <div key={emp.userId} className="employee-item" style={{
                      background: 'white',
                      border: '1px solid #F3F4F6',
                      borderRadius: '10px',
                      padding: '12px',
                      display: 'flex',
                      alignItems: 'center',
                      gap: '12px'
                    }}>
                      <div style={{
                        width: '36px',
                        height: '36px',
                        borderRadius: '10px',
                        background: 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)',
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                        fontSize: '16px',
                        fontWeight: '700',
                        color: 'white',
                        fontFamily: "'IBM Plex Sans', sans-serif",
                        flexShrink: 0
                      }}>
                        {emp.userFullName.charAt(0).toUpperCase()}
                      </div>
                      <div style={{ flex: 1, minWidth: 0 }}>
                        <div style={{
                          fontSize: '13px',
                          fontWeight: '600',
                          color: '#2D3142',
                          fontFamily: "'Inter', sans-serif",
                          overflow: 'hidden',
                          textOverflow: 'ellipsis',
                          whiteSpace: 'nowrap'
                        }}>
                          {emp.userFullName}
                        </div>
                        <div style={{
                          fontSize: '11px',
                          color: '#9CA3AF',
                          marginTop: '2px',
                          overflow: 'hidden',
                          textOverflow: 'ellipsis',
                          whiteSpace: 'nowrap'
                        }}>
                          {emp.departmentName || 'N/A'}
                        </div>
                      </div>
                      <div style={{
                        padding: '4px 10px',
                        background: '#D1FAE5',
                        border: '1px solid #4CAF50',
                        borderRadius: '6px',
                        fontFamily: "'IBM Plex Sans', monospace",
                        fontSize: '11px',
                        fontWeight: '700',
                        color: '#065F46',
                        whiteSpace: 'nowrap'
                      }}>
                        {new Date(emp.entryTime).toLocaleTimeString('it-IT', {
                          hour: '2-digit',
                          minute: '2-digit',
                        })}
                      </div>
                    </div>
                  ))
                )}
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default AdminDashboard;
