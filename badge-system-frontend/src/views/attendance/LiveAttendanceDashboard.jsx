import React, { useState, useCallback, useEffect, useMemo } from 'react';
import { usePolling } from '../../hooks/usePolling';
import { attendanceService } from '../../services/attendanceService';
import { exportToCSV, exportToPDF, exportDepartmentSummary, getDateForFilename } from '../../utils/exportUtils';
import AttendanceStats from './AttendanceStats';
import AttendanceFilters from './AttendanceFilters';
import AttendanceSummaryView from './AttendanceSummaryView';
import DepartmentDetailView from './DepartmentDetailView';
import ActivityTimeline from './ActivityTimeline';
import AlertsPanel from './AlertsPanel';
import MapView from './MapView';
import OvertimeWidget from './OvertimeWidget';

function LiveAttendanceDashboard() {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [filters, setFilters] = useState({
    departmentId: null,
    siteId: null
  });
  const [viewMode, setViewMode] = useState('summary'); // 'summary', 'detail', 'map'
  const [selectedDepartment, setSelectedDepartment] = useState(null);

  // Fetch dashboard data
  const fetchData = useCallback(async () => {
    try {
      setError(null);
      const result = await attendanceService.getLiveDashboard(
        filters.departmentId,
        filters.siteId
      );
      setData(result);
      setLoading(false);
    } catch (err) {
      console.error('Error fetching live dashboard:', err);
      setError(err.message || 'Errore nel caricamento dei dati');
      setLoading(false);
    }
  }, [filters.departmentId, filters.siteId]);

  // Initial fetch
  useEffect(() => {
    fetchData();
  }, [fetchData]);

  // Auto-refresh with polling (10 seconds)
  const { isPolling, togglePolling } = usePolling(fetchData, 10000, true);

  // Handle filter changes
  const handleFilterChange = (newFilters) => {
    setFilters(prev => ({ ...prev, ...newFilters }));
    setSelectedDepartment(null); // Reset selected department when filters change
    setViewMode('summary'); // Return to summary view
  };

  // Handle view mode changes
  const handleViewModeChange = (mode) => {
    setViewMode(mode);
    if (mode === 'summary') {
      setSelectedDepartment(null);
    }
  };

  // Handle department click from summary view
  const handleDepartmentClick = (department) => {
    setSelectedDepartment(department);
    setViewMode('detail');
  };

  // Handle back button from detail view
  const handleBackToSummary = () => {
    setSelectedDepartment(null);
    setViewMode('summary');
  };

  // Manual refresh
  const handleManualRefresh = () => {
    setLoading(true);
    fetchData();
  };

  // Export handlers
  const handleExportCSV = () => {
    if (!data) return;
    const filename = `presenze_${getDateForFilename()}.csv`;
    exportToCSV(data, filename);
  };

  const handleExportPDF = () => {
    exportToPDF();
  };

  // Group employees by department for summary export
  const departmentGroups = useMemo(() => {
    if (!data) return [];

    const allEmployees = [
      ...(data.presentEmployees || []),
      ...(data.absentEmployees || [])
    ];

    const groups = {};
    allEmployees.forEach(emp => {
      const deptName = emp.departmentName || 'Non Assegnato';
      if (!groups[deptName]) {
        groups[deptName] = {
          name: deptName,
          total: 0,
          present: 0,
          absent: 0
        };
      }
      groups[deptName].total++;
      if (emp.isPresent) {
        groups[deptName].present++;
      } else {
        groups[deptName].absent++;
      }
    });

    return Object.values(groups);
  }, [data]);

  const handleExportSummary = () => {
    if (departmentGroups.length === 0) return;
    const filename = `riepilogo_${getDateForFilename()}.csv`;
    exportDepartmentSummary(departmentGroups, filename);
  };

  // Format last update time
  const formatLastUpdate = (date) => {
    if (!date) return '';
    const d = new Date(date);
    return d.toLocaleTimeString('it-IT', {
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit'
    });
  };

  return (
    <div style={{
      minHeight: '100vh',
      background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
      fontFamily: "'Inter', -apple-system, BlinkMacSystemFont, sans-serif"
    }} role="main" aria-label="Dashboard Presenze in Tempo Reale">
      <style>{`
        @import url('https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:wght@400;600;700&family=Inter:wght@400;500;600;700&display=swap');

        @keyframes pulse {
          0%, 100% { opacity: 1; }
          50% { opacity: 0.5; }
        }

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

        .live-indicator {
          display: inline-block;
          margin-right: 8px;
        }

        .live-indicator.active {
          animation: pulse 2s ease-in-out infinite;
        }

        .dashboard-header-container {
          animation: slideInFromTop 0.6s cubic-bezier(0.16, 1, 0.3, 1);
        }
      `}</style>

      <div style={{ padding: '24px' }}>
        {/* Header */}
        <header className="dashboard-header-container" style={{ marginBottom: '24px' }}>
          <div style={{
            background: 'white',
            borderRadius: '16px',
            padding: '20px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
          }}>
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
                  background: 'linear-gradient(135deg, #E63946 0%, #C5303C 100%)',
                  borderRadius: '12px',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  fontSize: '24px',
                  boxShadow: '0 4px 16px rgba(230, 57, 70, 0.25)',
                  border: '2px solid white'
                }}>
                  <span
                    className={`live-indicator ${isPolling ? 'active' : 'paused'}`}
                    role="status"
                    aria-label={isPolling ? 'Aggiornamento automatico attivo' : 'Aggiornamento automatico in pausa'}
                  >
                    {isPolling ? '🔴' : '⏸️'}
                  </span>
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
                    Dashboard Presenze Live
                  </h1>
                  {data && (
                    <p style={{
                      color: '#6B7280',
                      fontSize: '13px',
                      margin: '4px 0 0 0',
                      fontWeight: '500'
                    }} role="status" aria-live="polite">
                      Ultimo aggiornamento: {formatLastUpdate(data.lastUpdate)}
                    </p>
                  )}
                </div>
              </div>

              <nav style={{
                display: 'flex',
                gap: '8px',
                flexWrap: 'wrap',
                alignItems: 'center'
              }} aria-label="Controlli dashboard">
                <button
                  onClick={togglePolling}
                  aria-label={isPolling ? 'Pausa aggiornamenti automatici' : 'Riprendi aggiornamenti automatici'}
                  title={isPolling ? 'Pausa aggiornamenti' : 'Riprendi aggiornamenti'}
                  style={{
                    padding: '8px 16px',
                    background: isPolling ? 'linear-gradient(135deg, #F59E0B 0%, #D97706 100%)' : 'linear-gradient(135deg, #4CAF50 0%, #2E7D32 100%)',
                    color: 'white',
                    border: 'none',
                    borderRadius: '8px',
                    fontSize: '13px',
                    fontWeight: '600',
                    cursor: 'pointer',
                    boxShadow: '0 2px 8px rgba(0,0,0,0.1)',
                    transition: 'all 0.2s',
                    fontFamily: "'Inter', sans-serif"
                  }}
                  onMouseEnter={(e) => e.target.style.transform = 'translateY(-2px)'}
                  onMouseLeave={(e) => e.target.style.transform = 'translateY(0)'}
                >
                  {isPolling ? '⏸️ Pausa' : '▶️ Riprendi'}
                </button>
                <button
                  onClick={handleManualRefresh}
                  disabled={loading}
                  aria-label="Aggiorna manualmente i dati"
                  title="Aggiorna manualmente"
                  style={{
                    padding: '8px 16px',
                    background: loading ? '#E5E7EB' : 'linear-gradient(135deg, #3B82F6 0%, #1D4ED8 100%)',
                    color: loading ? '#9CA3AF' : 'white',
                    border: 'none',
                    borderRadius: '8px',
                    fontSize: '13px',
                    fontWeight: '600',
                    cursor: loading ? 'not-allowed' : 'pointer',
                    boxShadow: '0 2px 8px rgba(0,0,0,0.1)',
                    transition: 'all 0.2s',
                    fontFamily: "'Inter', sans-serif"
                  }}
                  onMouseEnter={(e) => !loading && (e.target.style.transform = 'translateY(-2px)')}
                  onMouseLeave={(e) => !loading && (e.target.style.transform = 'translateY(0)')}
                >
                  🔄 Aggiorna
                </button>

                <div style={{
                  display: 'flex',
                  gap: '8px',
                  borderLeft: '2px solid #E5E7EB',
                  paddingLeft: '8px'
                }} role="group" aria-label="Opzioni di esportazione">
                  <button
                    onClick={handleExportCSV}
                    disabled={!data}
                    aria-label="Esporta lista completa in formato CSV"
                    title="Esporta lista completa in CSV"
                    style={{
                      padding: '8px 12px',
                      background: data ? '#FFFFFF' : '#E5E7EB',
                      color: data ? '#667EEA' : '#9CA3AF',
                      border: data ? '2px solid #667EEA' : '2px solid #E5E7EB',
                      borderRadius: '8px',
                      fontSize: '13px',
                      fontWeight: '600',
                      cursor: data ? 'pointer' : 'not-allowed',
                      transition: 'all 0.2s',
                      fontFamily: "'Inter', sans-serif"
                    }}
                    onMouseEnter={(e) => data && (e.target.style.background = '#EEF2FF')}
                    onMouseLeave={(e) => data && (e.target.style.background = '#FFFFFF')}
                  >
                    📄 CSV
                  </button>
                  <button
                    onClick={handleExportSummary}
                    disabled={!data}
                    aria-label="Esporta riepilogo dipartimenti in formato CSV"
                    title="Esporta riepilogo dipartimenti"
                    style={{
                      padding: '8px 12px',
                      background: data ? '#FFFFFF' : '#E5E7EB',
                      color: data ? '#667EEA' : '#9CA3AF',
                      border: data ? '2px solid #667EEA' : '2px solid #E5E7EB',
                      borderRadius: '8px',
                      fontSize: '13px',
                      fontWeight: '600',
                      cursor: data ? 'pointer' : 'not-allowed',
                      transition: 'all 0.2s',
                      fontFamily: "'Inter', sans-serif"
                    }}
                    onMouseEnter={(e) => data && (e.target.style.background = '#EEF2FF')}
                    onMouseLeave={(e) => data && (e.target.style.background = '#FFFFFF')}
                  >
                    📊 Riepilogo
                  </button>
                  <button
                    onClick={handleExportPDF}
                    disabled={!data}
                    aria-label="Stampa o esporta in PDF"
                    title="Stampa/PDF"
                    style={{
                      padding: '8px 12px',
                      background: data ? '#FFFFFF' : '#E5E7EB',
                      color: data ? '#667EEA' : '#9CA3AF',
                      border: data ? '2px solid #667EEA' : '2px solid #E5E7EB',
                      borderRadius: '8px',
                      fontSize: '13px',
                      fontWeight: '600',
                      cursor: data ? 'pointer' : 'not-allowed',
                      transition: 'all 0.2s',
                      fontFamily: "'Inter', sans-serif"
                    }}
                    onMouseEnter={(e) => data && (e.target.style.background = '#EEF2FF')}
                    onMouseLeave={(e) => data && (e.target.style.background = '#FFFFFF')}
                  >
                    🖨️ Stampa
                  </button>
                </div>
              </nav>
            </div>
          </div>
        </header>

        {/* Error State */}
        {error && (
          <div style={{
            background: '#FEE2E2',
            borderRadius: '12px',
            padding: '20px',
            marginBottom: '16px',
            border: '2px solid #E63946',
            display: 'flex',
            alignItems: 'center',
            gap: '12px'
          }}>
            <span style={{ fontSize: '24px' }}>⚠️</span>
            <p style={{
              color: '#991B1B',
              fontSize: '14px',
              fontWeight: '600',
              margin: 0,
              flex: 1
            }}>
              {error}
            </p>
            <button
              onClick={handleManualRefresh}
              style={{
                padding: '8px 16px',
                background: 'linear-gradient(135deg, #E63946 0%, #C5303C 100%)',
                color: 'white',
                border: 'none',
                borderRadius: '8px',
                fontSize: '13px',
                fontWeight: '600',
                cursor: 'pointer',
                transition: 'all 0.2s'
              }}
              onMouseEnter={(e) => e.target.style.transform = 'translateY(-2px)'}
              onMouseLeave={(e) => e.target.style.transform = 'translateY(0)'}
            >
              Riprova
            </button>
          </div>
        )}

        {/* Loading State */}
        {loading && !data && (
          <div style={{
            background: 'white',
            borderRadius: '16px',
            padding: '60px 20px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
            textAlign: 'center'
          }}>
            <div style={{
              width: '48px',
              height: '48px',
              border: '4px solid #E5E7EB',
              borderTop: '4px solid #667EEA',
              borderRadius: '50%',
              animation: 'spin 1s linear infinite',
              margin: '0 auto 16px'
            }} />
            <style>{`
              @keyframes spin {
                0% { transform: rotate(0deg); }
                100% { transform: rotate(360deg); }
              }
            `}</style>
            <p style={{
              fontSize: '14px',
              color: '#6B7280',
              fontWeight: '500',
              margin: 0
            }}>
              Caricamento dati...
            </p>
          </div>
        )}

        {/* Main Content */}
        {!loading && data && (
          <>
            {/* Statistics Cards */}
            <AttendanceStats data={data} />

            {/* Alerts Panel */}
            <AlertsPanel departmentId={filters.departmentId} />

            {/* Overtime Widget */}
            <OvertimeWidget departmentId={filters.departmentId} />

            {/* Main Layout with Sidebar */}
            <div style={{
              display: 'grid',
              gridTemplateColumns: '1fr 320px',
              gap: '16px',
              marginTop: '16px'
            }}>
              <div>
                {/* Filters */}
                <AttendanceFilters
                  filters={filters}
                  viewMode={viewMode}
                  onFilterChange={handleFilterChange}
                  onViewModeChange={handleViewModeChange}
                />

                {/* Content Views */}
                {viewMode === 'summary' && (
                  <AttendanceSummaryView
                    data={data}
                    onDepartmentClick={handleDepartmentClick}
                  />
                )}

                {viewMode === 'detail' && (
                  <DepartmentDetailView
                    department={selectedDepartment}
                    onBack={handleBackToSummary}
                  />
                )}

                {viewMode === 'map' && (
                  <MapView data={data} />
                )}
              </div>

              {/* Sidebar with Activity Timeline */}
              <aside>
                <ActivityTimeline departmentId={filters.departmentId} />
              </aside>
            </div>
          </>
        )}
      </div>
    </div>
  );
}

export default LiveAttendanceDashboard;
