import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import './OvertimeSummary.css';

function OvertimeSummary() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [selectedMonth, setSelectedMonth] = useState(new Date().getMonth() + 1);
  const [selectedYear, setSelectedYear] = useState(new Date().getFullYear());
  const [summaryData, setSummaryData] = useState(null);
  const [employeeSummaries, setEmployeeSummaries] = useState([]);

  useEffect(() => {
    loadSummaryData();
  }, [selectedMonth, selectedYear]);

  const loadSummaryData = async () => {
    try {
      setLoading(true);
      setError('');

      const [overtimes, employees] = await Promise.all([
        hrApi.overtime.getAll(),
        hrApi.employees.getAll()
      ]);

      // Filter by selected period
      const filteredOvertimes = overtimes.filter(o => {
        const overtimeDate = new Date(o.overtimeDate);
        return overtimeDate.getMonth() + 1 === selectedMonth &&
               overtimeDate.getFullYear() === selectedYear;
      });

      // Calculate overall statistics
      const approved = filteredOvertimes.filter(o => o.status === 'Approved');
      const pending = filteredOvertimes.filter(o => o.status === 'Pending');
      const rejected = filteredOvertimes.filter(o => o.status === 'Rejected');

      const totalHours = approved.reduce((sum, o) => sum + o.hours, 0);
      const totalPaidHours = approved.reduce((sum, o) => sum + (o.hours * o.multiplier), 0);

      // Group by type
      const byType = {
        Standard: approved.filter(o => o.overtimeType === 'Standard'),
        Holiday: approved.filter(o => o.overtimeType === 'Holiday'),
        Night: approved.filter(o => o.overtimeType === 'Night'),
        Weekend: approved.filter(o => o.overtimeType === 'Weekend')
      };

      const typeStats = Object.keys(byType).map(type => ({
        type,
        count: byType[type].length,
        hours: byType[type].reduce((sum, o) => sum + o.hours, 0),
        paidHours: byType[type].reduce((sum, o) => sum + (o.hours * o.multiplier), 0)
      }));

      // Employee summaries
      const empSummaries = employees.map(emp => {
        const empOvertimes = filteredOvertimes.filter(o => o.employeeId === emp.id);
        const empApproved = empOvertimes.filter(o => o.status === 'Approved');

        return {
          employeeId: emp.id,
          employeeName: `${emp.firstName} ${emp.lastName}`,
          department: emp.department,
          totalRecords: empOvertimes.length,
          approved: empApproved.length,
          pending: empOvertimes.filter(o => o.status === 'Pending').length,
          rejected: empOvertimes.filter(o => o.status === 'Rejected').length,
          totalHours: empApproved.reduce((sum, o) => sum + o.hours, 0),
          totalPaidHours: empApproved.reduce((sum, o) => sum + (o.hours * o.multiplier), 0)
        };
      }).filter(emp => emp.totalRecords > 0)
        .sort((a, b) => b.totalPaidHours - a.totalPaidHours);

      setSummaryData({
        total: filteredOvertimes.length,
        approved: approved.length,
        pending: pending.length,
        rejected: rejected.length,
        totalHours: totalHours.toFixed(1),
        totalPaidHours: totalPaidHours.toFixed(1),
        averageMultiplier: approved.length > 0
          ? (totalPaidHours / totalHours).toFixed(2)
          : 0,
        typeStats
      });

      setEmployeeSummaries(empSummaries);

    } catch (err) {
      console.error('Error loading summary data:', err);
      setError('Errore nel caricamento del riepilogo');
    } finally {
      setLoading(false);
    }
  };

  const getMonthName = (month) => {
    const months = [
      'Gennaio', 'Febbraio', 'Marzo', 'Aprile', 'Maggio', 'Giugno',
      'Luglio', 'Agosto', 'Settembre', 'Ottobre', 'Novembre', 'Dicembre'
    ];
    return months[month - 1];
  };

  if (loading) {
    return (
      <div className="overtime-summary">
        <div className="loading">Caricamento riepilogo...</div>
      </div>
    );
  }

  return (
    <div className="overtime-summary">
      <div className="summary-header">
        <div className="header-content">
          <h1>Riepilogo Straordinari</h1>
          <p>Visualizza statistiche e report mensili</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr/overtime')}>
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

      {summaryData && (
        <>
          {/* Overall Stats */}
          <div className="overall-stats">
            <h2>Statistiche Generali - {getMonthName(selectedMonth)} {selectedYear}</h2>
            <div className="stats-grid">
              <div className="stat-card total">
                <div className="stat-icon">📊</div>
                <div className="stat-info">
                  <div className="stat-value">{summaryData.total}</div>
                  <div className="stat-label">Totale Record</div>
                </div>
              </div>

              <div className="stat-card approved">
                <div className="stat-icon">✓</div>
                <div className="stat-info">
                  <div className="stat-value">{summaryData.approved}</div>
                  <div className="stat-label">Approvati</div>
                </div>
              </div>

              <div className="stat-card pending">
                <div className="stat-icon">⏳</div>
                <div className="stat-info">
                  <div className="stat-value">{summaryData.pending}</div>
                  <div className="stat-label">In Attesa</div>
                </div>
              </div>

              <div className="stat-card rejected">
                <div className="stat-icon">✗</div>
                <div className="stat-info">
                  <div className="stat-value">{summaryData.rejected}</div>
                  <div className="stat-label">Rifiutati</div>
                </div>
              </div>

              <div className="stat-card hours">
                <div className="stat-icon">⏰</div>
                <div className="stat-info">
                  <div className="stat-value">{summaryData.totalHours}h</div>
                  <div className="stat-label">Ore Lavorate</div>
                </div>
              </div>

              <div className="stat-card paid">
                <div className="stat-icon">💰</div>
                <div className="stat-info">
                  <div className="stat-value">{summaryData.totalPaidHours}h</div>
                  <div className="stat-label">Ore Pagate</div>
                </div>
              </div>

              <div className="stat-card multiplier">
                <div className="stat-icon">×</div>
                <div className="stat-info">
                  <div className="stat-value">×{summaryData.averageMultiplier}</div>
                  <div className="stat-label">Moltiplicatore Medio</div>
                </div>
              </div>

              <div className="stat-card cost">
                <div className="stat-icon">💵</div>
                <div className="stat-info">
                  <div className="stat-value">
                    +{((summaryData.totalPaidHours - summaryData.totalHours)).toFixed(1)}h
                  </div>
                  <div className="stat-label">Costo Extra</div>
                </div>
              </div>
            </div>
          </div>

          {/* By Type */}
          <div className="type-breakdown">
            <h2>Ripartizione per Tipo</h2>
            <div className="type-cards">
              {summaryData.typeStats.map(stat => (
                <div key={stat.type} className={`type-card type-${stat.type.toLowerCase()}`}>
                  <div className="type-header">
                    <h3>{stat.type}</h3>
                    <span className="type-count">{stat.count} record</span>
                  </div>
                  <div className="type-stats">
                    <div className="type-stat">
                      <span className="type-stat-label">Ore Lavorate:</span>
                      <span className="type-stat-value">{stat.hours.toFixed(1)}h</span>
                    </div>
                    <div className="type-stat">
                      <span className="type-stat-label">Ore Pagate:</span>
                      <span className="type-stat-value highlight">{stat.paidHours.toFixed(1)}h</span>
                    </div>
                    <div className="type-stat">
                      <span className="type-stat-label">Moltiplicatore:</span>
                      <span className="type-stat-value">
                        ×{stat.hours > 0 ? (stat.paidHours / stat.hours).toFixed(2) : 0}
                      </span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          {/* Employee Summaries */}
          <div className="employee-summaries">
            <h2>Riepilogo per Dipendente</h2>
            {employeeSummaries.length === 0 ? (
              <div className="no-data">Nessuno straordinario nel periodo selezionato</div>
            ) : (
              <div className="employee-table-container">
                <table className="employee-table">
                  <thead>
                    <tr>
                      <th>Dipendente</th>
                      <th>Dipartimento</th>
                      <th>Totale</th>
                      <th>Approvati</th>
                      <th>In Attesa</th>
                      <th>Rifiutati</th>
                      <th>Ore Lavorate</th>
                      <th>Ore Pagate</th>
                      <th>Extra</th>
                    </tr>
                  </thead>
                  <tbody>
                    {employeeSummaries.map(emp => (
                      <tr key={emp.employeeId}>
                        <td className="employee-name">{emp.employeeName}</td>
                        <td>{emp.department || '-'}</td>
                        <td className="text-center">{emp.totalRecords}</td>
                        <td className="text-center approved-text">{emp.approved}</td>
                        <td className="text-center pending-text">{emp.pending}</td>
                        <td className="text-center rejected-text">{emp.rejected}</td>
                        <td className="hours-cell">{emp.totalHours.toFixed(1)}h</td>
                        <td className="paid-hours-cell">{emp.totalPaidHours.toFixed(1)}h</td>
                        <td className="extra-cell">
                          +{(emp.totalPaidHours - emp.totalHours).toFixed(1)}h
                        </td>
                      </tr>
                    ))}
                  </tbody>
                  <tfoot>
                    <tr className="total-row">
                      <td colSpan="2"><strong>TOTALE</strong></td>
                      <td className="text-center">
                        <strong>{employeeSummaries.reduce((sum, e) => sum + e.totalRecords, 0)}</strong>
                      </td>
                      <td className="text-center">
                        <strong>{employeeSummaries.reduce((sum, e) => sum + e.approved, 0)}</strong>
                      </td>
                      <td className="text-center">
                        <strong>{employeeSummaries.reduce((sum, e) => sum + e.pending, 0)}</strong>
                      </td>
                      <td className="text-center">
                        <strong>{employeeSummaries.reduce((sum, e) => sum + e.rejected, 0)}</strong>
                      </td>
                      <td className="hours-cell">
                        <strong>
                          {employeeSummaries.reduce((sum, e) => sum + e.totalHours, 0).toFixed(1)}h
                        </strong>
                      </td>
                      <td className="paid-hours-cell">
                        <strong>
                          {employeeSummaries.reduce((sum, e) => sum + e.totalPaidHours, 0).toFixed(1)}h
                        </strong>
                      </td>
                      <td className="extra-cell">
                        <strong>
                          +{employeeSummaries.reduce((sum, e) =>
                            sum + (e.totalPaidHours - e.totalHours), 0
                          ).toFixed(1)}h
                        </strong>
                      </td>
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

export default OvertimeSummary;
