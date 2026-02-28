import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { ppeService } from '../../services/ppeService';
import './PPEDashboard.css';

function PPEDashboard() {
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
      const data = await ppeService.getDashboard();
      setDashboard(data);
      setError(null);
    } catch (err) {
      console.error('Error loading PPE dashboard:', err);
      setError('Errore nel caricamento della dashboard DPI');
    } finally {
      setLoading(false);
    }
  };

  const formatDate = (date) => {
    return new Date(date).toLocaleDateString('it-IT');
  };

  const getStatusBadge = (status) => {
    const statusMap = {
      'InStock': { label: 'Disponibile', className: 'success' },
      'Assigned': { label: 'Assegnato', className: 'warning' },
      'InUse': { label: 'In Uso', className: 'info' },
      'Damaged': { label: 'Danneggiato', className: 'danger' },
      'Retired': { label: 'Dismesso', className: 'secondary' }
    };
    const info = statusMap[status] || { label: status, className: 'secondary' };
    return <span className={`status-badge ${info.className}`}>{info.label}</span>;
  };

  if (loading) {
    return (
      <div className="ppe-dashboard">
        <div className="loading-state">
          <div className="spinner"></div>
          <p>Caricamento dashboard DPI...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="ppe-dashboard">
        <div className="error-message">
          <span>⚠️</span>
          <p>{error}</p>
          <button onClick={loadDashboard}>Riprova</button>
        </div>
      </div>
    );
  }

  return (
    <div className="ppe-dashboard">
      {/* Header */}
      <div className="dashboard-header">
        <h1>🦺 Dashboard DPI</h1>
        <div className="header-actions">
          <button className="btn-primary" onClick={() => navigate('/safety/ppe/types')}>
            Gestisci Tipologie
          </button>
          <button className="btn-primary" onClick={() => navigate('/safety/ppe/items')}>
            Gestisci Articoli
          </button>
        </div>
      </div>

      {/* Stats Cards */}
      <div className="stats-grid">
        <div className="stat-card primary">
          <div className="stat-icon">📦</div>
          <div className="stat-content">
            <div className="stat-value">{dashboard.totalItems}</div>
            <div className="stat-label">Articoli Totali</div>
          </div>
        </div>

        <div className="stat-card success">
          <div className="stat-icon">✅</div>
          <div className="stat-content">
            <div className="stat-value">{dashboard.availableItems}</div>
            <div className="stat-label">Disponibili</div>
          </div>
        </div>

        <div className="stat-card warning">
          <div className="stat-icon">👤</div>
          <div className="stat-content">
            <div className="stat-value">{dashboard.assignedItems}</div>
            <div className="stat-label">Assegnati</div>
          </div>
        </div>

        <div className="stat-card danger">
          <div className="stat-icon">⚠️</div>
          <div className="stat-content">
            <div className="stat-value">{dashboard.expiringItems}</div>
            <div className="stat-label">In Scadenza</div>
          </div>
        </div>

        <div className="stat-card secondary">
          <div className="stat-icon">🔧</div>
          <div className="stat-content">
            <div className="stat-value">{dashboard.damagedItems}</div>
            <div className="stat-label">Danneggiati</div>
          </div>
        </div>

        <div className="stat-card info">
          <div className="stat-icon">📋</div>
          <div className="stat-content">
            <div className="stat-value">{dashboard.totalTypes}</div>
            <div className="stat-label">Tipologie</div>
          </div>
        </div>
      </div>

      {/* Expiring Items */}
      {dashboard.expiringItemsList.length > 0 && (
        <div className="section-card">
          <div className="section-header">
            <h2>⏰ DPI in Scadenza (prossimi 30 giorni)</h2>
            <span className="badge danger">{dashboard.expiringItemsList.length}</span>
          </div>
          <div className="table-container">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Seriale</th>
                  <th>Tipo</th>
                  <th>Categoria</th>
                  <th>Data Scadenza</th>
                  <th>Giorni Rimanenti</th>
                  <th>Stato</th>
                  <th>Azioni</th>
                </tr>
              </thead>
              <tbody>
                {dashboard.expiringItemsList.map(item => (
                  <tr key={item.id}>
                    <td><strong>{item.serialNumber}</strong></td>
                    <td>{item.ppeTypeName}</td>
                    <td>
                      <span className="category-badge">{item.ppeTypeCategory}</span>
                    </td>
                    <td>{formatDate(item.expiryDate)}</td>
                    <td>
                      <span className={`days-badge ${item.daysUntilExpiry <= 7 ? 'critical' : 'warning'}`}>
                        {item.daysUntilExpiry} giorni
                      </span>
                    </td>
                    <td>{getStatusBadge(item.status)}</td>
                    <td>
                      <button
                        className="btn-small"
                        onClick={() => navigate(`/safety/ppe/items/${item.id}`)}
                      >
                        Dettagli
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {/* Recent Assignments */}
      {dashboard.recentAssignments.length > 0 && (
        <div className="section-card">
          <div className="section-header">
            <h2>📝 Assegnazioni Recenti</h2>
          </div>
          <div className="table-container">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Data</th>
                  <th>Dipendente</th>
                  <th>Dipartimento</th>
                  <th>DPI</th>
                  <th>Seriale</th>
                  <th>Stato</th>
                  <th>Giorni</th>
                </tr>
              </thead>
              <tbody>
                {dashboard.recentAssignments.map(assignment => (
                  <tr key={assignment.id}>
                    <td>{formatDate(assignment.assignedDate)}</td>
                    <td><strong>{assignment.userFullName}</strong></td>
                    <td>{assignment.departmentName || '-'}</td>
                    <td>{assignment.ppeTypeName}</td>
                    <td>{assignment.ppeItemSerialNumber}</td>
                    <td>{getStatusBadge(assignment.status)}</td>
                    <td>{assignment.daysAssigned || '-'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}

export default PPEDashboard;
