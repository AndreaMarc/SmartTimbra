import React, { useState, useEffect } from 'react';
import { attendanceService } from '../../services/attendanceService';
import './AttendanceFilters.css';

function AttendanceFilters({ filters, viewMode, onFilterChange, onViewModeChange }) {
  const [departments, setDepartments] = useState([]);
  const [sites, setSites] = useState([]);

  useEffect(() => {
    const fetchFiltersData = async () => {
      const [depts, sitesData] = await Promise.all([
        attendanceService.getDepartments(),
        attendanceService.getSites()
      ]);
      setDepartments(depts);
      setSites(sitesData);
    };

    fetchFiltersData();
  }, []);

  return (
    <div className="attendance-filters">
      <div className="filters-left">
        <select
          value={filters.departmentId || ''}
          onChange={(e) => onFilterChange({ departmentId: e.target.value ? parseInt(e.target.value) : null })}
          className="filter-select"
        >
          <option value="">Tutti i Dipartimenti</option>
          {departments.map(dept => (
            <option key={dept.id} value={dept.id}>
              {dept.name}
            </option>
          ))}
        </select>

        <select
          value={filters.siteId || ''}
          onChange={(e) => onFilterChange({ siteId: e.target.value ? parseInt(e.target.value) : null })}
          className="filter-select"
        >
          <option value="">Tutte le Sedi</option>
          {sites.map(site => (
            <option key={site.id} value={site.id}>
              {site.name}
            </option>
          ))}
        </select>
      </div>

      <div className="filters-right">
        <div className="view-mode-toggle">
          <button
            className={`view-mode-btn ${viewMode === 'summary' ? 'active' : ''}`}
            onClick={() => onViewModeChange('summary')}
            title="Vista Riepilogativa"
          >
            📊 Riepilogo
          </button>
          <button
            className={`view-mode-btn ${viewMode === 'detail' ? 'active' : ''}`}
            onClick={() => onViewModeChange('detail')}
            title="Vista Dettaglio"
          >
            📋 Dettaglio
          </button>
          <button
            className={`view-mode-btn ${viewMode === 'map' ? 'active' : ''}`}
            onClick={() => onViewModeChange('map')}
            title="Vista Mappa"
          >
            🗺️ Mappa
          </button>
        </div>
      </div>
    </div>
  );
}

export default AttendanceFilters;
