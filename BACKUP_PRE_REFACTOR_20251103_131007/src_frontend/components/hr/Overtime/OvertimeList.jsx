import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import './OvertimeList.css';

function OvertimeList() {
  const navigate = useNavigate();
  const [overtimes, setOvertimes] = useState([]);
  const [filteredOvertimes, setFilteredOvertimes] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [employees, setEmployees] = useState([]);

  // Filters
  const [filters, setFilters] = useState({
    search: '',
    employeeId: '',
    status: '',
    type: '',
    month: '',
    year: new Date().getFullYear().toString()
  });

  useEffect(() => {
    loadData();
  }, []);

  useEffect(() => {
    applyFilters();
  }, [overtimes, filters]);

  const loadData = async () => {
    try {
      setLoading(true);
      setError('');

      const [overtimesData, employeesData] = await Promise.all([
        hrApi.overtime.getAll(),
        hrApi.employees.getAll()
      ]);

      setOvertimes(overtimesData);
      setEmployees(employeesData);
    } catch (err) {
      console.error('Error loading overtime data:', err);
      setError('Errore nel caricamento degli straordinari');
    } finally {
      setLoading(false);
    }
  };

  const applyFilters = () => {
    let filtered = [...overtimes];

    // Search filter (employee name or notes)
    if (filters.search) {
      const searchLower = filters.search.toLowerCase();
      filtered = filtered.filter(o =>
        (o.employeeName && o.employeeName.toLowerCase().includes(searchLower)) ||
        (o.notes && o.notes.toLowerCase().includes(searchLower))
      );
    }

    // Employee filter
    if (filters.employeeId) {
      filtered = filtered.filter(o => o.employeeId === parseInt(filters.employeeId));
    }

    // Status filter
    if (filters.status) {
      filtered = filtered.filter(o => o.status === filters.status);
    }

    // Type filter
    if (filters.type) {
      filtered = filtered.filter(o => o.overtimeType === filters.type);
    }

    // Month filter
    if (filters.month) {
      filtered = filtered.filter(o => {
        const overtimeDate = new Date(o.overtimeDate);
        return overtimeDate.getMonth() + 1 === parseInt(filters.month);
      });
    }

    // Year filter
    if (filters.year) {
      filtered = filtered.filter(o => {
        const overtimeDate = new Date(o.overtimeDate);
        return overtimeDate.getFullYear() === parseInt(filters.year);
      });
    }

    // Sort by date (most recent first)
    filtered.sort((a, b) => new Date(b.overtimeDate) - new Date(a.overtimeDate));

    setFilteredOvertimes(filtered);
  };

  const handleFilterChange = (field, value) => {
    setFilters(prev => ({ ...prev, [field]: value }));
  };

  const clearFilters = () => {
    setFilters({
      search: '',
      employeeId: '',
      status: '',
      type: '',
      month: '',
      year: new Date().getFullYear().toString()
    });
  };

  const getStatusBadge = (status) => {
    const statusMap = {
      'Pending': { label: 'In Attesa', className: 'status-pending' },
      'Approved': { label: 'Approvato', className: 'status-approved' },
      'Rejected': { label: 'Rifiutato', className: 'status-rejected' }
    };
    const statusInfo = statusMap[status] || { label: status, className: '' };
    return <span className={`status-badge ${statusInfo.className}`}>{statusInfo.label}</span>;
  };

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString('it-IT', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    });
  };

  const formatDateTime = (dateString) => {
    if (!dateString) return '-';
    return new Date(dateString).toLocaleString('it-IT', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const calculateTotalHours = () => {
    return filteredOvertimes
      .filter(o => o.status === 'Approved')
      .reduce((sum, o) => sum + o.hours, 0)
      .toFixed(1);
  };

  if (loading) {
    return (
      <div className="overtime-list">
        <div className="loading">Caricamento straordinari...</div>
      </div>
    );
  }

  return (
    <div className="overtime-list">
      <div className="list-header">
        <div className="header-content">
          <h1>Tutti gli Straordinari</h1>
          <p>Gestisci e monitora le ore straordinarie del personale</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr/overtime')}>
          ← Torna alla Dashboard
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Filters */}
      <div className="filters-section">
        <div className="filters-grid">
          <div className="filter-group">
            <label>Ricerca</label>
            <input
              type="text"
              placeholder="Cerca per dipendente o note..."
              value={filters.search}
              onChange={(e) => handleFilterChange('search', e.target.value)}
            />
          </div>

          <div className="filter-group">
            <label>Dipendente</label>
            <select
              value={filters.employeeId}
              onChange={(e) => handleFilterChange('employeeId', e.target.value)}
            >
              <option value="">Tutti i dipendenti</option>
              {employees.map(emp => (
                <option key={emp.id} value={emp.id}>
                  {emp.firstName} {emp.lastName}
                </option>
              ))}
            </select>
          </div>

          <div className="filter-group">
            <label>Stato</label>
            <select
              value={filters.status}
              onChange={(e) => handleFilterChange('status', e.target.value)}
            >
              <option value="">Tutti gli stati</option>
              <option value="Pending">In Attesa</option>
              <option value="Approved">Approvato</option>
              <option value="Rejected">Rifiutato</option>
            </select>
          </div>

          <div className="filter-group">
            <label>Tipo</label>
            <select
              value={filters.type}
              onChange={(e) => handleFilterChange('type', e.target.value)}
            >
              <option value="">Tutti i tipi</option>
              <option value="Standard">Standard</option>
              <option value="Holiday">Festivo</option>
              <option value="Night">Notturno</option>
              <option value="Weekend">Weekend</option>
            </select>
          </div>

          <div className="filter-group">
            <label>Mese</label>
            <select
              value={filters.month}
              onChange={(e) => handleFilterChange('month', e.target.value)}
            >
              <option value="">Tutti i mesi</option>
              <option value="1">Gennaio</option>
              <option value="2">Febbraio</option>
              <option value="3">Marzo</option>
              <option value="4">Aprile</option>
              <option value="5">Maggio</option>
              <option value="6">Giugno</option>
              <option value="7">Luglio</option>
              <option value="8">Agosto</option>
              <option value="9">Settembre</option>
              <option value="10">Ottobre</option>
              <option value="11">Novembre</option>
              <option value="12">Dicembre</option>
            </select>
          </div>

          <div className="filter-group">
            <label>Anno</label>
            <select
              value={filters.year}
              onChange={(e) => handleFilterChange('year', e.target.value)}
            >
              <option value="">Tutti gli anni</option>
              <option value="2024">2024</option>
              <option value="2025">2025</option>
              <option value="2026">2026</option>
            </select>
          </div>
        </div>

        <div className="filters-actions">
          <button className="btn-clear-filters" onClick={clearFilters}>
            Pulisci Filtri
          </button>
          <div className="results-info">
            {filteredOvertimes.length} risultati | {calculateTotalHours()}h totali approvate
          </div>
        </div>
      </div>

      {/* Overtime Table */}
      {filteredOvertimes.length === 0 ? (
        <div className="no-data">
          <p>Nessuno straordinario trovato con i filtri selezionati</p>
        </div>
      ) : (
        <div className="table-container">
          <table className="overtime-table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Dipendente</th>
                <th>Data</th>
                <th>Ore</th>
                <th>Tipo</th>
                <th>Stato</th>
                <th>Moltiplicatore</th>
                <th>Approvato Da</th>
                <th>Data Approvazione</th>
                <th>Note</th>
              </tr>
            </thead>
            <tbody>
              {filteredOvertimes.map(overtime => (
                <tr key={overtime.id}>
                  <td className="id-cell">#{overtime.id}</td>
                  <td className="employee-name">
                    {overtime.employeeName || `ID: ${overtime.employeeId}`}
                  </td>
                  <td>{formatDate(overtime.overtimeDate)}</td>
                  <td className="hours">{overtime.hours}h</td>
                  <td>
                    <span className={`type-badge type-${overtime.overtimeType?.toLowerCase()}`}>
                      {overtime.overtimeType}
                    </span>
                  </td>
                  <td>{getStatusBadge(overtime.status)}</td>
                  <td className="multiplier">×{overtime.multiplier}</td>
                  <td className="approver">
                    {overtime.approvedByName || '-'}
                  </td>
                  <td className="approval-date">
                    {formatDateTime(overtime.approvalDate)}
                  </td>
                  <td className="notes">{overtime.notes || '-'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* Summary Footer */}
      {filteredOvertimes.length > 0 && (
        <div className="summary-footer">
          <div className="summary-item">
            <span className="summary-label">Totale Record:</span>
            <span className="summary-value">{filteredOvertimes.length}</span>
          </div>
          <div className="summary-item">
            <span className="summary-label">Ore Approvate:</span>
            <span className="summary-value">{calculateTotalHours()}h</span>
          </div>
          <div className="summary-item">
            <span className="summary-label">In Attesa:</span>
            <span className="summary-value">
              {filteredOvertimes.filter(o => o.status === 'Pending').length}
            </span>
          </div>
        </div>
      )}
    </div>
  );
}

export default OvertimeList;
