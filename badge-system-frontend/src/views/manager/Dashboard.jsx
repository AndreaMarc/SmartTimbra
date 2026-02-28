import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { statisticsService } from '../../services/statistics';
import { usersService } from '../../services/users';
import { timeEntriesService } from '../../services/timeentries';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, LineChart, Line } from 'recharts';
import { formatDateTime } from '../../utils/dateHelpers';
import './Manager.css';

const ManagerDashboard = () => {
  const navigate = useNavigate();
  const { user } = useAuth();
  const [stats, setStats] = useState(null);
  const [presentEmployees, setPresentEmployees] = useState([]);
  const [absentEmployees, setAbsentEmployees] = useState([]);
  const [teamMembers, setTeamMembers] = useState([]);
  const [recentEntries, setRecentEntries] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (user?.departmentId) {
      loadData();
    }
  }, [user]);

  const loadData = async () => {
    try {
      const [statsData, presentData, absentData, teamData] = await Promise.all([
        statisticsService.getDepartmentStats(user.departmentId),
        statisticsService.getPresentEmployees(user.departmentId),
        statisticsService.getAbsentEmployees(user.departmentId),
        usersService.getUsersByDepartment(user.departmentId),
      ]);

      setStats(statsData);
      setPresentEmployees(presentData);
      setAbsentEmployees(absentData);
      setTeamMembers(teamData);

      // Carica timbrature recenti del team
      const entries = [];
      for (const member of teamData.slice(0, 5)) {
        try {
          const memberEntries = await timeEntriesService.getUserTimeEntries(member.id);
          entries.push(...memberEntries.slice(0, 3));
        } catch (error) {
          console.error(`Errore caricamento timbrature per ${member.fullName}:`, error);
        }
      }
      setRecentEntries(entries.sort((a, b) => new Date(b.timestamp) - new Date(a.timestamp)).slice(0, 10));
    } catch (error) {
      console.error('Errore nel caricamento dei dati:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return <div className="loading">Caricamento dashboard...</div>;
  }

  if (!user?.departmentId) {
    return (
      <div className="empty-state">
        <h2>Nessun Reparto Assegnato</h2>
        <p>Non hai un reparto assegnato. Contatta l'amministratore.</p>
      </div>
    );
  }

  // Dati per grafico presenze team
  const teamPresenceData = [
    { name: 'Presenti', value: stats.presentToday, fill: '#28a745' },
    { name: 'Assenti', value: stats.absentToday, fill: '#dc3545' },
  ];

  // Dati per grafico timbrature per dipendente
  const entriesByEmployee = teamMembers.map((member) => {
    const memberEntries = recentEntries.filter((e) => e.userId === member.id);
    return {
      name: member.firstName,
      timbrature: memberEntries.length,
    };
  }).slice(0, 10);

  return (
    <div className="manager-dashboard">
      <div className="dashboard-header">
        <h1>👔 Dashboard Manager</h1>
        <p>{stats.departmentName}</p>
      </div>

      {/* Cards Statistiche */}
      <div className="stats-grid">
        <div className="stat-card stat-primary">
          <div className="stat-icon">👥</div>
          <div className="stat-content">
            <div className="stat-value">{stats.totalEmployees}</div>
            <div className="stat-label">Dipendenti Team</div>
          </div>
        </div>

        <div
          className="stat-card stat-success"
          onClick={() => navigate('/attendance/live')}
          style={{ cursor: 'pointer' }}
          title="Clicca per visualizzare le presenze in tempo reale"
        >
          <div className="stat-icon">✅</div>
          <div className="stat-content">
            <div className="stat-value">{stats.presentToday}</div>
            <div className="stat-label">Presenti Oggi</div>
          </div>
        </div>

        <div
          className="stat-card stat-warning"
          onClick={() => navigate('/attendance/live')}
          style={{ cursor: 'pointer' }}
          title="Clicca per visualizzare le presenze in tempo reale"
        >
          <div className="stat-icon">❌</div>
          <div className="stat-content">
            <div className="stat-value">{stats.absentToday}</div>
            <div className="stat-label">Assenti Oggi</div>
          </div>
        </div>

        <div className="stat-card stat-info">
          <div className="stat-icon">📊</div>
          <div className="stat-content">
            <div className="stat-value">
              {stats.totalEmployees > 0
                ? Math.round((stats.presentToday / stats.totalEmployees) * 100)
                : 0}
              %
            </div>
            <div className="stat-label">Tasso Presenza</div>
          </div>
        </div>
      </div>

      {/* Grafici */}
      <div className="charts-grid">
        <div className="chart-card">
          <h3>Presenze Team Oggi</h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={teamPresenceData}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="name" />
              <YAxis />
              <Tooltip />
              <Bar dataKey="value" />
            </BarChart>
          </ResponsiveContainer>
        </div>

        <div className="chart-card">
          <h3>Timbrature per Dipendente (Oggi)</h3>
          <ResponsiveContainer width="100%" height={300}>
            <LineChart data={entriesByEmployee}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="name" />
              <YAxis />
              <Tooltip />
              <Legend />
              <Line type="monotone" dataKey="timbrature" stroke="#667eea" strokeWidth={2} />
            </LineChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* Presenze e Assenze */}
      <div className="presence-grid">
        <div className="presence-section">
          <h3>✅ Presenti in Sede ({presentEmployees.length})</h3>
          <div className="employees-list">
            {presentEmployees.map((emp) => (
              <div key={emp.userId} className="employee-item present">
                <div className="employee-avatar">
                  {emp.userFullName.charAt(0).toUpperCase()}
                </div>
                <div className="employee-info">
                  <div className="employee-name">{emp.userFullName}</div>
                  <div className="employee-status">
                    Entrato alle{' '}
                    {new Date(emp.entryTime).toLocaleTimeString('it-IT', {
                      hour: '2-digit',
                      minute: '2-digit',
                    })}
                  </div>
                </div>
              </div>
            ))}

            {presentEmployees.length === 0 && (
              <div className="empty-message">Nessun dipendente presente</div>
            )}
          </div>
        </div>

        <div className="presence-section">
          <h3>❌ Assenti ({absentEmployees.length})</h3>
          <div className="employees-list">
            {absentEmployees.map((emp) => (
              <div key={emp.userId} className="employee-item absent">
                <div className="employee-avatar">
                  {emp.userFullName.charAt(0).toUpperCase()}
                </div>
                <div className="employee-info">
                  <div className="employee-name">{emp.userFullName}</div>
                  <div className="employee-status">Non ancora timbrato</div>
                </div>
              </div>
            ))}

            {absentEmployees.length === 0 && (
              <div className="empty-message">Tutti presenti!</div>
            )}
          </div>
        </div>
      </div>

      {/* Timbrature Recenti Team */}
      <div className="recent-entries">
        <h3>⏰ Timbrature Recenti del Team</h3>
        <div className="entries-list">
          {recentEntries.map((entry) => (
            <div key={entry.id} className="entry-item">
              <div className="entry-user">{entry.userFullName}</div>
              <div className="entry-type">
                <span
                  className={`badge ${entry.entryType === 'Entry' ? 'badge-success' : 'badge-danger'}`}
                >
                  {entry.entryType === 'Entry' ? '🟢 Entrata' : '🔴 Uscita'}
                </span>
              </div>
              <div className="entry-time">{formatDateTime(entry.timestamp)}</div>
            </div>
          ))}

          {recentEntries.length === 0 && (
            <div className="empty-message">Nessuna timbratura recente</div>
          )}
        </div>
      </div>

      {/* Team Members */}
      <div className="team-members">
        <h3>👥 Membri del Team ({teamMembers.length})</h3>
        <div className="members-grid">
          {teamMembers.map((member) => (
            <div key={member.id} className="member-card">
              <div className="member-avatar">
                {member.fullName.charAt(0).toUpperCase()}
              </div>
              <div className="member-info">
                <div className="member-name">{member.fullName}</div>
                <div className="member-role">{member.role}</div>
                <div className="member-email">{member.email}</div>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

export default ManagerDashboard;
