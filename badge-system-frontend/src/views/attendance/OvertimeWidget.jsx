import React, { useState, useEffect } from 'react';
import { usePolling } from '../../hooks/usePolling';
import { attendanceService } from '../../services/attendanceService';
import './OvertimeWidget.css';

function OvertimeWidget({ departmentId }) {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [isExpanded, setIsExpanded] = useState(false);

  // Fetch overtime summary
  const fetchData = async () => {
    try {
      setError(null);
      const result = await attendanceService.getOvertimeSummary(departmentId);
      setData(result);
      setLoading(false);
    } catch (err) {
      console.error('Error fetching overtime summary:', err);
      setError(err.message || 'Errore nel caricamento dati straordinari');
      setLoading(false);
    }
  };

  // Initial fetch
  useEffect(() => {
    fetchData();
  }, [departmentId]);

  // Auto-refresh every 60 seconds
  usePolling(fetchData, 60000, true);

  if (loading && !data) {
    return (
      <div className="overtime-widget loading">
        <div className="widget-header">
          <h3>Straordinari</h3>
        </div>
        <div className="widget-body">
          <p>Caricamento...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="overtime-widget error">
        <div className="widget-header">
          <h3>Straordinari</h3>
        </div>
        <div className="widget-body">
          <p className="error-text">{error}</p>
        </div>
      </div>
    );
  }

  if (!data) return null;

  const hasPendingApprovals = (data.pendingApprovalsCount || 0) > 0;
  const pendingApprovals = data.pendingApprovals || [];

  return (
    <div className={`overtime-widget ${isExpanded ? 'expanded' : ''}`}>
      <div className="widget-header" onClick={() => setIsExpanded(!isExpanded)}>
        <h3>
          Straordinari
          {hasPendingApprovals && (
            <span className="pending-badge" title="Approvazioni in sospeso">
              {data.pendingApprovalsCount}
            </span>
          )}
        </h3>
        <button
          className="expand-btn"
          aria-label={isExpanded ? 'Comprimi widget' : 'Espandi widget'}
          aria-expanded={isExpanded}
        >
          {isExpanded ? '▼' : '▶'}
        </button>
      </div>

      <div className="widget-body">
        {/* Summary Stats */}
        <div className="overtime-stats">
          <div className="stat-item">
            <span className="stat-label">Oggi</span>
            <span className="stat-value">{(data.todayOvertimeHours || 0).toFixed(1)}h</span>
          </div>
          <div className="stat-item">
            <span className="stat-label">Settimana</span>
            <span className="stat-value">{(data.weekOvertimeHours || 0).toFixed(1)}h</span>
          </div>
          <div className="stat-item highlight">
            <span className="stat-label">Da Approvare</span>
            <span className="stat-value">{data.pendingApprovalsCount || 0}</span>
          </div>
        </div>

        {/* Expanded: Pending Approvals List */}
        {isExpanded && pendingApprovals.length > 0 && (
          <div className="pending-approvals">
            <h4>Approvazioni in Sospeso</h4>
            <div className="approvals-list">
              {pendingApprovals.map((approval) => (
                <div key={approval.id} className="approval-item">
                  <div className="approval-info">
                    <span className="employee-name">{approval.userName}</span>
                    {approval.departmentName && (
                      <span className="department-name">{approval.departmentName}</span>
                    )}
                  </div>
                  <div className="approval-details">
                    <span className="approval-date">
                      {new Date(approval.date).toLocaleDateString('it-IT', {
                        day: '2-digit',
                        month: '2-digit'
                      })}
                    </span>
                    <span className="approval-hours">{approval.overtimeHours.toFixed(1)}h</span>
                  </div>
                </div>
              ))}
            </div>
            <a href="/hr/overtime/approval" className="view-all-link">
              Vedi tutte le approvazioni →
            </a>
          </div>
        )}

        {/* No pending approvals message */}
        {isExpanded && pendingApprovals.length === 0 && (
          <div className="no-pending">
            <p>Nessuna approvazione in sospeso</p>
          </div>
        )}
      </div>
    </div>
  );
}

export default OvertimeWidget;
