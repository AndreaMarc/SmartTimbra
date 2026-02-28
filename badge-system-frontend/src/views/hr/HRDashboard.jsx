import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import hrApi from '../../services/hrApi';
import './HRDashboard.css';

function HRDashboard() {
  const [hrSettings, setHrSettings] = useState(null);
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetchHRData();
  }, []);

  const fetchHRData = async () => {
    try {
      setLoading(true);
      setError(null);

      // Fetch HR Settings
      const settings = await hrApi.getHRSettings();
      setHrSettings(settings);

      // Fetch dashboard stats if HR is enabled
      if (settings?.isEnabled) {
        await fetchDashboardStats();
      }
    } catch (err) {
      console.error('Error fetching HR data:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento dati HR');
    } finally {
      setLoading(false);
    }
  };

  const fetchDashboardStats = async () => {
    try {
      // Fetch basic stats
      const [schedules, sites, groups, vehicles, alerts, pendingOvertimes] = await Promise.all([
        hrApi.getAllSchedules(),
        hrApi.getAllSites(),
        hrApi.getAllGroups(),
        hrApi.getAllVehicles(),
        hrApi.getAllAlerts(false), // Only non-acknowledged
        hrApi.getPendingApprovals().catch(() => []) // Pending overtimes
      ]);

      setStats({
        totalSchedules: schedules?.length || 0,
        totalSites: sites?.length || 0,
        totalGroups: groups?.length || 0,
        totalVehicles: vehicles?.length || 0,
        availableVehicles: vehicles?.filter(v => v.status === 'available')?.length || 0,
        activeAlerts: alerts?.length || 0,
        criticalAlerts: alerts?.filter(a => a.severity === 'critical')?.length || 0,
        pendingOvertimes: pendingOvertimes?.length || 0
      });
    } catch (err) {
      console.error('Error fetching dashboard stats:', err);
    }
  };

  if (loading) {
    return (
      <div className="hr-dashboard">
        <div className="loading">Caricamento...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="hr-dashboard">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={fetchHRData} className="btn-retry">Riprova</button>
        </div>
      </div>
    );
  }

  if (!hrSettings?.isEnabled) {
    return (
      <div className="hr-dashboard">
        <div className="hr-disabled">
          <div className="icon">⚙️</div>
          <h2>Modulo HR Non Attivo</h2>
          <p>Il modulo HR non è attualmente abilitato.</p>
          <p>Per attivarlo, vai alle <Link to="/hr/settings">Impostazioni HR</Link>.</p>
        </div>
      </div>
    );
  }

  return (
    <div className="hr-dashboard">
      <div className="dashboard-header">
        <h1>📊 Dashboard HR</h1>
        <p>Gestione Risorse Umane - Modulo Avanzato</p>
      </div>

      {/* Quick Stats */}
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-icon">📅</div>
          <div className="stat-content">
            <h3>{stats?.totalSchedules || 0}</h3>
            <p>Orari di Lavoro</p>
          </div>
          <Link to="/hr/schedules" className="stat-link">Gestisci →</Link>
        </div>

        <div className="stat-card">
          <div className="stat-icon">🏢</div>
          <div className="stat-content">
            <h3>{stats?.totalSites || 0}</h3>
            <p>Sedi Aziendali</p>
          </div>
          <Link to="/hr/sites" className="stat-link">Gestisci →</Link>
        </div>

        <div className="stat-card">
          <div className="stat-icon">👥</div>
          <div className="stat-content">
            <h3>{stats?.totalGroups || 0}</h3>
            <p>Gruppi Dipendenti</p>
          </div>
          <Link to="/hr/groups" className="stat-link">Gestisci →</Link>
        </div>

        <div className="stat-card">
          <div className="stat-icon">🚗</div>
          <div className="stat-content">
            <h3>{stats?.availableVehicles || 0} / {stats?.totalVehicles || 0}</h3>
            <p>Veicoli Disponibili</p>
          </div>
          <Link to="/hr/vehicles" className="stat-link">Gestisci →</Link>
        </div>

        <div className="stat-card">
          <div className="stat-icon">⏱️</div>
          <div className="stat-content">
            <h3>{stats?.pendingOvertimes || 0}</h3>
            <p>Straordinari Pending</p>
          </div>
          <Link to="/hr/overtime" className="stat-link">Vedi →</Link>
        </div>

        <div className={`stat-card ${stats?.criticalAlerts > 0 ? 'critical' : ''}`}>
          <div className="stat-icon">⚠️</div>
          <div className="stat-content">
            <h3>{stats?.activeAlerts || 0}</h3>
            <p>Alert Attivi</p>
            {stats?.criticalAlerts > 0 && (
              <span className="critical-badge">{stats.criticalAlerts} critici</span>
            )}
          </div>
          <Link to="/hr/workload" className="stat-link">Vedi →</Link>
        </div>
      </div>

      {/* Quick Actions */}
      <div className="quick-actions">
        <h2>Azioni Rapide</h2>
        <div className="actions-grid">
          <Link to="/hr/schedules/new" className="action-card">
            <div className="action-icon">➕</div>
            <h3>Nuovo Orario</h3>
            <p>Crea orario di lavoro</p>
          </Link>

          <Link to="/hr/sites/new" className="action-card">
            <div className="action-icon">➕</div>
            <h3>Nuova Sede</h3>
            <p>Aggiungi sede aziendale</p>
          </Link>

          <Link to="/hr/groups/new" className="action-card">
            <div className="action-icon">➕</div>
            <h3>Nuovo Gruppo</h3>
            <p>Crea gruppo dipendenti</p>
          </Link>

          <Link to="/hr/vehicles/new" className="action-card">
            <div className="action-icon">➕</div>
            <h3>Nuovo Veicolo</h3>
            <p>Aggiungi veicolo</p>
          </Link>

          <Link to="/hr/overtime" className="action-card">
            <div className="action-icon">📊</div>
            <h3>Calcola Straordinari</h3>
            <p>Analizza ore lavorate</p>
          </Link>

          <Link to="/hr/workload" className="action-card">
            <div className="action-icon">📈</div>
            <h3>Analizza Carichi</h3>
            <p>Verifica workload team</p>
          </Link>
        </div>
      </div>

      {/* Module Info */}
      <div className="module-info">
        <h3>ℹ️ Informazioni Modulo HR</h3>
        <div className="info-grid">
          <div className="info-item">
            <strong>Modalità Calcolo Straordinari:</strong>
            <span>{hrSettings.overtimeCalculationMode === 'daily' ? 'Giornaliero' : 'Settimanale'}</span>
          </div>
          <div className="info-item">
            <strong>Threshold Straordinari:</strong>
            <span>{hrSettings.overtimeThresholdMinutes} minuti</span>
          </div>
          <div className="info-item">
            <strong>Ore Lavoro Settimanali:</strong>
            <span>{hrSettings.weeklyWorkHours} ore</span>
          </div>
          <div className="info-item">
            <strong>Ore Lavoro Giornaliere:</strong>
            <span>{hrSettings.dailyWorkHours} ore</span>
          </div>
          <div className="info-item">
            <strong>Pausa Standard:</strong>
            <span>{hrSettings.breakMinutes} minuti</span>
          </div>
          <div className="info-item">
            <Link to="/hr/settings" className="settings-link">
              ⚙️ Modifica Impostazioni
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}

export default HRDashboard;
