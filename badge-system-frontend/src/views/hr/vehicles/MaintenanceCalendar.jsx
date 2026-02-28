import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './MaintenanceCalendar.css';

function MaintenanceCalendar() {
  const navigate = useNavigate();
  const [vehicles, setVehicles] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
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

  // Build list of all expiry events
  const buildExpiryEvents = () => {
    const events = [];

    vehicles.forEach(vehicle => {
      if (vehicle.insuranceExpiryDate) {
        events.push({
          vehicleId: vehicle.id,
          vehiclePlate: vehicle.licensePlate,
          type: 'insurance',
          typeName: 'Assicurazione',
          icon: '🛡️',
          date: vehicle.insuranceExpiryDate,
        });
      }

      if (vehicle.taxExpiryDate) {
        events.push({
          vehicleId: vehicle.id,
          vehiclePlate: vehicle.licensePlate,
          type: 'tax',
          typeName: 'Bollo',
          icon: '💳',
          date: vehicle.taxExpiryDate,
        });
      }

      if (vehicle.inspectionExpiryDate) {
        events.push({
          vehicleId: vehicle.id,
          vehiclePlate: vehicle.licensePlate,
          type: 'inspection',
          typeName: 'Revisione',
          icon: '🔍',
          date: vehicle.inspectionExpiryDate,
        });
      }

      if (vehicle.nextMaintenanceDate) {
        events.push({
          vehicleId: vehicle.id,
          vehiclePlate: vehicle.licensePlate,
          type: 'maintenance',
          typeName: 'Manutenzione',
          icon: '🔧',
          date: vehicle.nextMaintenanceDate,
        });
      }
    });

    // Sort by date
    events.sort((a, b) => new Date(a.date) - new Date(b.date));

    return events;
  };

  const isExpired = (dateString) => {
    const date = new Date(dateString);
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    return date < today;
  };

  const isExpiringSoon = (dateString) => {
    const date = new Date(dateString);
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const daysUntilExpiry = Math.ceil((date - today) / (1000 * 60 * 60 * 24));
    return daysUntilExpiry > 0 && daysUntilExpiry <= 30;
  };

  const getDaysUntilExpiry = (dateString) => {
    const date = new Date(dateString);
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const daysUntilExpiry = Math.ceil((date - today) / (1000 * 60 * 60 * 24));
    return daysUntilExpiry;
  };

  const getStatus = (dateString) => {
    if (isExpired(dateString)) return 'expired';
    if (isExpiringSoon(dateString)) return 'expiring';
    return 'valid';
  };

  const allEvents = buildExpiryEvents();

  // Filter events
  const filteredEvents = filterType === 'all'
    ? allEvents
    : allEvents.filter(event => event.type === filterType);

  // Group by status
  const expiredEvents = filteredEvents.filter(e => isExpired(e.date));
  const expiringEvents = filteredEvents.filter(e => !isExpired(e.date) && isExpiringSoon(e.date));
  const validEvents = filteredEvents.filter(e => !isExpired(e.date) && !isExpiringSoon(e.date));

  if (loading) {
    return (
      <div className="maintenance-calendar">
        <div className="loading">Caricamento calendario manutenzione...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="maintenance-calendar">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={fetchVehicles} className="btn-retry">Riprova</button>
        </div>
      </div>
    );
  }

  return (
    <div className="maintenance-calendar">
      {/* Header */}
      <div className="list-header">
        <div>
          <h1>📅 Calendario Scadenze</h1>
          <p>Monitora scadenze documenti e manutenzioni veicoli</p>
        </div>
        <button
          onClick={() => navigate('/hr/vehicles')}
          className="btn-secondary"
        >
          ← Torna ai Veicoli
        </button>
      </div>

      {/* Summary Cards */}
      <div className="summary-cards">
        <div className="summary-card expired">
          <div className="card-icon">❌</div>
          <div className="card-content">
            <div className="card-value">{expiredEvents.length}</div>
            <div className="card-label">Scadute</div>
          </div>
        </div>

        <div className="summary-card expiring">
          <div className="card-icon">⚠️</div>
          <div className="card-content">
            <div className="card-value">{expiringEvents.length}</div>
            <div className="card-label">In Scadenza (30gg)</div>
          </div>
        </div>

        <div className="summary-card valid">
          <div className="card-icon">✅</div>
          <div className="card-content">
            <div className="card-value">{validEvents.length}</div>
            <div className="card-label">Valide</div>
          </div>
        </div>

        <div className="summary-card total">
          <div className="card-icon">📊</div>
          <div className="card-content">
            <div className="card-value">{filteredEvents.length}</div>
            <div className="card-label">Totale</div>
          </div>
        </div>
      </div>

      {/* Filter */}
      <div className="filter-section">
        <label>Filtra per tipo:</label>
        <select
          value={filterType}
          onChange={(e) => setFilterType(e.target.value)}
          className="filter-select"
        >
          <option value="all">Tutti</option>
          <option value="insurance">Assicurazione</option>
          <option value="tax">Bollo</option>
          <option value="inspection">Revisione</option>
          <option value="maintenance">Manutenzione</option>
        </select>
      </div>

      {/* Events List */}
      {filteredEvents.length === 0 ? (
        <div className="no-data">
          <p>📭 Nessuna scadenza configurata</p>
          <button onClick={() => navigate('/hr/vehicles/new')} className="btn-primary">
            Aggiungi Veicolo
          </button>
        </div>
      ) : (
        <>
          {/* Expired */}
          {expiredEvents.length > 0 && (
            <div className="events-section">
              <h3 className="section-title expired">
                <span>❌ Scadute ({expiredEvents.length})</span>
              </h3>
              <div className="events-list">
                {expiredEvents.map((event, index) => (
                  <div key={index} className="event-card expired">
                    <div className="event-icon">{event.icon}</div>
                    <div className="event-info">
                      <div className="event-header">
                        <Link
                          to={`/hr/vehicles/${event.vehicleId}`}
                          className="event-vehicle"
                        >
                          {event.vehiclePlate}
                        </Link>
                        <span className="event-type">{event.typeName}</span>
                      </div>
                      <div className="event-date">
                        Scadenza: {new Date(event.date).toLocaleDateString('it-IT')}
                      </div>
                      <div className="event-status expired">
                        Scaduta da {Math.abs(getDaysUntilExpiry(event.date))} giorni
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Expiring Soon */}
          {expiringEvents.length > 0 && (
            <div className="events-section">
              <h3 className="section-title expiring">
                <span>⚠️ In Scadenza ({expiringEvents.length})</span>
              </h3>
              <div className="events-list">
                {expiringEvents.map((event, index) => (
                  <div key={index} className="event-card expiring">
                    <div className="event-icon">{event.icon}</div>
                    <div className="event-info">
                      <div className="event-header">
                        <Link
                          to={`/hr/vehicles/${event.vehicleId}`}
                          className="event-vehicle"
                        >
                          {event.vehiclePlate}
                        </Link>
                        <span className="event-type">{event.typeName}</span>
                      </div>
                      <div className="event-date">
                        Scadenza: {new Date(event.date).toLocaleDateString('it-IT')}
                      </div>
                      <div className="event-status expiring">
                        Mancano {getDaysUntilExpiry(event.date)} giorni
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Valid */}
          {validEvents.length > 0 && (
            <div className="events-section">
              <h3 className="section-title valid">
                <span>✅ Valide ({validEvents.length})</span>
              </h3>
              <div className="events-list">
                {validEvents.map((event, index) => (
                  <div key={index} className="event-card valid">
                    <div className="event-icon">{event.icon}</div>
                    <div className="event-info">
                      <div className="event-header">
                        <Link
                          to={`/hr/vehicles/${event.vehicleId}`}
                          className="event-vehicle"
                        >
                          {event.vehiclePlate}
                        </Link>
                        <span className="event-type">{event.typeName}</span>
                      </div>
                      <div className="event-date">
                        Scadenza: {new Date(event.date).toLocaleDateString('it-IT')}
                      </div>
                      <div className="event-status valid">
                        Mancano {getDaysUntilExpiry(event.date)} giorni
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
}

export default MaintenanceCalendar;
