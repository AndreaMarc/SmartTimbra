import React, { useState, useEffect, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import { useApiData, useNotification } from '../../../hooks';
import { ALERT_SEVERITY, ALERT_STATUS } from '../../../constants';
import { formatDateTime } from '../../../utils';
import StatusBadge from '../../../components/ui/StatusBadge';
import './AlertsList.css';

function AlertsList() {
  const navigate = useNavigate();

  // ✅ Refactored: useApiData hook
  const { data: alerts, loading, error: loadError, refetch } = useApiData(
    () => hrApi.workload.getAlerts(),
    [],
    { errorMessage: 'Errore nel caricamento degli alert' }
  );

  // ✅ Refactored: useNotification hook
  const { successMessage, errorMessage, showSuccess, showError } = useNotification();

  const [filters, setFilters] = useState({
    severity: '',
    type: '',
    status: ALERT_STATUS.ACTIVE
  });

  // ✅ Refactored: useMemo for filtered alerts
  const filteredAlerts = useMemo(() => {
    if (!alerts) return [];

    let filtered = [...alerts];

    if (filters.severity) {
      filtered = filtered.filter(a => a.severity === filters.severity);
    }

    if (filters.type) {
      filtered = filtered.filter(a => a.alertType === filters.type);
    }

    if (filters.status) {
      filtered = filtered.filter(a => a.status === filters.status);
    }

    // Sort by severity (Critical first) and then by date
    filtered.sort((a, b) => {
      if (a.severity === ALERT_SEVERITY.CRITICAL && b.severity !== ALERT_SEVERITY.CRITICAL) return -1;
      if (a.severity !== ALERT_SEVERITY.CRITICAL && b.severity === ALERT_SEVERITY.CRITICAL) return 1;
      return new Date(b.createdAt) - new Date(a.createdAt);
    });

    return filtered;
  }, [alerts, filters]);

  const handleFilterChange = (field, value) => {
    setFilters(prev => ({ ...prev, [field]: value }));
  };

  // ✅ Refactored: Using showSuccess/showError from useNotification
  const handleResolve = async (alertId) => {
    try {
      await hrApi.workload.resolveAlert(alertId);
      showSuccess('Alert risolto con successo');
      await refetch();
    } catch (err) {
      console.error('Error resolving alert:', err);
      showError('Errore nella risoluzione dell\'alert');
    }
  };

  // ✅ Refactored: Removed badge functions - using StatusBadge component
  // ✅ Refactored: Removed formatDateTime - using utility function

  const getSeverityIcon = (severity) => {
    const iconMap = {
      [ALERT_SEVERITY.CRITICAL]: '🚨',
      [ALERT_SEVERITY.WARNING]: '⚠️',
      [ALERT_SEVERITY.INFO]: 'ℹ️'
    };
    return iconMap[severity] || '•';
  };

  const getStats = () => {
    return {
      total: filteredAlerts.length,
      critical: filteredAlerts.filter(a => a.severity === 'Critical').length,
      warning: filteredAlerts.filter(a => a.severity === 'Warning').length,
      active: filteredAlerts.filter(a => a.status === 'Active').length
    };
  };

  const stats = getStats();

  if (loading) {
    return (
      <div className="alerts-list">
        <div className="loading">Caricamento alert...</div>
      </div>
    );
  }

  return (
    <div className="alerts-list">
      <div className="list-header">
        <div className="header-content">
          <h1>Gestione Alert Carico di Lavoro</h1>
          <p>Monitora e risolvi gli alert relativi al carico di lavoro</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr/workload')}>
          ← Torna alla Dashboard
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}
      {successMessage && <div className="success-message">{successMessage}</div>}

      {/* Stats Summary */}
      <div className="stats-summary">
        <div className="summary-card">
          <div className="summary-value">{stats.total}</div>
          <div className="summary-label">Totale Alert</div>
        </div>
        <div className="summary-card critical">
          <div className="summary-value">{stats.critical}</div>
          <div className="summary-label">Critici</div>
        </div>
        <div className="summary-card warning">
          <div className="summary-value">{stats.warning}</div>
          <div className="summary-label">Avvisi</div>
        </div>
        <div className="summary-card active">
          <div className="summary-value">{stats.active}</div>
          <div className="summary-label">Attivi</div>
        </div>
      </div>

      {/* Filters */}
      <div className="filters-section">
        <div className="filters-grid">
          <div className="filter-group">
            <label>Gravità</label>
            <select
              value={filters.severity}
              onChange={(e) => handleFilterChange('severity', e.target.value)}
            >
              <option value="">Tutte le gravità</option>
              <option value="Critical">Critico</option>
              <option value="Warning">Avviso</option>
              <option value="Info">Info</option>
            </select>
          </div>

          <div className="filter-group">
            <label>Tipo</label>
            <select
              value={filters.type}
              onChange={(e) => handleFilterChange('type', e.target.value)}
            >
              <option value="">Tutti i tipi</option>
              <option value="Overwork">Sovraccarico</option>
              <option value="Underwork">Sottoutilizzo</option>
              <option value="ConsecutiveOvertime">Straordinari Consecutivi</option>
              <option value="ExcessiveHours">Ore Eccessive</option>
            </select>
          </div>

          <div className="filter-group">
            <label>Stato</label>
            <select
              value={filters.status}
              onChange={(e) => handleFilterChange('status', e.target.value)}
            >
              <option value="">Tutti gli stati</option>
              <option value="Active">Attivi</option>
              <option value="Resolved">Risolti</option>
            </select>
          </div>
        </div>
      </div>

      {/* Alerts Cards */}
      {filteredAlerts.length === 0 ? (
        <div className="no-alerts">
          <div className="no-alerts-icon">✅</div>
          <h2>Nessun Alert</h2>
          <p>Non ci sono alert con i filtri selezionati</p>
        </div>
      ) : (
        <div className="alerts-container">
          {filteredAlerts.map(alert => (
            <div key={alert.id} className={`alert-card ${alert.severity.toLowerCase()}`}>
              <div className="alert-header">
                <div className="alert-badges">
                  {getSeverityBadge(alert.severity)}
                  {getStatusBadge(alert.status)}
                </div>
                <div className="alert-date">{formatDateTime(alert.createdAt)}</div>
              </div>

              <div className="alert-body">
                <div className="alert-employee">
                  <div className="employee-icon">👤</div>
                  <div className="employee-details">
                    <div className="employee-name">{alert.employeeName}</div>
                    <div className="employee-id">ID: {alert.employeeId}</div>
                  </div>
                </div>

                <div className="alert-message">
                  <strong>Tipo Alert:</strong> {alert.alertType}
                </div>

                <div className="alert-description">
                  {alert.message}
                </div>

                {alert.details && (
                  <div className="alert-details">
                    <strong>Dettagli:</strong> {alert.details}
                  </div>
                )}
              </div>

              <div className="alert-footer">
                {alert.status === 'Active' ? (
                  <button
                    className="btn-resolve"
                    onClick={() => handleResolve(alert.id)}
                  >
                    ✓ Segna come Risolto
                  </button>
                ) : (
                  <div className="resolved-info">
                    Risolto il {formatDateTime(alert.resolvedAt)}
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

export default AlertsList;
