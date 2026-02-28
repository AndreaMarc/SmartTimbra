import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './VehicleDetail.css';

function VehicleDetail() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [vehicle, setVehicle] = useState(null);
  const [assignments, setAssignments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetchVehicleDetails();
  }, [id]);

  const fetchVehicleDetails = async () => {
    try {
      setLoading(true);
      setError(null);

      // Fetch vehicle data
      const vehicleData = await hrApi.getVehicleById(id);

      // Normalize API response - backend uses 'licensePlate', frontend expects 'plate'
      if (vehicleData.licensePlate && !vehicleData.plate) {
        vehicleData.plate = vehicleData.licensePlate;
      }
      if (vehicleData.vehicleType && !vehicleData.type) {
        vehicleData.type = vehicleData.vehicleType;
      }

      setVehicle(vehicleData);

      // getVehicleAssignments not implemented yet, set empty for now
      setAssignments([]);
    } catch (err) {
      console.error('Error fetching vehicle details:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento veicolo');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async () => {
    if (!confirm(`Sei sicuro di voler eliminare il veicolo "${vehicle.licensePlate}"?\n\nQuesta azione è irreversibile.`)) {
      return;
    }

    try {
      await hrApi.deleteVehicle(id);
      navigate('/hr/vehicles');
    } catch (err) {
      console.error('Error deleting vehicle:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
    }
  };

  const handleUnassign = async () => {
    if (!confirm(`Rimuovere l'assegnazione corrente del veicolo?`)) {
      return;
    }

    try {
      await hrApi.unassignVehicle(id);
      await fetchVehicleDetails();
    } catch (err) {
      console.error('Error unassigning vehicle:', err);
      alert(err.response?.data?.message || 'Errore durante rimozione assegnazione');
    }
  };

  // Helper to check if date is expiring soon (within 30 days)
  const isExpiringSoon = (dateString) => {
    if (!dateString) return false;
    const date = new Date(dateString);
    const today = new Date();
    const daysUntilExpiry = Math.ceil((date - today) / (1000 * 60 * 60 * 24));
    return daysUntilExpiry > 0 && daysUntilExpiry <= 30;
  };

  const isExpired = (dateString) => {
    if (!dateString) return false;
    const date = new Date(dateString);
    const today = new Date();
    return date < today;
  };

  if (loading) {
    return (
      <div className="vehicle-detail">
        <div className="loading">Caricamento dettagli veicolo...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="vehicle-detail">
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

  if (!vehicle) {
    return (
      <div className="vehicle-detail">
        <div className="error-message">
          <h3>Veicolo non trovato</h3>
          <p>Il veicolo richiesto non esiste o è stato eliminato.</p>
          <button onClick={() => navigate('/hr/vehicles')} className="btn-secondary">
            Torna alla Lista
          </button>
        </div>
      </div>
    );
  }

  // Current assignment
  const currentAssignment = assignments.find(a => a.isActive);

  return (
    <div className="vehicle-detail">
      {/* Breadcrumb */}
      <div className="breadcrumb">
        <Link to="/hr">HR Dashboard</Link>
        <span className="separator">›</span>
        <Link to="/hr/vehicles">Veicoli</Link>
        <span className="separator">›</span>
        <span className="current">{vehicle.licensePlate}</span>
      </div>

      {/* Header */}
      <div className="detail-header">
        <div className="header-info">
          <h1>🚗 {vehicle.licensePlate}</h1>
          {vehicle.vehicleType && (
            <span className="vehicle-type-badge">{vehicle.vehicleType}</span>
          )}
        </div>
        <div className="header-actions">
          <Link to={`/hr/vehicles/${id}/edit`} className="btn-primary">
            ✏️ Modifica
          </Link>
          <button onClick={handleDelete} className="btn-danger">
            🗑️ Elimina
          </button>
        </div>
      </div>

      {/* Info Cards */}
      <div className="info-cards">
        <div className="info-card">
          <div className="card-icon">🏷️</div>
          <div className="card-content">
            <div className="card-label">Marca e Modello</div>
            <div className="card-value">{vehicle.brand} {vehicle.model}</div>
          </div>
        </div>

        <div className="info-card">
          <div className="card-icon">📅</div>
          <div className="card-content">
            <div className="card-label">Anno</div>
            <div className="card-value">{vehicle.year}</div>
          </div>
        </div>

        <div className="info-card">
          <div className="card-icon">🚙</div>
          <div className="card-content">
            <div className="card-label">Tipo Veicolo</div>
            <div className="card-value">{vehicle.vehicleType}</div>
          </div>
        </div>

        <div className={`info-card ${currentAssignment ? 'assigned' : 'unassigned'}`}>
          <div className="card-icon">{currentAssignment ? '👤' : '⚪'}</div>
          <div className="card-content">
            <div className="card-label">Assegnazione</div>
            <div className="card-value">
              {currentAssignment ? vehicle.assignedToUserName : 'Non assegnato'}
            </div>
          </div>
        </div>
      </div>

      {/* Assignment Actions */}
      {currentAssignment ? (
        <div className="assignment-section">
          <div className="assignment-box assigned">
            <div className="assignment-info">
              <span className="assignment-icon">✅</span>
              <div>
                <strong>Assegnato a:</strong> {vehicle.assignedToUserName}
                {currentAssignment.assignedFrom && (
                  <span className="assignment-date">
                    {' '}dal {new Date(currentAssignment.assignedFrom).toLocaleDateString('it-IT')}
                  </span>
                )}
              </div>
            </div>
            <div className="assignment-actions">
              <button onClick={handleUnassign} className="btn-warning">
                ❌ Rimuovi Assegnazione
              </button>
              <Link to={`/hr/vehicles/${id}/assign`} className="btn-secondary">
                🔄 Riassegna
              </Link>
            </div>
          </div>
        </div>
      ) : (
        <div className="assignment-section">
          <div className="assignment-box unassigned">
            <div className="assignment-info">
              <span className="assignment-icon">⚪</span>
              <div>
                <strong>Veicolo non assegnato</strong>
                <p>Questo veicolo è attualmente disponibile</p>
              </div>
            </div>
            <div className="assignment-actions">
              <Link to={`/hr/vehicles/${id}/assign`} className="btn-primary">
                ➕ Assegna Veicolo
              </Link>
            </div>
          </div>
        </div>
      )}

      {/* Document Expiry Dates */}
      <div className="expiry-section">
        <h3>📋 Scadenze Documenti</h3>
        <div className="expiry-grid">
          {vehicle.insuranceExpiryDate && (
            <div className={`expiry-card ${isExpired(vehicle.insuranceExpiryDate) ? 'expired' : isExpiringSoon(vehicle.insuranceExpiryDate) ? 'expiring' : ''}`}>
              <div className="expiry-icon">🛡️</div>
              <div className="expiry-info">
                <div className="expiry-label">Assicurazione</div>
                <div className="expiry-date">
                  {new Date(vehicle.insuranceExpiryDate).toLocaleDateString('it-IT')}
                </div>
                {isExpired(vehicle.insuranceExpiryDate) && (
                  <span className="expiry-status expired">Scaduta!</span>
                )}
                {isExpiringSoon(vehicle.insuranceExpiryDate) && !isExpired(vehicle.insuranceExpiryDate) && (
                  <span className="expiry-status expiring">In scadenza</span>
                )}
              </div>
            </div>
          )}

          {vehicle.taxExpiryDate && (
            <div className={`expiry-card ${isExpired(vehicle.taxExpiryDate) ? 'expired' : isExpiringSoon(vehicle.taxExpiryDate) ? 'expiring' : ''}`}>
              <div className="expiry-icon">💳</div>
              <div className="expiry-info">
                <div className="expiry-label">Bollo</div>
                <div className="expiry-date">
                  {new Date(vehicle.taxExpiryDate).toLocaleDateString('it-IT')}
                </div>
                {isExpired(vehicle.taxExpiryDate) && (
                  <span className="expiry-status expired">Scaduto!</span>
                )}
                {isExpiringSoon(vehicle.taxExpiryDate) && !isExpired(vehicle.taxExpiryDate) && (
                  <span className="expiry-status expiring">In scadenza</span>
                )}
              </div>
            </div>
          )}

          {vehicle.inspectionExpiryDate && (
            <div className={`expiry-card ${isExpired(vehicle.inspectionExpiryDate) ? 'expired' : isExpiringSoon(vehicle.inspectionExpiryDate) ? 'expiring' : ''}`}>
              <div className="expiry-icon">🔍</div>
              <div className="expiry-info">
                <div className="expiry-label">Revisione</div>
                <div className="expiry-date">
                  {new Date(vehicle.inspectionExpiryDate).toLocaleDateString('it-IT')}
                </div>
                {isExpired(vehicle.inspectionExpiryDate) && (
                  <span className="expiry-status expired">Scaduta!</span>
                )}
                {isExpiringSoon(vehicle.inspectionExpiryDate) && !isExpired(vehicle.inspectionExpiryDate) && (
                  <span className="expiry-status expiring">In scadenza</span>
                )}
              </div>
            </div>
          )}

          {vehicle.nextMaintenanceDate && (
            <div className={`expiry-card ${isExpired(vehicle.nextMaintenanceDate) ? 'expired' : isExpiringSoon(vehicle.nextMaintenanceDate) ? 'expiring' : ''}`}>
              <div className="expiry-icon">🔧</div>
              <div className="expiry-info">
                <div className="expiry-label">Manutenzione</div>
                <div className="expiry-date">
                  {new Date(vehicle.nextMaintenanceDate).toLocaleDateString('it-IT')}
                </div>
                {isExpired(vehicle.nextMaintenanceDate) && (
                  <span className="expiry-status expired">Scaduta!</span>
                )}
                {isExpiringSoon(vehicle.nextMaintenanceDate) && !isExpired(vehicle.nextMaintenanceDate) && (
                  <span className="expiry-status expiring">In scadenza</span>
                )}
              </div>
            </div>
          )}
        </div>

        {!vehicle.insuranceExpiryDate && !vehicle.taxExpiryDate && !vehicle.inspectionExpiryDate && !vehicle.nextMaintenanceDate && (
          <div className="no-data">
            <p>Nessuna scadenza configurata</p>
          </div>
        )}
      </div>

      {/* Assignment History */}
      {assignments.length > 0 && (
        <div className="history-section">
          <h3>📜 Storico Assegnazioni</h3>
          <div className="history-table">
            <table>
              <thead>
                <tr>
                  <th>Dipendente</th>
                  <th>Dal</th>
                  <th>Al</th>
                  <th>Stato</th>
                </tr>
              </thead>
              <tbody>
                {assignments.map((assignment, index) => (
                  <tr key={index}>
                    <td><strong>{assignment.userName || '-'}</strong></td>
                    <td>
                      {assignment.assignedFrom
                        ? new Date(assignment.assignedFrom).toLocaleDateString('it-IT')
                        : '-'}
                    </td>
                    <td>
                      {assignment.assignedTo
                        ? new Date(assignment.assignedTo).toLocaleDateString('it-IT')
                        : '-'}
                    </td>
                    <td>
                      <span className={`status-badge ${assignment.isActive ? 'active' : 'inactive'}`}>
                        {assignment.isActive ? 'Attivo' : 'Completato'}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {/* Actions Footer */}
      <div className="detail-footer">
        <button onClick={() => navigate('/hr/vehicles')} className="btn-secondary">
          ← Torna alla Lista
        </button>
        <div className="footer-actions">
          <Link to={`/hr/vehicles/${id}/edit`} className="btn-primary">
            ✏️ Modifica Veicolo
          </Link>
          <button onClick={handleDelete} className="btn-danger">
            🗑️ Elimina Veicolo
          </button>
        </div>
      </div>
    </div>
  );
}

export default VehicleDetail;
