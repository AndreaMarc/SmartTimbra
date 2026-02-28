import React, { memo, useMemo } from 'react';
import './AttendanceStats.css';

/**
 * Attendance Statistics Component
 * Displays key metrics in card format
 *
 * @param {Object} data - Dashboard data from API
 */
const AttendanceStats = memo(function AttendanceStats({ data }) {
  const stats = useMemo(() => {
    if (!data) return null;

    const {
      totalEmployees,
      presentCount,
      absentCount,
      offDutyCount = 0,
      expectedPresentCount = totalEmployees
    } = data;

    // Calculate percentage based on expected present (not total employees)
    const presencePercentage = expectedPresentCount > 0
      ? ((presentCount / expectedPresentCount) * 100).toFixed(1)
      : 0;

    // Determine status color based on presence percentage
    let statusColor = 'poor';
    if (presencePercentage >= 90) statusColor = 'excellent';
    else if (presencePercentage >= 75) statusColor = 'good';
    else if (presencePercentage >= 50) statusColor = 'fair';

    return {
      totalEmployees,
      presentCount,
      absentCount,
      offDutyCount,
      expectedPresentCount,
      presencePercentage,
      statusColor
    };
  }, [data]);

  if (!stats) {
    return (
      <div className="attendance-stats">
        <div className="stats-loading">Caricamento statistiche...</div>
      </div>
    );
  }

  return (
    <div className="attendance-stats">
      <div className="stats-grid">
        {/* Total Employees */}
        <div className="stat-card total">
          <div className="stat-icon">👥</div>
          <div className="stat-content">
            <div className="stat-value">{stats.totalEmployees}</div>
            <div className="stat-label">Totale Dipendenti</div>
          </div>
        </div>

        {/* Expected Present */}
        <div className="stat-card expected">
          <div className="stat-icon">📅</div>
          <div className="stat-content">
            <div className="stat-value">{stats.expectedPresentCount}</div>
            <div className="stat-label">Attesi in Servizio</div>
          </div>
        </div>

        {/* Present */}
        <div className="stat-card present">
          <div className="stat-icon">🟢</div>
          <div className="stat-content">
            <div className="stat-value">{stats.presentCount}</div>
            <div className="stat-label">Presenti</div>
          </div>
        </div>

        {/* Absent */}
        <div className="stat-card absent">
          <div className="stat-icon">🔴</div>
          <div className="stat-content">
            <div className="stat-value">{stats.absentCount}</div>
            <div className="stat-label">Assenti</div>
          </div>
        </div>

        {/* Off Duty */}
        {stats.offDutyCount > 0 && (
          <div className="stat-card off-duty">
            <div className="stat-icon">🟡</div>
            <div className="stat-content">
              <div className="stat-value">{stats.offDutyCount}</div>
              <div className="stat-label">Fuori Turno</div>
            </div>
          </div>
        )}

        {/* Presence Percentage */}
        <div className={`stat-card percentage ${stats.statusColor}`}>
          <div className="stat-icon">📊</div>
          <div className="stat-content">
            <div className="stat-value">{stats.presencePercentage}%</div>
            <div className="stat-label">Tasso Presenza</div>
            <div className="stat-sublabel">
              ({stats.presentCount}/{stats.expectedPresentCount})
            </div>
          </div>
        </div>
      </div>
    </div>
  );
});

export default AttendanceStats;
