import React, { useMemo } from 'react';
import './AttendanceSummaryView.css';

function AttendanceSummaryView({ data, onDepartmentClick }) {
  // Group employees by department
  const departmentGroups = useMemo(() => {
    if (!data) return [];

    const allEmployees = [
      ...(data.presentEmployees || []),
      ...(data.absentEmployees || [])
    ];

    const groups = {};
    allEmployees.forEach(emp => {
      const deptName = emp.departmentName || 'Non Assegnato';
      if (!groups[deptName]) {
        groups[deptName] = {
          name: deptName,
          departmentId: emp.departmentId,
          total: 0,
          present: 0,
          absent: 0,
          employees: []
        };
      }
      groups[deptName].total++;
      groups[deptName].employees.push(emp);
      if (emp.isPresent) {
        groups[deptName].present++;
      } else {
        groups[deptName].absent++;
      }
    });

    return Object.values(groups);
  }, [data]);

  if (!data) {
    return <div className="attendance-summary-view">Caricamento...</div>;
  }

  return (
    <div className="attendance-summary-view">
      <h2>Riepilogo per Dipartimento</h2>

      <div className="department-cards-grid">
        {departmentGroups.map(dept => {
          const presencePercent = ((dept.present / dept.total) * 100).toFixed(0);
          const isGood = presencePercent >= 80;

          return (
            <div
              key={dept.name}
              className={`department-card ${isGood ? 'good' : 'low'}`}
              onClick={() => onDepartmentClick(dept)}
            >
              <div className="card-header">
                <h3>{dept.name}</h3>
                <span className="card-badge">
                  {dept.present}/{dept.total}
                </span>
              </div>

              <div className="card-body">
                <div className="presence-bar">
                  <div
                    className="presence-fill"
                    style={{
                      width: `${presencePercent}%`,
                      backgroundColor: isGood ? '#10b981' : '#f59e0b'
                    }}
                  />
                </div>

                <div className="card-stats">
                  <div className="stat present">
                    <span className="stat-icon">🟢</span>
                    <span className="stat-value">{dept.present}</span>
                    <span className="stat-label">Presenti</span>
                  </div>

                  <div className="stat absent">
                    <span className="stat-icon">🔴</span>
                    <span className="stat-value">{dept.absent}</span>
                    <span className="stat-label">Assenti</span>
                  </div>

                  <div className="stat percentage">
                    <span className="stat-value">{presencePercent}%</span>
                    <span className="stat-label">Presenza</span>
                  </div>
                </div>
              </div>

              <div className="card-footer">
                <span>Clicca per dettagli →</span>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}

export default AttendanceSummaryView;
