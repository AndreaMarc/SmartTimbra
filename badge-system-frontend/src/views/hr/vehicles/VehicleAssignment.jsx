import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './VehicleAssignment.css';

function VehicleAssignment() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [vehicle, setVehicle] = useState(null);
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState(null);

  const [formData, setFormData] = useState({
    userId: '',
    assignedFrom: new Date().toISOString().split('T')[0],
    assignedTo: '',
  });

  const [errors, setErrors] = useState({});

  useEffect(() => {
    fetchData();
  }, [id]);

  const fetchData = async () => {
    try {
      setLoading(true);
      setError(null);

      const [vehicleData, usersData] = await Promise.all([
        hrApi.getVehicleById(id),
        hrApi.employees.getAll()
      ]);

      setVehicle(vehicleData);
      setUsers(usersData || []);
    } catch (err) {
      console.error('Error fetching data:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento dati');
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

    if (!formData.userId) {
      newErrors.userId = 'Seleziona un dipendente';
    }

    if (!formData.assignedFrom) {
      newErrors.assignedFrom = 'Data inizio obbligatoria';
    }

    // If assignedTo is provided, validate it's after assignedFrom
    if (formData.assignedTo && formData.assignedFrom) {
      const from = new Date(formData.assignedFrom);
      const to = new Date(formData.assignedTo);
      if (to < from) {
        newErrors.assignedTo = 'Data fine deve essere successiva a data inizio';
      }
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
        userId: parseInt(formData.userId),
        assignedFrom: formData.assignedFrom,
        assignedTo: formData.assignedTo || null,
      };

      await hrApi.assignVehicle(id, payload);
      navigate(`/hr/vehicles/${id}`);
    } catch (err) {
      console.error('Error assigning vehicle:', err);
      setError(err.response?.data?.message || 'Errore durante assegnazione');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="vehicle-assignment">
        <div className="loading">Caricamento...</div>
      </div>
    );
  }

  if (error && !vehicle) {
    return (
      <div className="vehicle-assignment">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={() => navigate(`/hr/vehicles/${id}`)} className="btn-secondary">
            Torna al Veicolo
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="vehicle-assignment">
      {/* Header */}
      <div className="form-header">
        <div>
          <h1>🚗 Assegna Veicolo</h1>
          <p>Assegna il veicolo <strong>{vehicle.licensePlate}</strong> a un dipendente</p>
        </div>
        <button onClick={() => navigate(`/hr/vehicles/${id}`)} className="btn-secondary">
          ← Indietro
        </button>
      </div>

      {/* Vehicle Info Card */}
      <div className="vehicle-info-card">
        <div className="vehicle-icon">🚗</div>
        <div className="vehicle-info">
          <div className="vehicle-plate">{vehicle.licensePlate}</div>
          <div className="vehicle-model">
            {vehicle.brand} {vehicle.model} ({vehicle.year})
          </div>
          {vehicle.assignedToUserName && (
            <div className="vehicle-current-assignment">
              ⚠️ Attualmente assegnato a: <strong>{vehicle.assignedToUserName}</strong>
            </div>
          )}
        </div>
      </div>

      {/* Assignment Form */}
      <form onSubmit={handleSubmit} className="form-container">
        <div className="form-section">
          <h3>👤 Assegnazione</h3>

          <div className="form-group">
            <label htmlFor="userId">
              Dipendente <span className="required">*</span>
            </label>
            <select
              id="userId"
              name="userId"
              value={formData.userId}
              onChange={handleChange}
              className={errors.userId ? 'error' : ''}
            >
              <option value="">-- Seleziona Dipendente --</option>
              {users.map(user => (
                <option key={user.id} value={user.id}>
                  {user.fullName || user.username} - {user.role}
                  {user.departmentName && ` (${user.departmentName})`}
                </option>
              ))}
            </select>
            {errors.userId && <span className="error-text">{errors.userId}</span>}
          </div>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="assignedFrom">
                Data Inizio Assegnazione <span className="required">*</span>
              </label>
              <input
                type="date"
                id="assignedFrom"
                name="assignedFrom"
                value={formData.assignedFrom}
                onChange={handleChange}
                className={errors.assignedFrom ? 'error' : ''}
              />
              {errors.assignedFrom && <span className="error-text">{errors.assignedFrom}</span>}
            </div>

            <div className="form-group">
              <label htmlFor="assignedTo">Data Fine Assegnazione</label>
              <input
                type="date"
                id="assignedTo"
                name="assignedTo"
                value={formData.assignedTo}
                onChange={handleChange}
                className={errors.assignedTo ? 'error' : ''}
              />
              <small>Opzionale - Lascia vuoto per assegnazione a tempo indeterminato</small>
              {errors.assignedTo && <span className="error-text">{errors.assignedTo}</span>}
            </div>
          </div>

          <div className="info-box">
            <p>
              💡 <strong>Note:</strong>
            </p>
            <ul>
              <li>Se il veicolo è già assegnato, questa operazione chiuderà l'assegnazione corrente</li>
              <li>La data fine è opzionale e può essere lasciata vuota</li>
              <li>Potrai modificare o rimuovere l'assegnazione in seguito</li>
            </ul>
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
            onClick={() => navigate(`/hr/vehicles/${id}`)}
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
            {saving ? 'Assegnazione...' : '✅ Assegna Veicolo'}
          </button>
        </div>
      </form>
    </div>
  );
}

export default VehicleAssignment;
