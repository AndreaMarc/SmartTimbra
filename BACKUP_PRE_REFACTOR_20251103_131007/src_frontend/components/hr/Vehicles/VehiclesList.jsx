import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './VehiclesList.css';

function VehiclesList() {
  const navigate = useNavigate();
  const [vehicles, setVehicles] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [filterType, setFilterType] = useState('all');

  useEffect(() => {
    fetchVehicles();
  }, []);

  const fetchVehicles = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await hrApi.getAllVehicles();
      setVehicles(data || []);
    } catch (err) {
      console.error('Error fetching vehicles:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento veicoli');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id, plate) => {
    if (!confirm(`Sei sicuro di voler eliminare il veicolo "${plate}"?`)) {
      return;
    }

    try {
      await hrApi.deleteVehicle(id);
      setVehicles(vehicles.filter(v => v.id !== id));
    } catch (err) {
      console.error('Error deleting vehicle:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
    }
  };

  // Filter vehicles
  const filteredVehicles = vehicles.filter(vehicle => {
    // Search filter
    if (searchTerm) {
      const search = searchTerm.toLowerCase();
      const matchPlate = vehicle.licensePlate?.toLowerCase().includes(search);
      const matchBrand = vehicle.brand?.toLowerCase().includes(search);
      const matchModel = vehicle.model?.toLowerCase().includes(search);
      const matchAssigned = vehicle.assignedToUserName?.toLowerCase().includes(search);
      if (!matchPlate && !matchBrand && !matchModel && !matchAssigned) return false;
    }

    // Type filter
    if (filterType !== 'all' && vehicle.vehicleType !== filterType) {
      return false;
    }

    return true;
  });

  // Get unique vehicle types for filter
  const vehicleTypes = [...new Set(vehicles.map(v => v.vehicleType).filter(Boolean))];

  if (loading) {
    return (
      <div className="vehicles-list">
        <div className="loading">Caricamento veicoli...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="vehicles-list">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={fetchVehicles} className="btn-retry">Riprova</button>
        </div>
      </div>
    );
  }

  return (
    <div className="vehicles-list">
      {/* Header */}
      <div className="list-header">
        <div>
          <h1>🚗 Parco Veicoli</h1>
          <p>Gestione veicoli e mezzi aziendali</p>
        </div>
        <button
          onClick={() => navigate('/hr/vehicles/new')}
          className="btn-primary"
        >
          ➕ Nuovo Veicolo
        </button>
      </div>

      {/* Search & Filters */}
      <div className="search-section">
        <input
          type="text"
          placeholder="🔍 Cerca per targa, marca, modello o assegnatario..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          className="search-input"
        />
        <select
          value={filterType}
          onChange={(e) => setFilterType(e.target.value)}
          className="filter-select"
        >
          <option value="all">Tutti i Tipi</option>
          {vehicleTypes.map(type => (
            <option key={type} value={type}>{type}</option>
          ))}
        </select>
        <div className="search-stats">
          Visualizzati: <strong>{filteredVehicles.length}</strong> / {vehicles.length}
        </div>
      </div>

      {/* Vehicles Grid */}
      {filteredVehicles.length === 0 ? (
        <div className="no-data">
          <p>😕 Nessun veicolo trovato</p>
          {searchTerm || filterType !== 'all' ? (
            <button
              onClick={() => {
                setSearchTerm('');
                setFilterType('all');
              }}
              className="btn-secondary"
            >
              Rimuovi Filtri
            </button>
          ) : (
            <button onClick={() => navigate('/hr/vehicles/new')} className="btn-primary">
              Aggiungi Primo Veicolo
            </button>
          )}
        </div>
      ) : (
        <div className="vehicles-grid">
          {filteredVehicles.map(vehicle => (
            <div key={vehicle.id} className="vehicle-card">
              <div className="vehicle-header">
                <div className="vehicle-title">
                  <Link to={`/hr/vehicles/${vehicle.id}`} className="vehicle-plate">
                    {vehicle.licensePlate || 'N/A'}
                  </Link>
                  {vehicle.vehicleType && (
                    <span className="vehicle-type">{vehicle.vehicleType}</span>
                  )}
                </div>
                <div className="vehicle-actions">
                  <Link
                    to={`/hr/vehicles/${vehicle.id}`}
                    className="btn-icon"
                    title="Dettagli"
                  >
                    👁️
                  </Link>
                  <Link
                    to={`/hr/vehicles/${vehicle.id}/edit`}
                    className="btn-icon"
                    title="Modifica"
                  >
                    ✏️
                  </Link>
                  <button
                    onClick={() => handleDelete(vehicle.id, vehicle.licensePlate)}
                    className="btn-icon btn-danger"
                    title="Elimina"
                  >
                    🗑️
                  </button>
                </div>
              </div>

              <div className="vehicle-body">
                <div className="vehicle-info-main">
                  <span className="vehicle-brand">{vehicle.brand || '-'}</span>
                  <span className="vehicle-model">{vehicle.model || '-'}</span>
                </div>

                {vehicle.year && (
                  <div className="vehicle-info">
                    <span className="info-icon">📅</span>
                    <span className="info-text">Anno: <strong>{vehicle.year}</strong></span>
                  </div>
                )}

                {vehicle.assignedToUserName ? (
                  <div className="vehicle-info assigned">
                    <span className="info-icon">👤</span>
                    <span className="info-text">
                      Assegnato a: <strong>{vehicle.assignedToUserName}</strong>
                    </span>
                  </div>
                ) : (
                  <div className="vehicle-info unassigned">
                    <span className="info-icon">⚪</span>
                    <span className="info-text">Non assegnato</span>
                  </div>
                )}

                {vehicle.nextMaintenanceDate && (
                  <div className="vehicle-info maintenance">
                    <span className="info-icon">🔧</span>
                    <span className="info-text">
                      Prossima Manutenzione:
                      <strong> {new Date(vehicle.nextMaintenanceDate).toLocaleDateString('it-IT')}</strong>
                    </span>
                  </div>
                )}
              </div>

              <div className="vehicle-footer">
                <Link
                  to={`/hr/vehicles/${vehicle.id}`}
                  className="btn-view-details"
                >
                  Vedi Dettagli →
                </Link>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Info Box */}
      <div className="info-box">
        <h4>ℹ️ Gestione Parco Veicoli</h4>
        <ul>
          <li><strong>Veicoli:</strong> Registra auto, furgoni, mezzi aziendali</li>
          <li><strong>Assegnazione:</strong> Assegna veicoli a dipendenti specifici</li>
          <li><strong>Manutenzione:</strong> Traccia scadenze tagliandi e revisioni</li>
          <li><strong>Documenti:</strong> Monitora assicurazione, bollo, revisione</li>
        </ul>
      </div>
    </div>
  );
}

export default VehiclesList;
