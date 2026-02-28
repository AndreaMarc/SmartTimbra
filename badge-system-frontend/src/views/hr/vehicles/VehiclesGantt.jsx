import { useState, useEffect, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import { LoadingSpinner } from '../../../components/ui/LoadingSpinner';
import { ErrorMessage } from '../../../components/ui/ErrorMessage';
import './VehiclesGantt.css';

function VehiclesGantt() {
  const navigate = useNavigate();
  const [vehicles, setVehicles] = useState([]);
  const [assignments, setAssignments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [viewMode, setViewMode] = useState('month'); // week, month, quarter, year
  const [currentDate, setCurrentDate] = useState(new Date());

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);

      const vehiclesData = await hrApi.getAllVehicles();
      setVehicles(vehiclesData);

      // Carica lo storico assegnazioni per tutti i veicoli
      const allAssignments = [];
      for (const vehicle of vehiclesData) {
        try {
          const history = await hrApi.getVehicleHistory(vehicle.id);
          allAssignments.push(...history.map(h => ({
            ...h,
            vehicleId: vehicle.id,
            vehiclePlate: vehicle.licensePlate
          })));
        } catch (err) {
          console.error(`Error loading history for vehicle ${vehicle.id}:`, err);
        }
      }
      setAssignments(allAssignments);
    } catch (err) {
      console.error('Error loading data:', err);
      setError(err.message || 'Errore nel caricamento dati');
    } finally {
      setLoading(false);
    }
  };

  // Calcola il range di date da visualizzare
  const dateRange = useMemo(() => {
    const start = new Date(currentDate);
    let end = new Date(currentDate);
    let days = 30;

    switch (viewMode) {
      case 'week':
        start.setDate(start.getDate() - start.getDay()); // Inizio settimana
        end = new Date(start);
        end.setDate(end.getDate() + 6);
        days = 7;
        break;
      case 'month':
        start.setDate(1);
        end = new Date(start.getFullYear(), start.getMonth() + 1, 0);
        days = end.getDate();
        break;
      case 'quarter':
        const quarter = Math.floor(start.getMonth() / 3);
        start.setMonth(quarter * 3, 1);
        end = new Date(start.getFullYear(), quarter * 3 + 3, 0);
        days = Math.ceil((end - start) / (1000 * 60 * 60 * 24));
        break;
      case 'year':
        start.setMonth(0, 1);
        end = new Date(start.getFullYear(), 11, 31);
        days = Math.ceil((end - start) / (1000 * 60 * 60 * 24));
        break;
    }

    return { start, end, days };
  }, [currentDate, viewMode]);

  // Genera array di date per l'header
  const dateHeaders = useMemo(() => {
    const headers = [];
    const current = new Date(dateRange.start);

    while (current <= dateRange.end) {
      headers.push(new Date(current));
      current.setDate(current.getDate() + 1);
    }

    return headers;
  }, [dateRange]);

  // Calcola la posizione e larghezza delle barre di assegnazione
  const getBarPosition = (assignment) => {
    const assignedFrom = new Date(assignment.assignedFrom);
    const assignedTo = assignment.assignedTo ? new Date(assignment.assignedTo) : new Date();

    const rangeStart = dateRange.start.getTime();
    const rangeEnd = dateRange.end.getTime();
    const rangeDuration = rangeEnd - rangeStart;

    const barStart = Math.max(assignedFrom.getTime(), rangeStart);
    const barEnd = Math.min(assignedTo.getTime(), rangeEnd);

    if (barEnd < rangeStart || barStart > rangeEnd) {
      return null; // Assignment non visibile nel range corrente
    }

    const left = ((barStart - rangeStart) / rangeDuration) * 100;
    const width = ((barEnd - barStart) / rangeDuration) * 100;

    return { left: `${left}%`, width: `${width}%` };
  };

  // Naviga tra periodi
  const navigatePeriod = (direction) => {
    const newDate = new Date(currentDate);

    switch (viewMode) {
      case 'week':
        newDate.setDate(newDate.getDate() + (direction * 7));
        break;
      case 'month':
        newDate.setMonth(newDate.getMonth() + direction);
        break;
      case 'quarter':
        newDate.setMonth(newDate.getMonth() + (direction * 3));
        break;
      case 'year':
        newDate.setFullYear(newDate.getFullYear() + direction);
        break;
    }

    setCurrentDate(newDate);
  };

  if (loading) return <LoadingSpinner size="large" message="Caricamento dati..." />;
  if (error) return <ErrorMessage message={error} onRetry={loadData} />;

  return (
    <div className="vehicles-gantt">
      {/* Header */}
      <div className="gantt-header">
        <div>
          <h1>📅 Gantt Veicoli</h1>
          <p>Visualizzazione utilizzo veicoli nel tempo</p>
        </div>
        <div className="header-actions">
          <button className="btn-secondary" onClick={() => navigate('/hr/vehicles')}>
            ← Torna alla Lista
          </button>
        </div>
      </div>

      {/* Controls */}
      <div className="gantt-controls">
        <div className="view-mode-selector">
          <button
            className={viewMode === 'week' ? 'active' : ''}
            onClick={() => setViewMode('week')}
          >
            Settimana
          </button>
          <button
            className={viewMode === 'month' ? 'active' : ''}
            onClick={() => setViewMode('month')}
          >
            Mese
          </button>
          <button
            className={viewMode === 'quarter' ? 'active' : ''}
            onClick={() => setViewMode('quarter')}
          >
            Trimestre
          </button>
          <button
            className={viewMode === 'year' ? 'active' : ''}
            onClick={() => setViewMode('year')}
          >
            Anno
          </button>
        </div>

        <div className="period-navigation">
          <button onClick={() => navigatePeriod(-1)}>← Precedente</button>
          <span className="current-period">
            {viewMode === 'week' && `Settimana ${dateRange.start.toLocaleDateString('it-IT')} - ${dateRange.end.toLocaleDateString('it-IT')}`}
            {viewMode === 'month' && `${dateRange.start.toLocaleDateString('it-IT', { month: 'long', year: 'numeric' })}`}
            {viewMode === 'quarter' && `Q${Math.floor(dateRange.start.getMonth() / 3) + 1} ${dateRange.start.getFullYear()}`}
            {viewMode === 'year' && `Anno ${dateRange.start.getFullYear()}`}
          </span>
          <button onClick={() => navigatePeriod(1)}>Successivo →</button>
          <button onClick={() => setCurrentDate(new Date())} className="btn-today">
            Oggi
          </button>
        </div>
      </div>

      {/* Gantt Chart */}
      <div className="gantt-container">
        <div className="gantt-chart">
          {/* Timeline Header */}
          <div className="gantt-timeline-header">
            <div className="gantt-row-header">Veicolo</div>
            <div className="gantt-timeline">
              {dateHeaders.map((date, index) => (
                <div
                  key={index}
                  className={`timeline-cell ${date.toDateString() === new Date().toDateString() ? 'today' : ''}`}
                  title={date.toLocaleDateString('it-IT')}
                >
                  {viewMode === 'week' && (
                    <div className="timeline-day">
                      <div className="day-name">{date.toLocaleDateString('it-IT', { weekday: 'short' })}</div>
                      <div className="day-number">{date.getDate()}</div>
                    </div>
                  )}
                  {viewMode === 'month' && (
                    <div className="timeline-day-compact">{date.getDate()}</div>
                  )}
                  {(viewMode === 'quarter' || viewMode === 'year') && index % 7 === 0 && (
                    <div className="timeline-week">{date.getDate()}/{date.getMonth() + 1}</div>
                  )}
                </div>
              ))}
            </div>
          </div>

          {/* Vehicle Rows */}
          {vehicles.map(vehicle => {
            const vehicleAssignments = assignments.filter(a => a.vehicleId === vehicle.id);

            return (
              <div key={vehicle.id} className="gantt-row">
                <div className="gantt-row-header">
                  <div className="vehicle-label">
                    <div className="vehicle-plate-label">{vehicle.licensePlate}</div>
                    <div className="vehicle-model-label">
                      {vehicle.brand} {vehicle.model}
                    </div>
                  </div>
                </div>
                <div className="gantt-timeline">
                  {/* Grid background */}
                  {dateHeaders.map((date, index) => (
                    <div
                      key={index}
                      className={`timeline-cell ${date.toDateString() === new Date().toDateString() ? 'today' : ''}`}
                    />
                  ))}

                  {/* Assignment bars */}
                  {vehicleAssignments.map((assignment, index) => {
                    const position = getBarPosition(assignment);
                    if (!position) return null;

                    return (
                      <div
                        key={index}
                        className="assignment-bar"
                        style={position}
                        title={`${assignment.assignedToUserName || 'N/A'}\n${new Date(assignment.assignedFrom).toLocaleDateString('it-IT')} - ${assignment.assignedTo ? new Date(assignment.assignedTo).toLocaleDateString('it-IT') : 'In corso'}`}
                      >
                        <div className="assignment-label">
                          <span className="user-name">{assignment.assignedToUserName}</span>
                          {assignment.notes && <span className="assignment-note">({assignment.notes})</span>}
                        </div>
                      </div>
                    );
                  })}
                </div>
              </div>
            );
          })}
        </div>
      </div>

      {/* Legend */}
      <div className="gantt-legend">
        <h4>Legenda:</h4>
        <div className="legend-items">
          <div className="legend-item">
            <div className="legend-color assignment-active"></div>
            <span>Assegnazione Attiva</span>
          </div>
          <div className="legend-item">
            <div className="legend-color today-marker"></div>
            <span>Oggi</span>
          </div>
        </div>
      </div>
    </div>
  );
}

export default VehiclesGantt;
