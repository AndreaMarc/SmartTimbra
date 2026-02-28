import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './GroupForm.css';

function GroupForm() {
  const { id } = useParams();
  const navigate = useNavigate();
  const isEditMode = !!id;

  const [loading, setLoading] = useState(isEditMode);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState(null);
  const [users, setUsers] = useState([]);

  const [formData, setFormData] = useState({
    name: '',
    description: '',
    leaderId: '',
  });

  const [errors, setErrors] = useState({});

  useEffect(() => {
    fetchUsers();
    if (isEditMode) {
      fetchGroup();
    }
  }, [id]);

  const fetchUsers = async () => {
    try {
      const data = await hrApi.getAllUsers();
      setUsers(data || []);
    } catch (err) {
      console.error('Error fetching users:', err);
    }
  };

  const fetchGroup = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await hrApi.getGroupById(id);
      setFormData({
        name: data.name || '',
        description: data.description || '',
        leaderId: data.leaderId || '',
      });
    } catch (err) {
      console.error('Error fetching group:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento gruppo');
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
    // Clear error for this field
    if (errors[name]) {
      setErrors(prev => ({
        ...prev,
        [name]: null
      }));
    }
  };

  const validate = () => {
    const newErrors = {};

    if (!formData.name.trim()) {
      newErrors.name = 'Nome gruppo obbligatorio';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!validate()) {
      return;
    }

    setSaving(true);
    setError(null);

    try {
      const payload = {
        name: formData.name.trim(),
        description: formData.description.trim() || null,
        leaderId: formData.leaderId ? parseInt(formData.leaderId) : null,
      };

      if (isEditMode) {
        await hrApi.updateGroup(id, payload);
      } else {
        await hrApi.createGroup(payload);
      }

      navigate('/hr/groups');
    } catch (err) {
      console.error('Error saving group:', err);
      setError(err.response?.data?.message || 'Errore durante il salvataggio');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="group-form">
        <div className="loading">Caricamento...</div>
      </div>
    );
  }

  if (error && isEditMode) {
    return (
      <div className="group-form">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={() => navigate('/hr/groups')} className="btn-secondary">
            Torna alla Lista
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="group-form">
      {/* Header */}
      <div className="form-header">
        <div>
          <h1>{isEditMode ? '✏️ Modifica Gruppo' : '➕ Nuovo Gruppo'}</h1>
          <p>{isEditMode ? 'Aggiorna informazioni gruppo' : 'Crea un nuovo gruppo o team'}</p>
        </div>
        <button onClick={() => navigate('/hr/groups')} className="btn-secondary">
          ← Indietro
        </button>
      </div>

      {/* Form */}
      <form onSubmit={handleSubmit} className="form-container">
        {/* Informazioni Base */}
        <div className="form-section">
          <h3>📋 Informazioni Gruppo</h3>

          <div className="form-group">
            <label htmlFor="name">
              Nome Gruppo <span className="required">*</span>
            </label>
            <input
              type="text"
              id="name"
              name="name"
              value={formData.name}
              onChange={handleChange}
              placeholder="es: Team Sviluppo, Reparto Logistica"
              className={errors.name ? 'error' : ''}
            />
            {errors.name && <span className="error-text">{errors.name}</span>}
          </div>

          <div className="form-group">
            <label htmlFor="description">Descrizione</label>
            <textarea
              id="description"
              name="description"
              value={formData.description}
              onChange={handleChange}
              placeholder="Descrizione del gruppo, obiettivi, responsabilità..."
              rows="4"
            />
            <small>Descrizione opzionale del gruppo</small>
          </div>
        </div>

        {/* Team Leader */}
        <div className="form-section">
          <h3>⭐ Team Leader</h3>

          <div className="form-group">
            <label htmlFor="leaderId">Responsabile Gruppo</label>
            <select
              id="leaderId"
              name="leaderId"
              value={formData.leaderId}
              onChange={handleChange}
            >
              <option value="">-- Nessun Team Leader --</option>
              {users.map(user => (
                <option key={user.id} value={user.id}>
                  {user.fullName || user.username} - {user.role}
                </option>
              ))}
            </select>
            <small>Opzionale - Responsabile o coordinatore del gruppo</small>
          </div>

          <div className="info-box">
            <p>
              💡 <strong>Suggerimento:</strong> Il Team Leader può essere impostato anche dopo
              la creazione del gruppo. I membri del gruppo possono essere aggiunti dalla pagina
              di dettaglio.
            </p>
          </div>
        </div>

        {/* Error Display */}
        {error && (
          <div className="error-banner">
            ⚠️ {error}
          </div>
        )}

        {/* Actions */}
        <div className="form-actions">
          <button
            type="button"
            onClick={() => navigate('/hr/groups')}
            className="btn-secondary"
            disabled={saving}
          >
            Annulla
          </button>
          <button
            type="submit"
            className="btn-primary"
            disabled={saving}
          >
            {saving ? 'Salvataggio...' : (isEditMode ? '💾 Salva Modifiche' : '➕ Crea Gruppo')}
          </button>
        </div>
      </form>

      {/* Help Section */}
      {!isEditMode && (
        <div className="help-section">
          <h4>📚 Come funzionano i Gruppi?</h4>
          <ul>
            <li><strong>Organizzazione:</strong> Raggruppa dipendenti per team, reparto, progetto</li>
            <li><strong>Flessibilità:</strong> Un dipendente può appartenere a più gruppi contemporaneamente</li>
            <li><strong>Team Leader:</strong> Assegna un responsabile per coordinare il gruppo</li>
            <li><strong>Gestione Membri:</strong> Aggiungi/rimuovi membri dalla pagina di dettaglio</li>
          </ul>
        </div>
      )}
    </div>
  );
}

export default GroupForm;
