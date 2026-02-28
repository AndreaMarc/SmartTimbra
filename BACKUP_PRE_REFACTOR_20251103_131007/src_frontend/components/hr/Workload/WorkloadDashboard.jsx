import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import './WorkloadDashboard.css';

function WorkloadDashboard() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [stats, setStats] = useState({
    totalEmployees: 0,
    overworkedCount: 0,
    underworkedCount: 0,
    balancedCount: 0,
    avgWorkload: 0,
    criticalAlerts: 0,
    warningAlerts: 0,
    totalAlerts: 0
  });
  const [topOverworked, setTopOverworked] = useState([]);
  const [topUnderworked, setTopUnderworked] = useState([]);

  useEffect(() => {
    loadDashboardData();
  }, []);

  const loadDashboardData = async () => {
    try {
      setLoading(true);
      setError('');

      const currentMonth = new Date().getMonth() + 1;
      const currentYear = new Date().getFullYear();

      // Load workload analysis
      const analysis = await hrApi.workload.getMonthlyAnalysis(currentMonth, currentYear);

      if (!analysis || !analysis.employeeWorkloads) {
        throw new Error('Invalid analysis data');
      }

      const employeeWorkloads = analysis.employeeWorkloads;

      // Calculate statistics
      const totalEmployees = employeeWorkloads.length;
      const overworked = employeeWorkloads.filter(e => e.workloadStatus === 'Overworked');
      const underworked = employeeWorkloads.filter(e => e.workloadStatus === 'Underworked');
      const balanced = employeeWorkloads.filter(e => e.workloadStatus === 'Balanced');

      const avgWorkload = employeeWorkloads.length > 0
        ? employeeWorkloads.reduce((sum, e) => sum + e.workloadPercentage, 0) / employeeWorkloads.length
        : 0;

      // Load alerts
      const alerts = await hrApi.workload.getAlerts();
      const critical = alerts.filter(a => a.severity === 'Critical');
      const warning = alerts.filter(a => a.severity === 'Warning');

      setStats({
        totalEmployees,
        overworkedCount: overworked.length,
        underworkedCount: underworked.length,
        balancedCount: balanced.length,
        avgWorkload: avgWorkload.toFixed(1),
        criticalAlerts: critical.length,
        warningAlerts: warning.length,
        totalAlerts: alerts.length
      });

      // Top overworked (sorted by workload percentage desc)
      const topOver = [...overworked]
        .sort((a, b) => b.workloadPercentage - a.workloadPercentage)
        .slice(0, 5);
      setTopOverworked(topOver);

      // Top underworked (sorted by workload percentage asc)
      const topUnder = [...underworked]
        .sort((a, b) => a.workloadPercentage - b.workloadPercentage)
        .slice(0, 5);
      setTopUnderworked(topUnder);

    } catch (err) {
      console.error('Error loading workload dashboard:', err);
      setError('Errore nel caricamento della dashboard');
    } finally {
      setLoading(false);
    }
  };

  const getWorkloadBadge = (status) => {
    const statusMap = {
      'Overworked': { label: 'Sovraccarico', className: 'status-overworked' },
      'Underworked': { label: 'Sottoutilizzo', className: 'status-underworked' },
      'Balanced': { label: 'Bilanciato', className: 'status-balanced' }
    };
    const statusInfo = statusMap[status] || { label: status, className: '' };
    return <span className={`workload-badge ${statusInfo.className}`}>{statusInfo.label}</span>;
  };

  const getWorkloadBarColor = (percentage) => {
    if (percentage >= 110) return '#ef4444';
    if (percentage >= 90) return '#10b981';
    if (percentage >= 70) return '#f59e0b';
    return '#3b82f6';
  };

  if (loading) {
    return (
      <div className="workload-dashboard">
        <div className="loading">Caricamento dashboard analisi carico...</div>
      </div>
    );
  }

  return (
    <div className="workload-dashboard">
      <div className="dashboard-header">
        <h1>Analisi Carico di Lavoro</h1>
        <p>Monitora e ottimizza la distribuzione del carico di lavoro del personale</p>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Statistics Cards */}
      <div className="stats-grid">
        <div className="stat-card total">
          <div className="stat-icon">👥</div>
          <div className="stat-info">
            <div className="stat-value">{stats.totalEmployees}</div>
            <div className="stat-label">Dipendenti</div>
          </div>
        </div>

        <div className="stat-card overworked">
          <div className="stat-icon">⚠️</div>
          <div className="stat-info">
            <div className="stat-value">{stats.overworkedCount}</div>
            <div className="stat-label">Sovraccarichi</div>
          </div>
        </div>

        <div className="stat-card balanced">
          <div className="stat-icon">✓</div>
          <div className="stat-info">
            <div className="stat-value">{stats.balancedCount}</div>
            <div className="stat-label">Bilanciati</div>
          </div>
        </div>

        <div className="stat-card underworked">
          <div className="stat-icon">📉</div>
          <div className="stat-info">
            <div className="stat-value">{stats.underworkedCount}</div>
            <div className="stat-label">Sottoutilizzati</div>
          </div>
        </div>

        <div className="stat-card average">
          <div className="stat-icon">📊</div>
          <div className="stat-info">
            <div className="stat-value">{stats.avgWorkload}%</div>
            <div className="stat-label">Carico Medio</div>
          </div>
        </div>

        <div className="stat-card alerts">
          <div className="stat-icon">🔔</div>
          <div className="stat-info">
            <div className="stat-value">{stats.totalAlerts}</div>
            <div className="stat-label">Alert Attivi</div>
          </div>
        </div>
      </div>

      {/* Alert Summary */}
      {stats.totalAlerts > 0 && (
        <div className="alert-summary">
          <div className="alert-summary-header">
            <h2>Riepilogo Alert</h2>
            <button
              className="btn-view-alerts"
              onClick={() => navigate('/hr/workload/alerts')}
            >
              Visualizza Tutti →
            </button>
          </div>
          <div className="alert-cards">
            <div className="alert-card critical">
              <div className="alert-card-icon">🚨</div>
              <div className="alert-card-content">
                <div className="alert-card-value">{stats.criticalAlerts}</div>
                <div className="alert-card-label">Alert Critici</div>
              </div>
            </div>
            <div className="alert-card warning">
              <div className="alert-card-icon">⚠️</div>
              <div className="alert-card-content">
                <div className="alert-card-value">{stats.warningAlerts}</div>
                <div className="alert-card-label">Avvisi</div>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Quick Actions */}
      <div className="quick-actions">
        <h2>Azioni Rapide</h2>
        <div className="actions-grid">
          <div className="action-card" onClick={() => navigate('/hr/workload/analysis')}>
            <div className="action-icon">📈</div>
            <h3>Analisi Completa</h3>
            <p>Visualizza analisi dettagliata del carico di lavoro</p>
          </div>

          <div className="action-card" onClick={() => navigate('/hr/workload/charts')}>
            <div className="action-icon">📊</div>
            <h3>Grafici e Trend</h3>
            <p>Visualizza trend e statistiche grafiche</p>
          </div>

          <div className="action-card" onClick={() => navigate('/hr/workload/alerts')}>
            <div className="action-icon">🔔</div>
            <h3>Gestione Alert</h3>
            <p>Monitora e gestisci gli alert attivi</p>
          </div>
        </div>
      </div>

      {/* Top Lists */}
      <div className="top-lists">
        {/* Top Overworked */}
        {topOverworked.length > 0 && (
          <div className="top-list overworked-list">
            <h2>Top 5 Sovraccarichi</h2>
            <div className="employee-cards">
              {topOverworked.map((emp, index) => (
                <div key={emp.employeeId} className="employee-card">
                  <div className="employee-rank">#{index + 1}</div>
                  <div className="employee-info">
                    <div className="employee-name">{emp.employeeName}</div>
                    <div className="employee-department">{emp.department || 'N/A'}</div>
                  </div>
                  <div className="workload-info">
                    <div className="workload-percentage">{emp.workloadPercentage.toFixed(0)}%</div>
                    <div className="workload-bar">
                      <div
                        className="workload-bar-fill"
                        style={{
                          width: `${Math.min(emp.workloadPercentage, 100)}%`,
                          backgroundColor: getWorkloadBarColor(emp.workloadPercentage)
                        }}
                      />
                    </div>
                    {getWorkloadBadge(emp.workloadStatus)}
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}

        {/* Top Underworked */}
        {topUnderworked.length > 0 && (
          <div className="top-list underworked-list">
            <h2>Top 5 Sottoutilizzati</h2>
            <div className="employee-cards">
              {topUnderworked.map((emp, index) => (
                <div key={emp.employeeId} className="employee-card">
                  <div className="employee-rank">#{index + 1}</div>
                  <div className="employee-info">
                    <div className="employee-name">{emp.employeeName}</div>
                    <div className="employee-department">{emp.department || 'N/A'}</div>
                  </div>
                  <div className="workload-info">
                    <div className="workload-percentage">{emp.workloadPercentage.toFixed(0)}%</div>
                    <div className="workload-bar">
                      <div
                        className="workload-bar-fill"
                        style={{
                          width: `${Math.min(emp.workloadPercentage, 100)}%`,
                          backgroundColor: getWorkloadBarColor(emp.workloadPercentage)
                        }}
                      />
                    </div>
                    {getWorkloadBadge(emp.workloadStatus)}
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default WorkloadDashboard;
