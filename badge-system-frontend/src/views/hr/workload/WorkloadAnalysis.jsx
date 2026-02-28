import React, { useState, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import { useApiData } from '../../../hooks';
import { WORKLOAD_STATUS } from '../../../constants';
import { getWorkloadColor } from '../../../constants/colors';
import { getMonthName } from '../../../utils';
import StatusBadge from '../../../components/ui/StatusBadge';
import './WorkloadAnalysis.css';

function WorkloadAnalysis() {
  const navigate = useNavigate();
  const [selectedMonth, setSelectedMonth] = useState(new Date().getMonth() + 1);
  const [selectedYear, setSelectedYear] = useState(new Date().getFullYear());
  const [sortConfig, setSortConfig] = useState({ key: 'workloadPercentage', direction: 'desc' });

  // ✅ Refactored: useApiData hook with dependencies on month/year
  const { data: analysis, loading, error } = useApiData(
    () => hrApi.workload.getMonthlyAnalysis(selectedMonth, selectedYear),
    [selectedMonth, selectedYear],
    { errorMessage: 'Errore nel caricamento dell\'analisi' }
  );

  // ✅ Refactored: useMemo for sorted employee workloads
  const employeeWorkloads = useMemo(() => {
    if (!analysis || !analysis.employeeWorkloads) return [];

    const workloads = [...analysis.employeeWorkloads];

    // Sort based on sortConfig
    workloads.sort((a, b) => {
      const { key, direction } = sortConfig;
      if (a[key] < b[key]) return direction === 'asc' ? -1 : 1;
      if (a[key] > b[key]) return direction === 'asc' ? 1 : -1;
      return 0;
    });

    return workloads;
  }, [analysis, sortConfig]);

  const handleSort = (key) => {
    let direction = 'asc';
    if (sortConfig.key === key && sortConfig.direction === 'asc') {
      direction = 'desc';
    }
    setSortConfig({ key, direction });
  };

  // ✅ Refactored: Removed getMonthName - using utility function
  // ✅ Refactored: Removed getWorkloadBadge - using StatusBadge component
  // ✅ Refactored: Removed getWorkloadBarColor - using getWorkloadColor utility

  const getSortIcon = (key) => {
    if (sortConfig.key !== key) return '↕️';
    return sortConfig.direction === 'asc' ? '↑' : '↓';
  };

  if (loading) {
    return (
      <div className="workload-analysis">
        <div className="loading">Caricamento analisi...</div>
      </div>
    );
  }

  return (
    <div className="workload-analysis">
      <div className="analysis-header">
        <div className="header-content">
          <h1>Analisi Dettagliata Carico di Lavoro</h1>
          <p>Visualizza statistiche complete per dipendente</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr/workload')}>
          ← Torna alla Dashboard
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Period Selector */}
      <div className="period-selector">
        <label>Seleziona Periodo:</label>
        <div className="period-inputs">
          <select
            value={selectedMonth}
            onChange={(e) => setSelectedMonth(parseInt(e.target.value))}
          >
            {Array.from({ length: 12 }, (_, i) => i + 1).map(month => (
              <option key={month} value={month}>
                {getMonthName(month)}
              </option>
            ))}
          </select>
          <select
            value={selectedYear}
            onChange={(e) => setSelectedYear(parseInt(e.target.value))}
          >
            <option value="2024">2024</option>
            <option value="2025">2025</option>
            <option value="2026">2026</option>
          </select>
        </div>
      </div>

      {analysis && (
        <>
          {/* Summary Stats */}
          <div className="summary-section">
            <h2>Riepilogo - {getMonthName(selectedMonth)} {selectedYear}</h2>
            <div className="summary-grid">
              <div className="summary-card">
                <div className="summary-label">Dipendenti Analizzati</div>
                <div className="summary-value">{employeeWorkloads.length}</div>
              </div>
              <div className="summary-card overworked">
                <div className="summary-label">Sovraccarichi</div>
                <div className="summary-value">
                  {employeeWorkloads.filter(e => e.workloadStatus === WORKLOAD_STATUS.OVERWORKED).length}
                </div>
              </div>
              <div className="summary-card balanced">
                <div className="summary-label">Bilanciati</div>
                <div className="summary-value">
                  {employeeWorkloads.filter(e => e.workloadStatus === WORKLOAD_STATUS.BALANCED).length}
                </div>
              </div>
              <div className="summary-card underworked">
                <div className="summary-label">Sottoutilizzati</div>
                <div className="summary-value">
                  {employeeWorkloads.filter(e => e.workloadStatus === WORKLOAD_STATUS.UNDERWORKED).length}
                </div>
              </div>
              <div className="summary-card average">
                <div className="summary-label">Carico Medio</div>
                <div className="summary-value">
                  {employeeWorkloads.length > 0
                    ? (employeeWorkloads.reduce((sum, e) => sum + e.workloadPercentage, 0) / employeeWorkloads.length).toFixed(1)
                    : 0}%
                </div>
              </div>
            </div>
          </div>

          {/* Detailed Table */}
          <div className="analysis-table-section">
            <h2>Dettaglio per Dipendente</h2>
            {employeeWorkloads.length === 0 ? (
              <div className="no-data">Nessun dato disponibile per il periodo selezionato</div>
            ) : (
              <div className="table-container">
                <table className="analysis-table">
                  <thead>
                    <tr>
                      <th onClick={() => handleSort('employeeName')}>
                        Dipendente {getSortIcon('employeeName')}
                      </th>
                      <th onClick={() => handleSort('department')}>
                        Dipartimento {getSortIcon('department')}
                      </th>
                      <th onClick={() => handleSort('expectedHours')}>
                        Ore Attese {getSortIcon('expectedHours')}
                      </th>
                      <th onClick={() => handleSort('actualHours')}>
                        Ore Effettive {getSortIcon('actualHours')}
                      </th>
                      <th onClick={() => handleSort('overtimeHours')}>
                        Straordinari {getSortIcon('overtimeHours')}
                      </th>
                      <th onClick={() => handleSort('totalHours')}>
                        Ore Totali {getSortIcon('totalHours')}
                      </th>
                      <th onClick={() => handleSort('workloadPercentage')}>
                        Carico % {getSortIcon('workloadPercentage')}
                      </th>
                      <th>Visualizzazione</th>
                      <th>Stato</th>
                    </tr>
                  </thead>
                  <tbody>
                    {employeeWorkloads.map(emp => (
                      <tr key={emp.employeeId}>
                        <td className="employee-name">{emp.employeeName}</td>
                        <td>{emp.department || '-'}</td>
                        <td className="hours">{emp.expectedHours.toFixed(1)}h</td>
                        <td className="hours">{emp.actualHours.toFixed(1)}h</td>
                        <td className="overtime">{emp.overtimeHours.toFixed(1)}h</td>
                        <td className="total-hours">{emp.totalHours.toFixed(1)}h</td>
                        <td className="percentage">{emp.workloadPercentage.toFixed(1)}%</td>
                        <td>
                          <div className="workload-bar-container">
                            <div
                              className="workload-bar"
                              style={{
                                width: `${Math.min(emp.workloadPercentage, 100)}%`,
                                backgroundColor: getWorkloadColor(emp.workloadPercentage)
                              }}
                            />
                          </div>
                        </td>
                        <td>
                          <StatusBadge status={emp.workloadStatus} type="workload" />
                        </td>
                      </tr>
                    ))}
                  </tbody>
                  <tfoot>
                    <tr className="total-row">
                      <td colSpan="2"><strong>TOTALE / MEDIA</strong></td>
                      <td className="hours">
                        <strong>
                          {employeeWorkloads.reduce((sum, e) => sum + e.expectedHours, 0).toFixed(1)}h
                        </strong>
                      </td>
                      <td className="hours">
                        <strong>
                          {employeeWorkloads.reduce((sum, e) => sum + e.actualHours, 0).toFixed(1)}h
                        </strong>
                      </td>
                      <td className="overtime">
                        <strong>
                          {employeeWorkloads.reduce((sum, e) => sum + e.overtimeHours, 0).toFixed(1)}h
                        </strong>
                      </td>
                      <td className="total-hours">
                        <strong>
                          {employeeWorkloads.reduce((sum, e) => sum + e.totalHours, 0).toFixed(1)}h
                        </strong>
                      </td>
                      <td className="percentage">
                        <strong>
                          {employeeWorkloads.length > 0
                            ? (employeeWorkloads.reduce((sum, e) => sum + e.workloadPercentage, 0) / employeeWorkloads.length).toFixed(1)
                            : 0}%
                        </strong>
                      </td>
                      <td colSpan="2"></td>
                    </tr>
                  </tfoot>
                </table>
              </div>
            )}
          </div>
        </>
      )}
    </div>
  );
}

export default WorkloadAnalysis;
