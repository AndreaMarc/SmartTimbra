import React, { useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import { useApiData } from '../../../hooks';
import { WORKLOAD_STATUS, ALERT_SEVERITY } from '../../../constants';
import { getWorkloadColor } from '../../../constants/colors';
import StatusBadge from '../../../components/ui/StatusBadge';
import './WorkloadDashboard.css';

function WorkloadDashboard() {
  const navigate = useNavigate();

  const currentMonth = new Date().getMonth() + 1;
  const currentYear = new Date().getFullYear();

  // ✅ Refactored: useApiData hooks for data loading
  const { data: analysis, loading: loadingAnalysis, error } = useApiData(
    () => hrApi.workload.getMonthlyAnalysis(currentMonth, currentYear),
    [],
    { errorMessage: 'Errore nel caricamento analisi carico' }
  );

  const { data: alerts } = useApiData(
    () => hrApi.workload.getAlerts(),
    [],
    { errorMessage: 'Errore nel caricamento alert' }
  );

  const loading = loadingAnalysis;

  // ✅ Refactored: useMemo for stats calculations
  const stats = useMemo(() => {
    if (!analysis || !analysis.employeeWorkloads || !alerts) {
      return {
        totalEmployees: 0,
        overworkedCount: 0,
        underworkedCount: 0,
        balancedCount: 0,
        avgWorkload: 0,
        criticalAlerts: 0,
        warningAlerts: 0,
        totalAlerts: 0
      };
    }

    const employeeWorkloads = analysis.employeeWorkloads;

    // ✅ Refactored: Using constants instead of magic strings
    const overworked = employeeWorkloads.filter(e => e.workloadStatus === WORKLOAD_STATUS.OVERWORKED);
    const underworked = employeeWorkloads.filter(e => e.workloadStatus === WORKLOAD_STATUS.UNDERWORKED);
    const balanced = employeeWorkloads.filter(e => e.workloadStatus === WORKLOAD_STATUS.BALANCED);

    const avgWorkload = employeeWorkloads.length > 0
      ? employeeWorkloads.reduce((sum, e) => sum + e.workloadPercentage, 0) / employeeWorkloads.length
      : 0;

    const critical = alerts.filter(a => a.severity === ALERT_SEVERITY.CRITICAL);
    const warning = alerts.filter(a => a.severity === ALERT_SEVERITY.WARNING);

    return {
      totalEmployees: employeeWorkloads.length,
      overworkedCount: overworked.length,
      underworkedCount: underworked.length,
      balancedCount: balanced.length,
      avgWorkload: avgWorkload.toFixed(1),
      criticalAlerts: critical.length,
      warningAlerts: warning.length,
      totalAlerts: alerts.length
    };
  }, [analysis, alerts]);

  // ✅ Refactored: useMemo for top overworked
  const topOverworked = useMemo(() => {
    if (!analysis || !analysis.employeeWorkloads) return [];

    const overworked = analysis.employeeWorkloads.filter(
      e => e.workloadStatus === WORKLOAD_STATUS.OVERWORKED
    );

    return [...overworked]
      .sort((a, b) => b.workloadPercentage - a.workloadPercentage)
      .slice(0, 5);
  }, [analysis]);

  // ✅ Refactored: useMemo for top underworked
  const topUnderworked = useMemo(() => {
    if (!analysis || !analysis.employeeWorkloads) return [];

    const underworked = analysis.employeeWorkloads.filter(
      e => e.workloadStatus === WORKLOAD_STATUS.UNDERWORKED
    );

    return [...underworked]
      .sort((a, b) => a.workloadPercentage - b.workloadPercentage)
      .slice(0, 5);
  }, [analysis]);

  // ✅ Refactored: Removed getWorkloadBadge - using StatusBadge component
  // ✅ Refactored: Removed getWorkloadBarColor - using getWorkloadColor from colors utility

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
        <div className="header-content">
          <h1>Analisi Carico di Lavoro</h1>
          <p>Monitora e ottimizza la distribuzione del carico di lavoro del personale</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr')}>
          ← Torna a HR Dashboard
        </button>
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
                          backgroundColor: getWorkloadColor(emp.workloadPercentage)
                        }}
                      />
                    </div>
                    <StatusBadge status={emp.workloadStatus} type="workload" />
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
                          backgroundColor: getWorkloadColor(emp.workloadPercentage)
                        }}
                      />
                    </div>
                    <StatusBadge status={emp.workloadStatus} type="workload" />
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
