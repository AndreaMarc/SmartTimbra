import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import ScheduleCalendar from './ScheduleCalendar';
import './WorkScheduleDetail.css';

function WorkScheduleDetail() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [schedule, setSchedule] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [actionLoading, setActionLoading] = useState(false);

  useEffect(() => {
    fetchSchedule();
  }, [id]);

  const fetchSchedule = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await hrApi.getScheduleById(id);
      setSchedule(data);
    } catch (err) {
      console.error('Error fetching schedule:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento orario');
    } finally {
      setLoading(false);
    }
  };

  const handleToggleActive = async () => {
    if (!schedule) return;

    const action = schedule.isActive ? 'disattivare' : 'attivare';
    if (!confirm(`Sei sicuro di voler ${action} questo orario?`)) {
      return;
    }

    try {
      setActionLoading(true);

      if (schedule.isActive) {
        await hrApi.deactivateSchedule(schedule.id);
      } else {
        await hrApi.activateSchedule(schedule.id);
      }

      await fetchSchedule();
    } catch (err) {
      console.error('Error toggling schedule:', err);
      alert(err.response?.data?.message || 'Errore durante operazione');
    } finally {
      setActionLoading(false);
    }
  };

  const handleDelete = async () => {
    if (!confirm(`Sei sicuro di voler eliminare l'orario "${schedule.name}"? Questa azione non può essere annullata.`)) {
      return;
    }

    try {
      setActionLoading(true);
      await hrApi.deleteSchedule(id);
      navigate('/hr/schedules');
    } catch (err) {
      console.error('Error deleting schedule:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
      setActionLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="schedule-detail">
        <div className="loading">Caricamento dettagli orario...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="schedule-detail">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={fetchSchedule} className="btn-retry">Riprova</button>
        </div>
      </div>
    );
  }

  if (!schedule) {
    return (
      <div className="schedule-detail">
        <div className="error-message">
          <h3>Orario non trovato</h3>
          <Link to="/hr/schedules" className="btn-secondary">Torna alla Lista</Link>
        </div>
      </div>
    );
  }

  return (
    <div className="schedule-detail">
      {/* Header */}
      <div className="detail-header">
        <div className="header-content">
          <div className="breadcrumb">
            <Link to="/hr">HR</Link>
            <span>/</span>
            <Link to="/hr/schedules">Orari</Link>
            <span>/</span>
            <span>{schedule.name}</span>
          </div>

          <h1>📅 {schedule.name}</h1>

          <div className="header-meta">
            <span className={`status-badge ${schedule.isActive ? 'active' : 'inactive'}`}>
              {schedule.isActive ? '✓ Attivo' : '✗ Inattivo'}
            </span>
            <span className="meta-item">
              👤 {schedule.userFullName}
            </span>
            <span className="meta-item">
              ⏱️ {schedule.weeklyHours}h/settimana
            </span>
          </div>
        </div>

        <div className="header-actions">
          <Link
            to={`/hr/schedules/${id}/edit`}
            className="btn-secondary"
          >
            ✏️ Modifica
          </Link>
          <button
            onClick={handleToggleActive}
            className={`btn-toggle ${schedule.isActive ? 'btn-deactivate' : 'btn-activate'}`}
            disabled={actionLoading}
          >
            {schedule.isActive ? '⏸️ Disattiva' : '▶️ Attiva'}
          </button>
          <button
            onClick={handleDelete}
            className="btn-danger"
            disabled={actionLoading}
          >
            🗑️ Elimina
          </button>
        </div>
      </div>

      {/* Info Cards */}
      <div className="info-cards">
        <div className="info-card">
          <div className="info-card-label">Valido Da</div>
          <div className="info-card-value">
            {new Date(schedule.effectiveFrom).toLocaleDateString('it-IT', {
              day: '2-digit',
              month: 'long',
              year: 'numeric'
            })}
          </div>
        </div>

        <div className="info-card">
          <div className="info-card-label">Valido Fino</div>
          <div className="info-card-value">
            {schedule.effectiveTo
              ? new Date(schedule.effectiveTo).toLocaleDateString('it-IT', {
                  day: '2-digit',
                  month: 'long',
                  year: 'numeric'
                })
              : 'Indefinito'
            }
          </div>
        </div>

        <div className="info-card">
          <div className="info-card-label">Ore Settimanali</div>
          <div className="info-card-value">{schedule.weeklyHours}h</div>
        </div>

        <div className="info-card">
          <div className="info-card-label">Giorni Lavorativi</div>
          <div className="info-card-value">
            {schedule.rules?.filter(r => r.isWorkingDay).length || 0}
          </div>
        </div>
      </div>

      {/* Calendar View */}
      <div className="calendar-section">
        <h2>📆 Vista Calendario Settimanale</h2>
        <ScheduleCalendar rules={schedule.rules || []} />
      </div>

      {/* Rules Table */}
      <div className="rules-section">
        <h2>📋 Dettaglio Regole Giornaliere</h2>

        {schedule.rules && schedule.rules.length > 0 ? (
          <div className="table-container">
            <table className="rules-table">
              <thead>
                <tr>
                  <th>Giorno</th>
                  <th>Inizio</th>
                  <th>Fine</th>
                  <th>Pausa Da</th>
                  <th>Pausa A</th>
                  <th>Ore Attese</th>
                  <th>Lavorativo</th>
                </tr>
              </thead>
              <tbody>
                {schedule.rules.map((rule) => {
                  const dayNames = ['', 'Lunedì', 'Martedì', 'Mercoledì', 'Giovedì', 'Venerdì', 'Sabato', 'Domenica'];
                  return (
                    <tr key={rule.dayOfWeek}>
                      <td className="day-name">{dayNames[rule.dayOfWeek]}</td>
                      <td>{rule.startTime.substring(0, 5)}</td>
                      <td>{rule.endTime.substring(0, 5)}</td>
                      <td>{rule.breakStart ? rule.breakStart.substring(0, 5) : '-'}</td>
                      <td>{rule.breakEnd ? rule.breakEnd.substring(0, 5) : '-'}</td>
                      <td className="text-center"><strong>{rule.expectedHours}h</strong></td>
                      <td className="text-center">
                        {rule.isWorkingDay ? '✓' : '✗'}
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        ) : (
          <div className="no-rules">
            <p>Nessuna regola definita per questo orario.</p>
          </div>
        )}
      </div>

      {/* Actions Footer */}
      <div className="detail-footer">
        <button
          onClick={() => navigate('/hr/schedules')}
          className="btn-secondary"
        >
          ← Torna alla Lista
        </button>
        <Link
          to={`/hr/schedules/${id}/edit`}
          className="btn-primary"
        >
          ✏️ Modifica Orario
        </Link>
      </div>
    </div>
  );
}

export default WorkScheduleDetail;
