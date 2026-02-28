import React, { useState, useEffect } from 'react';
import { attendanceService } from '../../services/attendanceService';
import { usePolling } from '../../hooks/usePolling';
import './AlertsPanel.css';

function AlertsPanel({ departmentId = null }) {
  const [alerts, setAlerts] = useState(null);
  const [loading, setLoading] = useState(true);
  const [collapsed, setCollapsed] = useState(false);
  const [dismissedAlerts, setDismissedAlerts] = useState(() => {
    // Load dismissed alerts from localStorage on mount
    try {
      const stored = localStorage.getItem('dismissedAlerts');
      return stored ? JSON.parse(stored) : [];
    } catch (error) {
      console.error('Error loading dismissed alerts:', error);
      return [];
    }
  });

  // Fetch alerts
  const fetchAlerts = async () => {
    try {
      const data = await attendanceService.getAlerts(departmentId);
      setAlerts(data);
      setLoading(false);
    } catch (error) {
      console.error('Error loading alerts:', error);
      setLoading(false);
    }
  };

  // Save dismissed alerts to localStorage whenever it changes
  useEffect(() => {
    try {
      localStorage.setItem('dismissedAlerts', JSON.stringify(dismissedAlerts));
    } catch (error) {
      console.error('Error saving dismissed alerts:', error);
    }
  }, [dismissedAlerts]);

  // Clear old dismissed alerts (older than 24 hours)
  useEffect(() => {
    const now = Date.now();
    const oneDayAgo = now - (24 * 60 * 60 * 1000);
    const filtered = dismissedAlerts.filter(item => item.timestamp > oneDayAgo);
    if (filtered.length !== dismissedAlerts.length) {
      setDismissedAlerts(filtered);
    }
  }, [dismissedAlerts]);

  // Generate unique key for an alert
  const getAlertKey = (alert) => {
    return `${alert.type}-${alert.userId}-${new Date(alert.timestamp).toISOString().split('T')[0]}`;
  };

  // Check if alert is dismissed
  const isAlertDismissed = (alert) => {
    const key = getAlertKey(alert);
    return dismissedAlerts.some(item => item.key === key);
  };

  // Dismiss an alert
  const handleDismissAlert = (alert) => {
    const key = getAlertKey(alert);
    setDismissedAlerts(prev => [...prev, { key, timestamp: Date.now() }]);
  };

  // Clear all dismissed alerts
  const handleClearDismissed = () => {
    setDismissedAlerts([]);
  };

  // Initial fetch
  useEffect(() => {
    fetchAlerts();
  }, [departmentId]);

  // Auto-refresh every 60 seconds
  usePolling(fetchAlerts, 60000, true);

  // Get severity color
  const getSeverityColor = (severity) => {
    switch (severity) {
      case 'High':
        return '#ef4444';
      case 'Medium':
        return '#f59e0b';
      case 'Low':
        return '#3b82f6';
      default:
        return '#6b7280';
    }
  };

  // Get alert icon
  const getAlertIcon = (type) => {
    switch (type) {
      case 'LateArrival':
        return '⏰';
      case 'EarlyExit':
        return '🚪';
      case 'UnexpectedAbsence':
        return '❗';
      default:
        return '⚠️';
    }
  };

  // Get alert type label
  const getAlertTypeLabel = (type) => {
    switch (type) {
      case 'LateArrival':
        return 'Ritardo';
      case 'EarlyExit':
        return 'Uscita Anticipata';
      case 'UnexpectedAbsence':
        return 'Assenza Anomala';
      default:
        return 'Alert';
    }
  };

  // Format time
  const formatTime = (timestamp) => {
    const date = new Date(timestamp);
    return date.toLocaleTimeString('it-IT', {
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  if (loading) {
    return (
      <div className="alerts-panel">
        <div className="alerts-header">
          <h3>⚠️ Alert</h3>
        </div>
        <div className="alerts-loading">Caricamento...</div>
      </div>
    );
  }

  if (!alerts || alerts.totalAlerts === 0) {
    return (
      <div className="alerts-panel no-alerts">
        <div className="alerts-header">
          <h3>✅ Nessun Alert</h3>
        </div>
        <div className="alerts-empty">
          <p>Tutto regolare</p>
        </div>
      </div>
    );
  }

  // Filter out dismissed alerts
  const lateArrivals = alerts.lateArrivals || [];
  const earlyExits = alerts.earlyExits || [];
  const unexpectedAbsences = alerts.unexpectedAbsences || [];

  const allAlerts = [
    ...lateArrivals,
    ...earlyExits,
    ...unexpectedAbsences
  ]
    .filter(alert => !isAlertDismissed(alert))
    .sort((a, b) => {
      // Sort by severity first, then by timestamp
      const severityOrder = { High: 0, Medium: 1, Low: 2 };
      const severityDiff = severityOrder[a.severity] - severityOrder[b.severity];
      if (severityDiff !== 0) return severityDiff;
      return new Date(b.timestamp) - new Date(a.timestamp);
    });

  const visibleAlertCount = allAlerts.length;
  const dismissedCount = dismissedAlerts.length;

  // If all alerts are dismissed, show "no alerts" state
  if (visibleAlertCount === 0 && dismissedCount > 0) {
    return (
      <div className="alerts-panel no-alerts">
        <div className="alerts-header">
          <h3>✅ Alert Archiviati</h3>
        </div>
        <div className="alerts-empty">
          <p>{dismissedCount} alert archiviati</p>
          <button className="restore-btn" onClick={handleClearDismissed}>
            Ripristina tutti
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className={`alerts-panel ${collapsed ? 'collapsed' : ''}`}>
      <div className="alerts-header" onClick={() => setCollapsed(!collapsed)}>
        <h3>
          ⚠️ Alert <span className="alert-count">{visibleAlertCount}</span>
          {dismissedCount > 0 && (
            <span className="dismissed-count" title={`${dismissedCount} alert archiviati`}>
              ({dismissedCount} archiviati)
            </span>
          )}
        </h3>
        <div className="header-actions">
          {dismissedCount > 0 && !collapsed && (
            <button
              className="restore-all-btn"
              onClick={(e) => {
                e.stopPropagation();
                handleClearDismissed();
              }}
              title="Ripristina tutti gli alert archiviati"
            >
              Ripristina
            </button>
          )}
          <button className="collapse-btn">
            {collapsed ? '▼' : '▲'}
          </button>
        </div>
      </div>

      {!collapsed && (
        <div className="alerts-content">
          <div className="alerts-summary">
            {lateArrivals.length > 0 && (
              <div className="summary-item late">
                ⏰ {lateArrivals.length} Ritardi
              </div>
            )}
            {earlyExits.length > 0 && (
              <div className="summary-item early">
                🚪 {earlyExits.length} Uscite Anticipate
              </div>
            )}
            {unexpectedAbsences.length > 0 && (
              <div className="summary-item absence">
                ❗ {unexpectedAbsences.length} Assenze Anomale
              </div>
            )}
          </div>

          <div className="alerts-list">
            {allAlerts.map((alert, index) => (
              <div
                key={`${alert.type}-${alert.userId}-${index}`}
                className="alert-item"
                style={{ borderLeftColor: getSeverityColor(alert.severity) }}
              >
                <div className="alert-icon">
                  {getAlertIcon(alert.type)}
                </div>
                <div className="alert-content">
                  <div className="alert-header-row">
                    <span className="alert-user">{alert.userName}</span>
                    <span
                      className="alert-severity"
                      style={{ backgroundColor: getSeverityColor(alert.severity) }}
                    >
                      {alert.severity}
                    </span>
                  </div>
                  <div className="alert-message">{alert.message}</div>
                  <div className="alert-meta">
                    <span className="alert-type">{getAlertTypeLabel(alert.type)}</span>
                    {alert.departmentName && (
                      <span className="alert-dept">{alert.departmentName}</span>
                    )}
                    <span className="alert-time">{formatTime(alert.timestamp)}</span>
                  </div>
                </div>
                <button
                  className="dismiss-btn"
                  onClick={() => handleDismissAlert(alert)}
                  title="Archivia alert"
                  aria-label={`Archivia alert per ${alert.userName}`}
                >
                  ✕
                </button>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

export default AlertsPanel;
