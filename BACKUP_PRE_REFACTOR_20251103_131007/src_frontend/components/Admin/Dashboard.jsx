import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { statisticsService } from '../../services/statistics';
import { timeEntriesService } from '../../services/timeentries';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, PieChart, Pie, Cell } from 'recharts';
import './Admin.css';

const COLORS = ['#667eea', '#28a745', '#dc3545', '#ffc107'];

const AdminDashboard = () => {
  const [stats, setStats] = useState(null);
  const [presentEmployees, setPresentEmployees] = useState([]);
  const [recentEntries, setRecentEntries] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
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
    return <div className="loading">Caricamento dashboard...</div>;
  }

  // Dati per grafico presenze
  const presenceData = [
    { name: 'Presenti', value: stats.presentToday, color: '#28a745' },
    { name: 'Assenti', value: stats.absentToday, color: '#dc3545' },
  ];

  // Dati per grafico timbrature per tipo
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

  return (
    <div className="admin-dashboard">
      <div className="dashboard-header">
        <h1>📊 Dashboard Amministratore</h1>
        <p>Panoramica generale del sistema</p>
      </div>

      {/* Cards Statistiche */}
      <div className="stats-grid">
        <div className="stat-card stat-primary">
          <div className="stat-icon">👥</div>
          <div className="stat-content">
            <div className="stat-value">{stats.totalEmployees}</div>
            <div className="stat-label">Dipendenti Totali</div>
          </div>
        </div>

        <div className="stat-card stat-success">
          <div className="stat-icon">✅</div>
          <div className="stat-content">
            <div className="stat-value">{stats.presentToday}</div>
            <div className="stat-label">Presenti Oggi</div>
          </div>
        </div>

        <div className="stat-card stat-warning">
          <div className="stat-icon">❌</div>
          <div className="stat-content">
            <div className="stat-value">{stats.absentToday}</div>
            <div className="stat-label">Assenti Oggi</div>
          </div>
        </div>

        <div className="stat-card stat-info">
          <div className="stat-icon">⏰</div>
          <div className="stat-content">
            <div className="stat-value">{stats.totalEntriesToday}</div>
            <div className="stat-label">Timbrature Oggi</div>
          </div>
        </div>
      </div>

      {/* Grafici */}
      <div className="charts-grid">
        <div className="chart-card">
          <h3>Presenze Odierne</h3>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={presenceData}
                cx="50%"
                cy="50%"
                labelLine={false}
                label={({ name, value }) => `${name}: ${value}`}
                outerRadius={100}
                fill="#8884d8"
                dataKey="value"
              >
                {presenceData.map((entry, index) => (
                  <Cell key={`cell-${index}`} fill={entry.color} />
                ))}
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </div>

        <div className="chart-card">
          <h3>Timbrature Recenti (Ultime 10)</h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={entryTypeData}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="name" />
              <YAxis />
              <Tooltip />
              <Legend />
              <Bar dataKey="count" fill="#667eea" />
            </BarChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* Quick Actions */}
      <div className="quick-actions">
        <h3>Azioni Rapide</h3>
        <div className="action-buttons-grid">
          <Link to="/admin/users" className="action-card">
            <div className="action-icon">👥</div>
            <div className="action-label">Gestisci Utenti</div>
          </Link>
          <Link to="/admin/departments" className="action-card">
            <div className="action-icon">🏢</div>
            <div className="action-label">Gestisci Reparti</div>
          </Link>
          <Link to="/admin/timeentries" className="action-card">
            <div className="action-icon">⏰</div>
            <div className="action-label">Visualizza Timbrature</div>
          </Link>
          <Link to="/scanner" className="action-card">
            <div className="action-icon">📷</div>
            <div className="action-label">Modalità Lettore</div>
          </Link>
        </div>
      </div>

      {/* Dipendenti Presenti */}
      <div className="present-employees">
        <h3>👤 Dipendenti Presenti in Sede ({presentEmployees.length})</h3>
        <div className="employees-list">
          {presentEmployees.map((emp) => (
            <div key={emp.userId} className="employee-item">
              <div className="employee-avatar">
                {emp.userFullName.charAt(0).toUpperCase()}
              </div>
              <div className="employee-info">
                <div className="employee-name">{emp.userFullName}</div>
                <div className="employee-dept">{emp.departmentName || 'N/A'}</div>
              </div>
              <div className="employee-time">
                {new Date(emp.entryTime).toLocaleTimeString('it-IT', {
                  hour: '2-digit',
                  minute: '2-digit',
                })}
              </div>
            </div>
          ))}

          {presentEmployees.length === 0 && (
            <div className="empty-state">
              <p>Nessun dipendente in sede</p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default AdminDashboard;
