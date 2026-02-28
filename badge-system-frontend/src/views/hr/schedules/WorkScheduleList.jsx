import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import { usersService } from '../../../services/users';
import './WorkScheduleList.css';

function WorkScheduleList() {
  const navigate = useNavigate();
  const [schedules, setSchedules] = useState([]);
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Filters
  const [searchTerm, setSearchTerm] = useState('');
  const [filterUserId, setFilterUserId] = useState('');
  const [filterActive, setFilterActive] = useState('all'); // all, active, inactive

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      setLoading(true);
      setError(null);

      const [schedulesData, usersData] = await Promise.all([
        hrApi.getAllSchedules(),
        usersService.getAllUsers()
      ]);

      setSchedules(schedulesData || []);
      setUsers(usersData || []);
    } catch (err) {
      console.error('Error fetching schedules:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento orari');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id, name) => {
    if (!confirm(`Sei sicuro di voler eliminare l'orario "${name}"?`)) {
      return;
    }

    try {
      await hrApi.deleteSchedule(id);
      setSchedules(schedules.filter(s => s.id !== id));
    } catch (err) {
      console.error('Error deleting schedule:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
    }
  };

  const handleToggleActive = async (schedule) => {
    try {
      if (schedule.isActive) {
        await hrApi.deactivateSchedule(schedule.id);
      } else {
        await hrApi.activateSchedule(schedule.id);
      }

      // Refresh list
      fetchData();
    } catch (err) {
      console.error('Error toggling schedule:', err);
      alert(err.response?.data?.message || 'Errore durante operazione');
    }
  };

  // Filter schedules
  const filteredSchedules = schedules.filter(schedule => {
    // Search filter
    if (searchTerm) {
      const search = searchTerm.toLowerCase();
      const matchName = schedule.name.toLowerCase().includes(search);
      const matchUser = schedule.userFullName?.toLowerCase().includes(search);
      if (!matchName && !matchUser) return false;
    }

    // User filter
    if (filterUserId && schedule.userId !== parseInt(filterUserId)) {
      return false;
    }

    // Active filter
    if (filterActive === 'active' && !schedule.isActive) return false;
    if (filterActive === 'inactive' && schedule.isActive) return false;

    return true;
  });

  if (loading) {
    return (
      <div className="schedule-list">
        <div className="loading">Caricamento orari di lavoro...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="schedule-list">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={fetchData} className="btn-retry">Riprova</button>
        </div>
      </div>
    );
  }

  return (
    <div className="schedule-list">
      {/* Header */}
      <div className="list-header">
        <div>
          <h1>📅 Orari di Lavoro</h1>
          <p>Gestione orari di lavoro per dipendente</p>
        </div>
        <div className="header-actions">
          <button className="btn-back" onClick={() => navigate('/hr')}>
            ← Torna a HR Dashboard
          </button>
          <button
            onClick={() => navigate('/hr/schedules/new')}
            className="btn-primary"
          >
            ➕ Nuovo Orario
          </button>
        </div>
      </div>

      {/* Filters */}
      <div className="filters-section">
        <div className="filter-group">
          <input
            type="text"
            placeholder="🔍 Cerca per nome orario o dipendente..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="search-input"
          />
        </div>

        <div className="filter-group">
          <select
            value={filterUserId}
            onChange={(e) => setFilterUserId(e.target.value)}
            className="filter-select"
          >
            <option value="">Tutti i dipendenti</option>
            {users.map(user => (
              <option key={user.id} value={user.id}>
                {user.fullName} ({user.role})
              </option>
            ))}
          </select>
        </div>

        <div className="filter-group">
          <select
            value={filterActive}
            onChange={(e) => setFilterActive(e.target.value)}
            className="filter-select"
          >
            <option value="all">Tutti gli stati</option>
            <option value="active">Solo attivi</option>
            <option value="inactive">Solo inattivi</option>
          </select>
        </div>

        <div className="filter-stats">
          Visualizzati: <strong>{filteredSchedules.length}</strong> / {schedules.length}
        </div>
      </div>

      {/* Schedules Table */}
      {filteredSchedules.length === 0 ? (
        <div className="no-data">
          <p>😕 Nessun orario trovato</p>
          {searchTerm || filterUserId || filterActive !== 'all' ? (
            <button
              onClick={() => {
                setSearchTerm('');
                setFilterUserId('');
                setFilterActive('all');
              }}
              className="btn-secondary"
            >
              Rimuovi Filtri
            </button>
          ) : (
            <button
              onClick={() => navigate('/hr/schedules/new')}
              className="btn-primary"
            >
              Crea Primo Orario
            </button>
          )}
        </div>
      ) : (
        <div className="table-container">
          <table className="schedules-table">
            <thead>
              <tr>
                <th>Nome Orario</th>
                <th>Dipendente</th>
                <th>Ore Settimanali</th>
                <th>Valido Da</th>
                <th>Valido Fino</th>
                <th>Stato</th>
                <th>Giorni</th>
                <th>Azioni</th>
              </tr>
            </thead>
            <tbody>
              {filteredSchedules.map(schedule => (
                <tr key={schedule.id}>
                  <td>
                    <Link to={`/hr/schedules/${schedule.id}`} className="schedule-name">
                      {schedule.name}
                    </Link>
                  </td>
                  <td>
                    {schedule.userFullName}
                  </td>
                  <td className="text-center">
                    {schedule.weeklyHours}h
                  </td>
                  <td>
                    {new Date(schedule.effectiveFrom).toLocaleDateString('it-IT')}
                  </td>
                  <td>
                    {schedule.effectiveTo
                      ? new Date(schedule.effectiveTo).toLocaleDateString('it-IT')
                      : '-'
                    }
                  </td>
                  <td>
                    <span className={`badge ${schedule.isActive ? 'badge-active' : 'badge-inactive'}`}>
                      {schedule.isActive ? '✓ Attivo' : '✗ Inattivo'}
                    </span>
                  </td>
                  <td className="text-center">
                    {schedule.rules?.length || 0}
                  </td>
                  <td>
                    <div className="actions">
                      <Link
                        to={`/hr/schedules/${schedule.id}`}
                        className="btn-icon"
                        title="Dettagli"
                      >
                        👁️
                      </Link>
                      <Link
                        to={`/hr/schedules/${schedule.id}/edit`}
                        className="btn-icon"
                        title="Modifica"
                      >
                        ✏️
                      </Link>
                      <button
                        onClick={() => handleToggleActive(schedule)}
                        className="btn-icon"
                        title={schedule.isActive ? 'Disattiva' : 'Attiva'}
                      >
                        {schedule.isActive ? '⏸️' : '▶️'}
                      </button>
                      <button
                        onClick={() => handleDelete(schedule.id, schedule.name)}
                        className="btn-icon btn-danger"
                        title="Elimina"
                      >
                        🗑️
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* Info Box */}
      <div className="info-box">
        <h4>ℹ️ Come funzionano gli orari di lavoro</h4>
        <ul>
          <li><strong>Nome Orario:</strong> Identificativo dell'orario (es: "Full Time 9-18")</li>
          <li><strong>Ore Settimanali:</strong> Totale ore previste a settimana</li>
          <li><strong>Valido Da/Fino:</strong> Periodo di validità dell'orario</li>
          <li><strong>Stato:</strong> Solo un orario può essere attivo per dipendente</li>
          <li><strong>Giorni:</strong> Numero di regole giornaliere definite (max 7)</li>
        </ul>
      </div>
    </div>
  );
}

export default WorkScheduleList;
