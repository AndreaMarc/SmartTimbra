import { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import { usersService } from '../../../services/users';
import './WorkScheduleForm.css';

const DAYS_OF_WEEK = [
  { value: 1, label: 'Lunedì' },
  { value: 2, label: 'Martedì' },
  { value: 3, label: 'Mercoledì' },
  { value: 4, label: 'Giovedì' },
  { value: 5, label: 'Venerdì' },
  { value: 6, label: 'Sabato' },
  { value: 7, label: 'Domenica' },
];

function WorkScheduleForm() {
  const navigate = useNavigate();
  const { id } = useParams();
  const isEdit = Boolean(id);

  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(isEdit);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState(null);

  // Form data
  const [formData, setFormData] = useState({
    userId: '',
    name: '',
    weeklyHours: 40,
    effectiveFrom: new Date().toISOString().split('T')[0],
    effectiveTo: null,
  });

  // Rules (one per day)
  const [rules, setRules] = useState([]);

  useEffect(() => {
    fetchUsers();
    if (isEdit) {
      fetchSchedule();
    }
  }, [id]);

  const fetchUsers = async () => {
    try {
      const data = await usersService.getAllUsers();
      setUsers(data || []);
    } catch (err) {
      console.error('Error fetching users:', err);
    }
  };

  const fetchSchedule = async () => {
    try {
      setLoading(true);
      const data = await hrApi.getScheduleById(id);

      setFormData({
        userId: data.userId,
        name: data.name,
        weeklyHours: data.weeklyHours,
        effectiveFrom: data.effectiveFrom.split('T')[0],
        effectiveTo: data.effectiveTo ? data.effectiveTo.split('T')[0] : null,
      });

      setRules(data.rules || []);
    } catch (err) {
      console.error('Error fetching schedule:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento orario');
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const addRule = (dayOfWeek) => {
    const existingRule = rules.find(r => r.dayOfWeek === dayOfWeek);
    if (existingRule) {
      alert('Esiste già una regola per questo giorno');
      return;
    }

    const newRule = {
      dayOfWeek,
      startTime: '09:00:00',
      endTime: '18:00:00',
      breakStart: '13:00:00',
      breakEnd: '14:00:00',
      expectedHours: 8,
      isWorkingDay: true,
    };

    setRules([...rules, newRule].sort((a, b) => a.dayOfWeek - b.dayOfWeek));
  };

  const removeRule = (dayOfWeek) => {
    setRules(rules.filter(r => r.dayOfWeek !== dayOfWeek));
  };

  const updateRule = (dayOfWeek, field, value) => {
    setRules(rules.map(rule => {
      if (rule.dayOfWeek === dayOfWeek) {
        const updated = { ...rule, [field]: value };

        // Auto-calculate expected hours if times change
        if (field === 'startTime' || field === 'endTime' || field === 'breakStart' || field === 'breakEnd') {
          const start = field === 'startTime' ? value : rule.startTime;
          const end = field === 'endTime' ? value : rule.endTime;
          const breakStart = field === 'breakStart' ? value : rule.breakStart;
          const breakEnd = field === 'breakEnd' ? value : rule.breakEnd;

          const totalMinutes = calculateMinutes(start, end);
          const breakMinutes = (breakStart && breakEnd) ? calculateMinutes(breakStart, breakEnd) : 0;
          updated.expectedHours = ((totalMinutes - breakMinutes) / 60).toFixed(2);
        }

        return updated;
      }
      return rule;
    }));
  };

  const calculateMinutes = (start, end) => {
    if (!start || !end) return 0;
    const [sh, sm] = start.split(':').map(Number);
    const [eh, em] = end.split(':').map(Number);
    return (eh * 60 + em) - (sh * 60 + sm);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    // Validation
    if (rules.length === 0) {
      alert('Aggiungi almeno una regola giornaliera');
      return;
    }

    if (!formData.userId) {
      alert('Seleziona un dipendente');
      return;
    }

    try {
      setSaving(true);
      setError(null);

      const payload = {
        ...formData,
        userId: parseInt(formData.userId),
        weeklyHours: parseFloat(formData.weeklyHours),
        effectiveFrom: `${formData.effectiveFrom}T00:00:00Z`,
        effectiveTo: formData.effectiveTo ? `${formData.effectiveTo}T23:59:59Z` : null,
        rules: rules.map(rule => ({
          ...rule,
          expectedHours: parseFloat(rule.expectedHours),
        })),
      };

      if (isEdit) {
        await hrApi.updateSchedule(id, payload);
      } else {
        await hrApi.createSchedule(payload);
      }

      navigate('/hr/schedules');
    } catch (err) {
      console.error('Error saving schedule:', err);
      setError(err.response?.data?.message || 'Errore durante salvataggio');
    } finally {
      setSaving(false);
    }
  };

  const addStandardWeek = () => {
    const standardRules = [
      { dayOfWeek: 1, startTime: '09:00:00', endTime: '18:00:00', breakStart: '13:00:00', breakEnd: '14:00:00', expectedHours: 8, isWorkingDay: true },
      { dayOfWeek: 2, startTime: '09:00:00', endTime: '18:00:00', breakStart: '13:00:00', breakEnd: '14:00:00', expectedHours: 8, isWorkingDay: true },
      { dayOfWeek: 3, startTime: '09:00:00', endTime: '18:00:00', breakStart: '13:00:00', breakEnd: '14:00:00', expectedHours: 8, isWorkingDay: true },
      { dayOfWeek: 4, startTime: '09:00:00', endTime: '18:00:00', breakStart: '13:00:00', breakEnd: '14:00:00', expectedHours: 8, isWorkingDay: true },
      { dayOfWeek: 5, startTime: '09:00:00', endTime: '18:00:00', breakStart: '13:00:00', breakEnd: '14:00:00', expectedHours: 8, isWorkingDay: true },
    ];

    // Remove existing weekday rules
    const filtered = rules.filter(r => r.dayOfWeek > 5);
    setRules([...filtered, ...standardRules]);
  };

  if (loading) {
    return (
      <div className="schedule-form">
        <div className="loading">Caricamento...</div>
      </div>
    );
  }

  return (
    <div className="schedule-form">
      <div className="form-header">
        <div className="header-content">
          <h1>{isEdit ? '✏️ Modifica Orario' : '➕ Nuovo Orario di Lavoro'}</h1>
          <p>Configura orari e regole giornaliere</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr/schedules')}>
          ← Torna alla Lista
        </button>
      </div>

      {error && (
        <div className="alert alert-error">
          <strong>Errore:</strong> {error}
        </div>
      )}

      <form onSubmit={handleSubmit}>
        {/* Basic Info */}
        <div className="form-section">
          <h2>Informazioni Base</h2>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="userId">
                <strong>Dipendente *</strong>
              </label>
              <select
                id="userId"
                name="userId"
                value={formData.userId}
                onChange={handleChange}
                required
              >
                <option value="">Seleziona dipendente...</option>
                {users.map(user => (
                  <option key={user.id} value={user.id}>
                    {user.fullName} - {user.role}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label htmlFor="name">
                <strong>Nome Orario *</strong>
              </label>
              <input
                type="text"
                id="name"
                name="name"
                value={formData.name}
                onChange={handleChange}
                placeholder="es: Full Time 9-18"
                required
              />
            </div>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="weeklyHours">
                <strong>Ore Settimanali *</strong>
              </label>
              <input
                type="number"
                id="weeklyHours"
                name="weeklyHours"
                value={formData.weeklyHours}
                onChange={handleChange}
                min="1"
                max="80"
                step="0.5"
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="effectiveFrom">
                <strong>Valido Da *</strong>
              </label>
              <input
                type="date"
                id="effectiveFrom"
                name="effectiveFrom"
                value={formData.effectiveFrom}
                onChange={handleChange}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="effectiveTo">
                <strong>Valido Fino</strong>
                <span className="help-text">Opzionale - lascia vuoto per durata indefinita</span>
              </label>
              <input
                type="date"
                id="effectiveTo"
                name="effectiveTo"
                value={formData.effectiveTo || ''}
                onChange={handleChange}
              />
            </div>
          </div>
        </div>

        {/* Rules */}
        <div className="form-section">
          <div className="section-header">
            <h2>Regole Giornaliere</h2>
            <button
              type="button"
              onClick={addStandardWeek}
              className="btn-secondary-small"
            >
              ⚡ Settimana Standard (Lun-Ven 9-18)
            </button>
          </div>

          <div className="add-rules">
            <p>Aggiungi regola per giorno:</p>
            <div className="day-buttons">
              {DAYS_OF_WEEK.map(day => {
                const hasRule = rules.some(r => r.dayOfWeek === day.value);
                return (
                  <button
                    key={day.value}
                    type="button"
                    onClick={() => hasRule ? removeRule(day.value) : addRule(day.value)}
                    className={`btn-day ${hasRule ? 'btn-day-active' : ''}`}
                    title={hasRule ? 'Rimuovi' : 'Aggiungi'}
                  >
                    {day.label.substring(0, 3)}
                    {hasRule && ' ✓'}
                  </button>
                );
              })}
            </div>
          </div>

          {rules.length === 0 ? (
            <div className="no-rules">
              <p>Nessuna regola definita. Aggiungi almeno un giorno lavorativo.</p>
            </div>
          ) : (
            <div className="rules-list">
              {rules.map(rule => {
                const dayLabel = DAYS_OF_WEEK.find(d => d.value === rule.dayOfWeek)?.label;
                return (
                  <div key={rule.dayOfWeek} className="rule-card">
                    <div className="rule-header">
                      <h3>{dayLabel}</h3>
                      <button
                        type="button"
                        onClick={() => removeRule(rule.dayOfWeek)}
                        className="btn-remove"
                      >
                        ✕
                      </button>
                    </div>

                    <div className="rule-fields">
                      <div className="field-group">
                        <label>Inizio</label>
                        <input
                          type="time"
                          value={rule.startTime}
                          onChange={(e) => updateRule(rule.dayOfWeek, 'startTime', e.target.value)}
                        />
                      </div>

                      <div className="field-group">
                        <label>Fine</label>
                        <input
                          type="time"
                          value={rule.endTime}
                          onChange={(e) => updateRule(rule.dayOfWeek, 'endTime', e.target.value)}
                        />
                      </div>

                      <div className="field-group">
                        <label>Pausa Da</label>
                        <input
                          type="time"
                          value={rule.breakStart || ''}
                          onChange={(e) => updateRule(rule.dayOfWeek, 'breakStart', e.target.value)}
                        />
                      </div>

                      <div className="field-group">
                        <label>Pausa A</label>
                        <input
                          type="time"
                          value={rule.breakEnd || ''}
                          onChange={(e) => updateRule(rule.dayOfWeek, 'breakEnd', e.target.value)}
                        />
                      </div>

                      <div className="field-group">
                        <label>Ore Attese</label>
                        <input
                          type="number"
                          value={rule.expectedHours}
                          onChange={(e) => updateRule(rule.dayOfWeek, 'expectedHours', e.target.value)}
                          step="0.1"
                          min="0"
                          max="24"
                        />
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </div>

        {/* Actions */}
        <div className="form-actions">
          <button
            type="button"
            onClick={() => navigate('/hr/schedules')}
            className="btn-secondary"
            disabled={saving}
          >
            Annulla
          </button>
          <button
            type="submit"
            className="btn-primary"
            disabled={saving || rules.length === 0}
          >
            {saving ? 'Salvataggio...' : (isEdit ? '💾 Salva Modifiche' : '➕ Crea Orario')}
          </button>
        </div>
      </form>
    </div>
  );
}

export default WorkScheduleForm;
