import React, { useState, useEffect } from 'react';
import { useAuth } from '../../context/AuthContext';
import { timeEntriesService } from '../../services/timeentries';
import { formatDateTime, formatDate } from '../../utils/dateHelpers';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, BarChart, Bar } from 'recharts';
import './History.css';

const History = () => {
  const { user } = useAuth();
  const [entries, setEntries] = useState([]);
  const [sessions, setSessions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [view, setView] = useState('entries'); // 'entries' or 'sessions'
  const [filters, setFilters] = useState({
    startDate: '',
    endDate: '',
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [entriesData, sessionsData] = await Promise.all([
        timeEntriesService.getMyTimeEntries(
          filters.startDate || undefined,
          filters.endDate || undefined
        ),
        timeEntriesService.getMyWorkSessions(
          filters.startDate || undefined,
          filters.endDate || undefined
        ),
      ]);

      setEntries(entriesData);
      setSessions(sessionsData);
    } catch (error) {
      console.error('Errore nel caricamento dello storico:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleApplyFilters = () => {
    setLoading(true);
    loadData();
  };

  const handleClearFilters = () => {
    setFilters({ startDate: '', endDate: '' });
    setTimeout(() => {
      setLoading(true);
      loadData();
    }, 100);
  };

  // Calcola statistiche
  const totalHours = sessions.reduce((sum, session) => sum + (session.duration || 0), 0);
  const avgHoursPerDay = sessions.length > 0 ? Math.round(totalHours / sessions.length) : 0;
  const totalDays = sessions.length;

  // Dati per grafici
  const dailyHoursData = sessions
    .filter((s) => s.duration)
    .map((s) => ({
      date: formatDate(s.date),
      ore: Math.round((s.duration / 60) * 10) / 10,
    }))
    .reverse()
    .slice(-14); // Ultime 2 settimane

  const entryTypeData = [
    {
      name: 'Entrate',
      count: entries.filter((e) => e.entryType === 'Entry').length,
    },
    {
      name: 'Uscite',
      count: entries.filter((e) => e.entryType === 'Exit').length,
    },
  ];

  if (loading) {
    return <div className="loading">Caricamento...</div>;
  }

  return (
    <div className="history-container">
      <div className="history-header">
        <h1>📅 Il Mio Storico</h1>
        <div className="view-toggle">
          <button
            className={`toggle-btn ${view === 'entries' ? 'active' : ''}`}
            onClick={() => setView('entries')}
          >
            Timbrature
          </button>
          <button
            className={`toggle-btn ${view === 'sessions' ? 'active' : ''}`}
            onClick={() => setView('sessions')}
          >
            Sessioni
          </button>
        </div>
      </div>

      {/* Filters */}
      <div className="filters-panel">
        <div className="filter-group">
          <label>Data Inizio</label>
          <input
            type="date"
            value={filters.startDate}
            onChange={(e) =>
              setFilters({ ...filters, startDate: e.target.value })
            }
          />
        </div>

        <div className="filter-group">
          <label>Data Fine</label>
          <input
            type="date"
            value={filters.endDate}
            onChange={(e) => setFilters({ ...filters, endDate: e.target.value })}
          />
        </div>

        <div className="filter-actions">
          <button className="btn btn-primary" onClick={handleApplyFilters}>
            Applica
          </button>
          <button className="btn btn-secondary" onClick={handleClearFilters}>
            Reset
          </button>
        </div>
      </div>

      {/* Statistics Cards */}
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon">⏰</div>
          <div className="stat-content">
            <div className="stat-value">{Math.round(totalHours / 60)}h</div>
            <div className="stat-label">Ore Totali</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon">📊</div>
          <div className="stat-content">
            <div className="stat-value">
              {Math.floor(avgHoursPerDay / 60)}h {avgHoursPerDay % 60}m
            </div>
            <div className="stat-label">Media Giornaliera</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon">📅</div>
          <div className="stat-content">
            <div className="stat-value">{totalDays}</div>
            <div className="stat-label">Giorni Lavorati</div>
          </div>
        </div>

        <div className="stat-card">
          <div className="stat-icon">🔢</div>
          <div className="stat-content">
            <div className="stat-value">{entries.length}</div>
            <div className="stat-label">Timbrature Totali</div>
          </div>
        </div>
      </div>

      {/* Charts */}
      <div className="charts-grid">
        <div className="chart-card">
          <h3>Ore Lavorate per Giorno (Ultime 2 Settimane)</h3>
          <ResponsiveContainer width="100%" height={300}>
            <LineChart data={dailyHoursData}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="date" angle={-45} textAnchor="end" height={80} />
              <YAxis />
              <Tooltip />
              <Legend />
              <Line
                type="monotone"
                dataKey="ore"
                stroke="#667eea"
                strokeWidth={2}
                name="Ore"
              />
            </LineChart>
          </ResponsiveContainer>
        </div>

        <div className="chart-card">
          <h3>Entrate vs Uscite</h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={entryTypeData}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="name" />
              <YAxis />
              <Tooltip />
              <Bar dataKey="count" fill="#667eea" />
            </BarChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* Data View */}
      {view === 'entries' ? (
        <div className="entries-view">
          <h3>🕐 Timbrature ({entries.length})</h3>
          <div className="entries-list">
            {entries.map((entry) => (
              <div key={entry.id} className="entry-card">
                <div className="entry-header">
                  <span
                    className={`entry-badge ${entry.entryType === 'Entry' ? 'badge-success' : 'badge-danger'}`}
                  >
                    {entry.entryType === 'Entry' ? '🟢 Entrata' : '🔴 Uscita'}
                  </span>
                  <span className="entry-date">
                    {formatDateTime(entry.timestamp)}
                  </span>
                </div>
                <div className="entry-details">
                  <div className="entry-detail">
                    <span className="label">Tipo Badge:</span>
                    <span className="value">{entry.badgeType}</span>
                  </div>
                  <div className="entry-detail">
                    <span className="label">Badge Code:</span>
                    <code className="badge-code">{entry.badgeCode}</code>
                  </div>
                </div>
              </div>
            ))}

            {entries.length === 0 && (
              <div className="empty-state">
                <p>Nessuna timbratura nel periodo selezionato</p>
              </div>
            )}
          </div>
        </div>
      ) : (
        <div className="sessions-view">
          <h3>📋 Sessioni di Lavoro ({sessions.length})</h3>
          <div className="sessions-list">
            {sessions.map((session) => (
              <div key={session.id} className="session-card">
                <div className="session-header">
                  <span className="session-date">
                    {formatDate(session.date)}
                  </span>
                  {session.isOpen ? (
                    <span className="session-badge badge-warning">In Corso</span>
                  ) : (
                    <span className="session-badge badge-success">Completata</span>
                  )}
                </div>
                <div className="session-details">
                  <div className="session-time">
                    <div className="time-block">
                      <span className="time-label">Entrata</span>
                      <span className="time-value">
                        {new Date(session.entryTime).toLocaleTimeString('it-IT', {
                          hour: '2-digit',
                          minute: '2-digit',
                        })}
                      </span>
                    </div>
                    <div className="time-separator">→</div>
                    <div className="time-block">
                      <span className="time-label">Uscita</span>
                      <span className="time-value">
                        {session.exitTime
                          ? new Date(session.exitTime).toLocaleTimeString('it-IT', {
                              hour: '2-digit',
                              minute: '2-digit',
                            })
                          : '-'}
                      </span>
                    </div>
                  </div>
                  <div className="session-duration">
                    <span className="duration-icon">⏱️</span>
                    <span className="duration-value">
                      {session.durationFormatted}
                    </span>
                  </div>
                </div>
              </div>
            ))}

            {sessions.length === 0 && (
              <div className="empty-state">
                <p>Nessuna sessione di lavoro nel periodo selezionato</p>
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  );
};

export default History;
