import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './VehicleForm.css';

function VehicleForm() {
  const { id } = useParams();
  const navigate = useNavigate();
  const isEditMode = !!id;

  const [loading, setLoading] = useState(isEditMode);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState(null);

  const [formData, setFormData] = useState({
    licensePlate: '',
    brand: '',
    model: '',
    year: new Date().getFullYear(),
    vehicleType: 'Auto',
    insuranceExpiryDate: '',
    taxExpiryDate: '',
    inspectionExpiryDate: '',
    nextMaintenanceDate: '',
  });

  const [errors, setErrors] = useState({});

  const vehicleTypes = ['Auto', 'Furgone', 'Camion', 'Moto', 'Altro'];

  useEffect(() => {
    if (isEditMode) {
      fetchVehicle();
    }
  }, [id]);

  const fetchVehicle = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await hrApi.getVehicleById(id);
      setFormData({
        licensePlate: data.licensePlate || '',
        brand: data.brand || '',
        model: data.model || '',
        year: data.year || new Date().getFullYear(),
        vehicleType: data.vehicleType || 'Auto',
        insuranceExpiryDate: data.insuranceExpiryDate ? data.insuranceExpiryDate.split('T')[0] : '',
        taxExpiryDate: data.taxExpiryDate ? data.taxExpiryDate.split('T')[0] : '',
        inspectionExpiryDate: data.inspectionExpiryDate ? data.inspectionExpiryDate.split('T')[0] : '',
        nextMaintenanceDate: data.nextMaintenanceDate ? data.nextMaintenanceDate.split('T')[0] : '',
      });
    } catch (err) {
      console.error('Error fetching vehicle:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento veicolo');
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

    if (!formData.licensePlate.trim()) {
      newErrors.licensePlate = 'Targa obbligatoria';
    }

    if (!formData.brand.trim()) {
      newErrors.brand = 'Marca obbligatoria';
    }

    if (!formData.model.trim()) {
      newErrors.model = 'Modello obbligatorio';
    }

    const currentYear = new Date().getFullYear();
    if (!formData.year || formData.year < 1900 || formData.year > currentYear + 1) {
      newErrors.year = `Anno deve essere tra 1900 e ${currentYear + 1}`;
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
        licensePlate: formData.licensePlate.trim(),
        brand: formData.brand.trim(),
        model: formData.model.trim(),
        year: parseInt(formData.year),
        vehicleType: formData.vehicleType,
        insuranceExpiryDate: formData.insuranceExpiryDate || null,
        taxExpiryDate: formData.taxExpiryDate || null,
        inspectionExpiryDate: formData.inspectionExpiryDate || null,
        nextMaintenanceDate: formData.nextMaintenanceDate || null,
      };

      if (isEditMode) {
        await hrApi.updateVehicle(id, payload);
      } else {
        await hrApi.createVehicle(payload);
      }

      navigate('/hr/vehicles');
    } catch (err) {
      console.error('Error saving vehicle:', err);
      setError(err.response?.data?.message || 'Errore durante il salvataggio');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="vehicle-form">
        <div className="loading">Caricamento...</div>
      </div>
    );
  }

  if (error && isEditMode) {
    return (
      <div className="vehicle-form">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={() => navigate('/hr/vehicles')} className="btn-secondary">
            Torna alla Lista
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="vehicle-form">
      {/* Header */}
      <div className="form-header">
        <div>
          <h1>{isEditMode ? '✏️ Modifica Veicolo' : '➕ Nuovo Veicolo'}</h1>
          <p>{isEditMode ? 'Aggiorna informazioni veicolo' : 'Registra un nuovo veicolo aziendale'}</p>
        </div>
        <button onClick={() => navigate('/hr/vehicles')} className="btn-secondary">
          ← Indietro
        </button>
      </div>

      {/* Form */}
      <form onSubmit={handleSubmit} className="form-container">
        {/* Informazioni Veicolo */}
        <div className="form-section">
          <h3>🚗 Informazioni Veicolo</h3>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="licensePlate">
                Targa <span className="required">*</span>
              </label>
              <input
                type="text"
                id="licensePlate"
                name="licensePlate"
                value={formData.licensePlate}
                onChange={handleChange}
                placeholder="es: AB123CD"
                className={errors.licensePlate ? 'error' : ''}
                style={{ textTransform: 'uppercase' }}
              />
              {errors.licensePlate && <span className="error-text">{errors.licensePlate}</span>}
            </div>

            <div className="form-group">
              <label htmlFor="vehicleType">
                Tipo Veicolo <span className="required">*</span>
              </label>
              <select
                id="vehicleType"
                name="vehicleType"
                value={formData.vehicleType}
                onChange={handleChange}
              >
                {vehicleTypes.map(type => (
                  <option key={type} value={type}>{type}</option>
                ))}
              </select>
            </div>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="brand">
                Marca <span className="required">*</span>
              </label>
              <input
                type="text"
                id="brand"
                name="brand"
                value={formData.brand}
                onChange={handleChange}
                placeholder="es: Fiat, Ford, Mercedes"
                className={errors.brand ? 'error' : ''}
              />
              {errors.brand && <span className="error-text">{errors.brand}</span>}
            </div>

            <div className="form-group">
              <label htmlFor="model">
                Modello <span className="required">*</span>
              </label>
              <input
                type="text"
                id="model"
                name="model"
                value={formData.model}
                onChange={handleChange}
                placeholder="es: Doblò, Transit, Sprinter"
                className={errors.model ? 'error' : ''}
              />
              {errors.model && <span className="error-text">{errors.model}</span>}
            </div>

            <div className="form-group">
              <label htmlFor="year">
                Anno <span className="required">*</span>
              </label>
              <input
                type="number"
                id="year"
                name="year"
                value={formData.year}
                onChange={handleChange}
                min="1900"
                max={new Date().getFullYear() + 1}
                className={errors.year ? 'error' : ''}
              />
              {errors.year && <span className="error-text">{errors.year}</span>}
            </div>
          </div>
        </div>

        {/* Scadenze Documenti */}
        <div className="form-section">
          <h3>📋 Scadenze Documenti</h3>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="insuranceExpiryDate">Scadenza Assicurazione</label>
              <input
                type="date"
                id="insuranceExpiryDate"
                name="insuranceExpiryDate"
                value={formData.insuranceExpiryDate}
                onChange={handleChange}
              />
              <small>Opzionale - Data scadenza polizza</small>
            </div>

            <div className="form-group">
              <label htmlFor="taxExpiryDate">Scadenza Bollo</label>
              <input
                type="date"
                id="taxExpiryDate"
                name="taxExpiryDate"
                value={formData.taxExpiryDate}
                onChange={handleChange}
              />
              <small>Opzionale - Data scadenza bollo auto</small>
            </div>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="inspectionExpiryDate">Scadenza Revisione</label>
              <input
                type="date"
                id="inspectionExpiryDate"
                name="inspectionExpiryDate"
                value={formData.inspectionExpiryDate}
                onChange={handleChange}
              />
              <small>Opzionale - Data scadenza revisione</small>
            </div>

            <div className="form-group">
              <label htmlFor="nextMaintenanceDate">Prossima Manutenzione</label>
              <input
                type="date"
                id="nextMaintenanceDate"
                name="nextMaintenanceDate"
                value={formData.nextMaintenanceDate}
                onChange={handleChange}
              />
              <small>Opzionale - Data prossimo tagliando</small>
            </div>
          </div>

          <div className="info-box">
            <p>
              💡 <strong>Suggerimento:</strong> Le scadenze servono per ricevere notifiche
              automatiche e monitorare lo stato dei documenti del veicolo.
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
            onClick={() => navigate('/hr/vehicles')}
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
            {saving ? 'Salvataggio...' : (isEditMode ? '💾 Salva Modifiche' : '➕ Registra Veicolo')}
          </button>
        </div>
      </form>
    </div>
  );
}

export default VehicleForm;
