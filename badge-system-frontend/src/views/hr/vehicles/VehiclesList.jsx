import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import { useDataFetch } from '../../../hooks/useDataFetch';
import { useSearch } from '../../../hooks/useSearch';
import { LoadingSpinner } from '../../../components/ui/LoadingSpinner';
import { ErrorMessage } from '../../../components/ui/ErrorMessage';
import { SearchBar } from '../../../components/ui/SearchBar';
import { InfoBox } from '../../../components/ui/InfoBox';
import './VehiclesList.css';

function VehiclesList() {
  const navigate = useNavigate();
  const { data: vehicles, loading, error, refetch, setData: setVehicles } = useDataFetch(hrApi.getAllVehicles);
  const { filtered: filteredVehicles, searchTerm, setSearchTerm } = useSearch(
    vehicles || [],
    ['licensePlate', 'brand', 'model', 'assignedToUserName']
  );
  const [filterType, setFilterType] = useState('all');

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

  // Apply type filter to search-filtered results
  const finalFiltered = filteredVehicles.filter(vehicle => {
    if (filterType !== 'all' && vehicle.vehicleType !== filterType) {
      return false;
    }
    return true;
  });

  // Get unique vehicle types for filter
  const vehicleTypes = [...new Set((vehicles || []).map(v => v.vehicleType).filter(Boolean))];

  if (loading) return <LoadingSpinner size="large" message="Caricamento veicoli..." />;
  if (error) return <ErrorMessage message={error} onRetry={refetch} />;

  return (
    <div className="vehicles-list">
      {/* Header */}
      <div className="list-header">
        <div>
          <h1>🚗 Parco Veicoli</h1>
          <p>Gestione veicoli e mezzi aziendali</p>
        </div>
        <div className="header-actions">
          <button className="btn-back" onClick={() => navigate('/hr')}>
            ← Torna a HR Dashboard
          </button>
          <button
            onClick={() => navigate('/hr/vehicles/gantt')}
            className="btn-secondary"
          >
            📅 Vista Gantt
          </button>
          <button
            onClick={() => navigate('/hr/vehicles/new')}
            className="btn-primary"
          >
            ➕ Nuovo Veicolo
          </button>
        </div>
      </div>

      {/* Search & Filters */}
      <div className="search-section">
        <SearchBar
          value={searchTerm}
          onChange={setSearchTerm}
          placeholder="Cerca per targa, marca, modello o assegnatario..."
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
          Visualizzati: <strong>{finalFiltered.length}</strong> / {vehicles.length}
        </div>
      </div>

      {/* Vehicles Grid */}
      {finalFiltered.length === 0 ? (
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
          {finalFiltered.map(vehicle => (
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
                  <div
                    className="vehicle-info unassigned clickable"
                    onClick={() => navigate(`/hr/vehicles/${vehicle.id}/assign`)}
                    title="Clicca per assegnare questo veicolo"
                  >
                    <span className="info-icon">⚪</span>
                    <span className="info-text">Non assegnato - Clicca per assegnare</span>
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
      <InfoBox title="Gestione Parco Veicoli">
        <ul>
          <li><strong>Veicoli:</strong> Registra auto, furgoni, mezzi aziendali</li>
          <li><strong>Assegnazione:</strong> Assegna veicoli a dipendenti specifici</li>
          <li><strong>Manutenzione:</strong> Traccia scadenze tagliandi e revisioni</li>
          <li><strong>Documenti:</strong> Monitora assicurazione, bollo, revisione</li>
        </ul>
      </InfoBox>
    </div>
  );
}

export default VehiclesList;
