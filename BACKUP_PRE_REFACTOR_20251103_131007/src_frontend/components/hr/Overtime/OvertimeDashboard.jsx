import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import './OvertimeDashboard.css';

function OvertimeDashboard() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [stats, setStats] = useState({
    totalPending: 0,
    totalApproved: 0,
    totalRejected: 0,
    monthlyHours: 0,
    yearlyHours: 0,
    pendingApproval: 0
  });
  const [recentOvertimes, setRecentOvertimes] = useState([]);
  const [error, setError] = useState('');

  useEffect(() => {
    loadDashboardData();
  }, []);

  const loadDashboardData = async () => {
    try {
      setLoading(true);
      setError('');

      // Get current month and year
      const now = new Date();
      const currentMonth = now.getMonth() + 1;
      const currentYear = now.getFullYear();

      // Load overtime records
      const overtimes = await hrApi.overtime.getAll();

      // Calculate statistics
      const pending = overtimes.filter(o => o.status === 'Pending').length;
      const approved = overtimes.filter(o => o.status === 'Approved').length;
      const rejected = overtimes.filter(o => o.status === 'Rejected').length;

      // Monthly hours (current month)
      const monthlyHours = overtimes
        .filter(o => {
          const overtimeDate = new Date(o.overtimeDate);
          return overtimeDate.getMonth() + 1 === currentMonth &&
                 overtimeDate.getFullYear() === currentYear &&
                 o.status === 'Approved';
        })
        .reduce((sum, o) => sum + o.hours, 0);

      // Yearly hours
      const yearlyHours = overtimes
        .filter(o => {
          const overtimeDate = new Date(o.overtimeDate);
          return overtimeDate.getFullYear() === currentYear &&
                 o.status === 'Approved';
        })
        .reduce((sum, o) => sum + o.hours, 0);

      setStats({
        totalPending: pending,
        totalApproved: approved,
        totalRejected: rejected,
        monthlyHours: monthlyHours.toFixed(1),
        yearlyHours: yearlyHours.toFixed(1),
        pendingApproval: pending
      });

      // Get recent overtimes (last 5)
      const sorted = [...overtimes].sort((a, b) =>
        new Date(b.overtimeDate) - new Date(a.overtimeDate)
      );
      setRecentOvertimes(sorted.slice(0, 5));

    } catch (err) {
      console.error('Error loading overtime dashboard:', err);
      setError('Errore nel caricamento dei dati straordinari');
    } finally {
      setLoading(false);
    }
  };

  const getStatusBadge = (status) => {
    const statusMap = {
      'Pending': { label: 'In Attesa', className: 'status-pending' },
      'Approved': { label: 'Approvato', className: 'status-approved' },
      'Rejected': { label: 'Rifiutato', className: 'status-rejected' }
    };
    const statusInfo = statusMap[status] || { label: status, className: '' };
    return <span className={`status-badge ${statusInfo.className}`}>{statusInfo.label}</span>;
  };

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString('it-IT', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    });
  };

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
        <h1>Gestione Straordinari</h1>
        <p>Monitora e gestisci le ore straordinarie del personale</p>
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
                    <td>{getStatusBadge(overtime.status)}</td>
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
