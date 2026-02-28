import React, { useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import { useApiData } from '../../../hooks';
import { OVERTIME_STATUS } from '../../../constants';
import { formatDate } from '../../../utils';
import StatusBadge from '../../../components/ui/StatusBadge';
import './OvertimeDashboard.css';

function OvertimeDashboard() {
  const navigate = useNavigate();

  // ✅ Refactored: useApiData hook replaces manual loading/error/data state
  const { data: overtimes, loading, error } = useApiData(
    () => hrApi.overtime.getAll(),
    [],
    { errorMessage: 'Errore nel caricamento dei dati straordinari' }
  );

  // ✅ Refactored: useMemo for calculated stats
  const stats = useMemo(() => {
    if (!overtimes) return {
      totalPending: 0,
      totalApproved: 0,
      totalRejected: 0,
      monthlyHours: 0,
      yearlyHours: 0,
      pendingApproval: 0
    };

    const now = new Date();
    const currentMonth = now.getMonth() + 1;
    const currentYear = now.getFullYear();

    // ✅ Refactored: Using constants instead of magic strings
    const pending = overtimes.filter(o => o.status === OVERTIME_STATUS.PENDING).length;
    const approved = overtimes.filter(o => o.status === OVERTIME_STATUS.APPROVED).length;
    const rejected = overtimes.filter(o => o.status === OVERTIME_STATUS.REJECTED).length;

    // Monthly hours
    const monthlyHours = overtimes
      .filter(o => {
        const overtimeDate = new Date(o.overtimeDate);
        return overtimeDate.getMonth() + 1 === currentMonth &&
               overtimeDate.getFullYear() === currentYear &&
               o.status === OVERTIME_STATUS.APPROVED;
      })
      .reduce((sum, o) => sum + o.hours, 0);

    // Yearly hours
    const yearlyHours = overtimes
      .filter(o => {
        const overtimeDate = new Date(o.overtimeDate);
        return overtimeDate.getFullYear() === currentYear &&
               o.status === OVERTIME_STATUS.APPROVED;
      })
      .reduce((sum, o) => sum + o.hours, 0);

    return {
      totalPending: pending,
      totalApproved: approved,
      totalRejected: rejected,
      monthlyHours: monthlyHours.toFixed(1),
      yearlyHours: yearlyHours.toFixed(1),
      pendingApproval: pending
    };
  }, [overtimes]);

  // ✅ Refactored: useMemo for recent overtimes
  const recentOvertimes = useMemo(() => {
    if (!overtimes) return [];
    return [...overtimes]
      .sort((a, b) => new Date(b.overtimeDate) - new Date(a.overtimeDate))
      .slice(0, 5);
  }, [overtimes]);

  // ✅ Refactored: Removed getStatusBadge - now using StatusBadge component
  // ✅ Refactored: Removed formatDate - now using utility function

  if (loading) {
    return (
      <div className="overtime-dashboard">
        <div className="loading">Caricamento dashboard straordinari...</div>
      </div>
    );
  }

  return (
    <div className="overtime-dashboard">
      <div className="dashboard-header">
        <div className="header-content">
          <h1>Gestione Straordinari</h1>
          <p>Monitora e gestisci le ore straordinarie del personale</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr')}>
          ← Torna a HR Dashboard
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Statistics Cards */}
      <div className="stats-grid">
        <div className="stat-card pending">
          <div className="stat-icon">⏳</div>
          <div className="stat-info">
            <div className="stat-value">{stats.totalPending}</div>
            <div className="stat-label">In Attesa</div>
          </div>
        </div>

        <div className="stat-card approved">
          <div className="stat-icon">✓</div>
          <div className="stat-info">
            <div className="stat-value">{stats.totalApproved}</div>
            <div className="stat-label">Approvati</div>
          </div>
        </div>

        <div className="stat-card rejected">
          <div className="stat-icon">✗</div>
          <div className="stat-info">
            <div className="stat-value">{stats.totalRejected}</div>
            <div className="stat-label">Rifiutati</div>
          </div>
        </div>

        <div className="stat-card monthly">
          <div className="stat-icon">📅</div>
          <div className="stat-info">
            <div className="stat-value">{stats.monthlyHours}h</div>
            <div className="stat-label">Ore Mensili</div>
          </div>
        </div>

        <div className="stat-card yearly">
          <div className="stat-icon">📊</div>
          <div className="stat-info">
            <div className="stat-value">{stats.yearlyHours}h</div>
            <div className="stat-label">Ore Annuali</div>
          </div>
        </div>

        <div className="stat-card action">
          <div className="stat-icon">⚠️</div>
          <div className="stat-info">
            <div className="stat-value">{stats.pendingApproval}</div>
            <div className="stat-label">Da Approvare</div>
          </div>
        </div>
      </div>

      {/* Quick Actions */}
      <div className="quick-actions">
        <h2>Azioni Rapide</h2>
        <div className="actions-grid">
          <div className="action-card" onClick={() => navigate('/hr/overtime/list')}>
            <div className="action-icon">📋</div>
            <h3>Tutti gli Straordinari</h3>
            <p>Visualizza e gestisci tutti i record di straordinari</p>
          </div>

          <div className="action-card" onClick={() => navigate('/hr/overtime/approval')}>
            <div className="action-icon">✅</div>
            <h3>Approva Straordinari</h3>
            <p>Gestisci le richieste in attesa di approvazione</p>
          </div>

          <div className="action-card" onClick={() => navigate('/hr/overtime/summary')}>
            <div className="action-icon">📈</div>
            <h3>Riepilogo Mensile</h3>
            <p>Visualizza statistiche e report dettagliati</p>
          </div>
        </div>
      </div>

      {/* Recent Overtime Records */}
      <div className="recent-section">
        <div className="section-header">
          <h2>Ultimi Straordinari Registrati</h2>
          <button
            className="btn-view-all"
            onClick={() => navigate('/hr/overtime/list')}
          >
            Visualizza Tutti →
          </button>
        </div>

        {recentOvertimes.length === 0 ? (
          <div className="no-data">
            <p>Nessuno straordinario registrato</p>
          </div>
        ) : (
          <div className="overtime-table">
            <table>
              <thead>
                <tr>
                  <th>Dipendente</th>
                  <th>Data</th>
                  <th>Ore</th>
                  <th>Tipo</th>
                  <th>Stato</th>
                  <th>Note</th>
                </tr>
              </thead>
              <tbody>
                {recentOvertimes.map(overtime => (
                  <tr key={overtime.id}>
                    <td className="employee-name">
                      {overtime.employeeName || `ID: ${overtime.employeeId}`}
                    </td>
                    <td>{formatDate(overtime.overtimeDate)}</td>
                    <td className="hours">{overtime.hours}h</td>
                    <td>
                      <span className={`type-badge type-${overtime.overtimeType?.toLowerCase()}`}>
                        {overtime.overtimeType}
                      </span>
                    </td>
                    <td>
                      <StatusBadge status={overtime.status} type="overtime" />
                    </td>
                    <td className="notes">{overtime.notes || '-'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}

export default OvertimeDashboard;
