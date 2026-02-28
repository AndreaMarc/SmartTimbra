import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './SiteForm.css';

function SiteForm() {
  const { id } = useParams();
  const navigate = useNavigate();
  const isEditMode = !!id;

  const [loading, setLoading] = useState(isEditMode);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState(null);
  const [users, setUsers] = useState([]);

  const [formData, setFormData] = useState({
    name: '',
    code: '',
    address: '',
    latitude: '',
    longitude: '',
    siteManagerId: '',
  });

  const [errors, setErrors] = useState({});

  useEffect(() => {
    fetchUsers();
    if (isEditMode) {
      fetchSite();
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

  const fetchSite = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await hrApi.getSiteById(id);
      setFormData({
        name: data.name || '',
        code: data.code || '',
        address: data.address || '',
        latitude: data.latitude || '',
        longitude: data.longitude || '',
        siteManagerId: data.siteManagerId || '',
      });
    } catch (err) {
      console.error('Error fetching site:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento sede');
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
      newErrors.name = 'Nome sede obbligatorio';
    }

    if (!formData.address.trim()) {
      newErrors.address = 'Indirizzo obbligatorio';
    }

    // Validate coordinates if provided
    if (formData.latitude && (isNaN(formData.latitude) || formData.latitude < -90 || formData.latitude > 90)) {
      newErrors.latitude = 'Latitudine deve essere tra -90 e 90';
    }

    if (formData.longitude && (isNaN(formData.longitude) || formData.longitude < -180 || formData.longitude > 180)) {
      newErrors.longitude = 'Longitudine deve essere tra -180 e 180';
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
        code: formData.code.trim() || null,
        address: formData.address.trim(),
        latitude: formData.latitude ? parseFloat(formData.latitude) : null,
        longitude: formData.longitude ? parseFloat(formData.longitude) : null,
        siteManagerId: formData.siteManagerId ? parseInt(formData.siteManagerId) : null,
      };

      if (isEditMode) {
        await hrApi.updateSite(id, payload);
      } else {
        await hrApi.createSite(payload);
      }

      navigate('/hr/sites');
    } catch (err) {
      console.error('Error saving site:', err);
      setError(err.response?.data?.message || 'Errore durante il salvataggio');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="site-form">
        <div className="loading">Caricamento...</div>
      </div>
    );
  }

  if (error && isEditMode) {
    return (
      <div className="site-form">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={() => navigate('/hr/sites')} className="btn-secondary">
            Torna alla Lista
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="site-form">
      {/* Header */}
      <div className="form-header">
        <div>
          <h1>{isEditMode ? '✏️ Modifica Sede' : '➕ Nuova Sede'}</h1>
          <p>{isEditMode ? 'Aggiorna informazioni sede aziendale' : 'Crea una nuova sede aziendale'}</p>
        </div>
        <button onClick={() => navigate('/hr/sites')} className="btn-secondary">
          ← Indietro
        </button>
      </div>

      {/* Form */}
      <form onSubmit={handleSubmit} className="form-container">
        {/* Informazioni Base */}
        <div className="form-section">
          <h3>📋 Informazioni Base</h3>

          <div className="form-group">
            <label htmlFor="name">
              Nome Sede <span className="required">*</span>
            </label>
            <input
              type="text"
              id="name"
              name="name"
              value={formData.name}
              onChange={handleChange}
              placeholder="es: Sede Milano Centro"
              className={errors.name ? 'error' : ''}
            />
            {errors.name && <span className="error-text">{errors.name}</span>}
          </div>

          <div className="form-group">
            <label htmlFor="code">Codice Sede</label>
            <input
              type="text"
              id="code"
              name="code"
              value={formData.code}
              onChange={handleChange}
              placeholder="es: MI-01"
            />
            <small>Codice identificativo opzionale</small>
          </div>

          <div className="form-group">
            <label htmlFor="address">
              Indirizzo <span className="required">*</span>
            </label>
            <textarea
              id="address"
              name="address"
              value={formData.address}
              onChange={handleChange}
              placeholder="Via/Piazza, Numero civico, CAP Città, Provincia"
              rows="3"
              className={errors.address ? 'error' : ''}
            />
            {errors.address && <span className="error-text">{errors.address}</span>}
          </div>
        </div>

        {/* Site Manager */}
        <div className="form-section">
          <h3>👤 Responsabile Sede</h3>

          <div className="form-group">
            <label htmlFor="siteManagerId">Site Manager</label>
            <select
              id="siteManagerId"
              name="siteManagerId"
              value={formData.siteManagerId}
              onChange={handleChange}
            >
              <option value="">-- Nessun Site Manager --</option>
              {users.map(user => (
                <option key={user.id} value={user.id}>
                  {user.fullName || user.username} - {user.role}
                </option>
              ))}
            </select>
            <small>Opzionale - Responsabile per questa sede</small>
          </div>
        </div>

        {/* GPS Coordinates */}
        <div className="form-section">
          <h3>🗺️ Coordinate GPS (Opzionali)</h3>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="latitude">Latitudine</label>
              <input
                type="number"
                id="latitude"
                name="latitude"
                value={formData.latitude}
                onChange={handleChange}
                placeholder="45.4642"
                step="0.000001"
                className={errors.latitude ? 'error' : ''}
              />
              {errors.latitude && <span className="error-text">{errors.latitude}</span>}
              <small>Valore tra -90 e 90</small>
            </div>

            <div className="form-group">
              <label htmlFor="longitude">Longitudine</label>
              <input
                type="number"
                id="longitude"
                name="longitude"
                value={formData.longitude}
                onChange={handleChange}
                placeholder="9.1900"
                step="0.000001"
                className={errors.longitude ? 'error' : ''}
              />
              {errors.longitude && <span className="error-text">{errors.longitude}</span>}
              <small>Valore tra -180 e 180</small>
            </div>
          </div>

          <div className="info-box">
            <p>
              💡 <strong>Suggerimento:</strong> Puoi ottenere le coordinate GPS da Google Maps
              facendo click destro sulla mappa e selezionando "Copia coordinate".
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
            onClick={() => navigate('/hr/sites')}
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
            {saving ? 'Salvataggio...' : (isEditMode ? '💾 Salva Modifiche' : '➕ Crea Sede')}
          </button>
        </div>
      </form>
    </div>
  );
}

export default SiteForm;
