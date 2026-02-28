import React, { useState, useEffect } from 'react';
import { timeEntriesService } from '../../services/timeentries';
import { formatDateTime, formatDate } from '../../utils/dateHelpers';
import './Admin.css';

const TimeEntriesView = () => {
  const [entries, setEntries] = useState([]);
  const [loading, setLoading] = useState(true);
  const [filters, setFilters] = useState({
    startDate: '',
    endDate: '',
    searchTerm: '',
  });

  useEffect(() => {
    loadEntries();
  }, []);

  const loadEntries = async () => {
    try {
      setLoading(true);
      const data = await timeEntriesService.getAllTimeEntries(
        filters.startDate || undefined,
        filters.endDate || undefined
      );
      setEntries(data);
    } catch (error) {
      console.error('Errore nel caricamento delle timbrature:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleFilterChange = (field, value) => {
    setFilters({ ...filters, [field]: value });
  };

  const handleApplyFilters = () => {
    loadEntries();
  };

  const handleClearFilters = () => {
    setFilters({ startDate: '', endDate: '', searchTerm: '' });
    setTimeout(loadEntries, 100);
  };

  const filteredEntries = entries.filter((entry) => {
    if (filters.searchTerm) {
      const search = filters.searchTerm.toLowerCase();
      return (
        entry.userFullName.toLowerCase().includes(search) ||
        entry.badgeCode.toLowerCase().includes(search)
      );
    }
    return true;
  });

  const exportToCSV = () => {
    const headers = [
      'Data/Ora',
      'Dipendente',
      'Tipo',
      'Badge Type',
      'Badge Code',
    ];
    const rows = filteredEntries.map((e) => [
      formatDateTime(e.timestamp),
      e.userFullName,
      e.entryType === 'Entry' ? 'Entrata' : 'Uscita',
      e.badgeType,
      e.badgeCode,
    ]);

    const csvContent =
      headers.join(',') + '\n' + rows.map((r) => r.join(',')).join('\n');

    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = `timbrature_${formatDate(new Date())}.csv`;
    link.click();
  };

  if (loading) {
    return <div className="loading">Caricamento...</div>;
  }

  return (
    <div className="timeentries-view">
      <div className="page-header">
        <h1>⏰ Storico Timbrature</h1>
        <button className="btn btn-primary" onClick={exportToCSV}>
          📥 Esporta CSV
        </button>
      </div>

      <div className="filters-panel">
        <div className="filter-group">
          <label>Data Inizio</label>
          <input
            type="date"
            value={filters.startDate}
            onChange={(e) => handleFilterChange('startDate', e.target.value)}
          />
        </div>

        <div className="filter-group">
          <label>Data Fine</label>
          <input
            type="date"
            value={filters.endDate}
            onChange={(e) => handleFilterChange('endDate', e.target.value)}
          />
        </div>

        <div className="filter-group">
          <label>Cerca Dipendente/Badge</label>
          <input
            type="text"
            value={filters.searchTerm}
            onChange={(e) => handleFilterChange('searchTerm', e.target.value)}
            placeholder="Nome o badge code..."
          />
        </div>

        <div className="filter-actions">
          <button className="btn btn-primary" onClick={handleApplyFilters}>
            Applica Filtri
          </button>
          <button className="btn btn-secondary" onClick={handleClearFilters}>
            Reset
          </button>
        </div>
      </div>

      <div className="stats-summary">
        <div className="stat-card">
          <div className="stat-value">{filteredEntries.length}</div>
          <div className="stat-label">Totale Timbrature</div>
        </div>
        <div className="stat-card">
          <div className="stat-value">
            {filteredEntries.filter((e) => e.entryType === 'Entry').length}
          </div>
          <div className="stat-label">Entrate</div>
        </div>
        <div className="stat-card">
          <div className="stat-value">
            {filteredEntries.filter((e) => e.entryType === 'Exit').length}
          </div>
          <div className="stat-label">Uscite</div>
        </div>
        <div className="stat-card">
          <div className="stat-value">
            {new Set(filteredEntries.map((e) => e.userId)).size}
          </div>
          <div className="stat-label">Dipendenti</div>
        </div>
      </div>

      <div className="table-container">
        <table className="data-table">
          <thead>
            <tr>
              <th>Data/Ora</th>
              <th>Dipendente</th>
              <th>Tipo</th>
              <th>Badge Type</th>
              <th>Badge Code</th>
              <th>Dispositivo</th>
            </tr>
          </thead>
          <tbody>
            {filteredEntries.map((entry) => (
              <tr key={entry.id}>
                <td>{formatDateTime(entry.timestamp)}</td>
                <td>{entry.userFullName}</td>
                <td>
                  <span
                    className={`badge ${entry.entryType === 'Entry' ? 'badge-success' : 'badge-danger'}`}
                  >
                    {entry.entryType === 'Entry' ? '🟢 Entrata' : '🔴 Uscita'}
                  </span>
                </td>
                <td>
                  <span className="badge badge-info">{entry.badgeType}</span>
                </td>
                <td>
                  <code className="badge-code">{entry.badgeCode}</code>
                </td>
                <td className="device-info">{entry.deviceInfo || '-'}</td>
              </tr>
            ))}
          </tbody>
        </table>

        {filteredEntries.length === 0 && (
          <div className="empty-state">
            <p>Nessuna timbratura trovata</p>
          </div>
        )}
      </div>
    </div>
  );
};

export default TimeEntriesView;
