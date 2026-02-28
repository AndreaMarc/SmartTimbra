import React from 'react';
import EmployeeCard from './EmployeeCard';
import './DepartmentDetailView.css';

function DepartmentDetailView({ department, onBack }) {
  if (!department) {
    return (
      <div className="department-detail-view">
        <div className="no-selection">
          <p>Seleziona un dipartimento dalla vista riepilogo</p>
        </div>
      </div>
    );
  }

  const presentEmployees = department.employees.filter(emp => emp.isPresent);
  const absentEmployees = department.employees.filter(emp => !emp.isPresent);
  const presencePercent = ((department.present / department.total) * 100).toFixed(1);

  return (
    <div className="department-detail-view">
      <div className="detail-header">
        <button className="back-button" onClick={onBack}>
          ← Torna al Riepilogo
        </button>

        <div className="department-info">
          <h2>{department.name}</h2>
          <div className="department-stats-inline">
            <span className="stat-badge present">
              🟢 {department.present} Presenti
            </span>
            <span className="stat-badge absent">
              🔴 {department.absent} Assenti
            </span>
            <span className="stat-badge total">
              📊 {presencePercent}% Presenza
            </span>
          </div>
        </div>
      </div>

      <div className="detail-content">
        {/* Present Employees Section */}
        {presentEmployees.length > 0 && (
          <div className="employee-section">
            <h3 className="section-title present">
              <span className="section-icon">🟢</span>
              Presenti ({presentEmployees.length})
            </h3>
            <div className="employee-grid">
              {presentEmployees.map(employee => (
                <EmployeeCard
                  key={employee.userId}
                  employee={employee}
                />
              ))}
            </div>
          </div>
        )}

        {/* Absent Employees Section */}
        {absentEmployees.length > 0 && (
          <div className="employee-section">
            <h3 className="section-title absent">
              <span className="section-icon">🔴</span>
              Assenti ({absentEmployees.length})
            </h3>
            <div className="employee-grid">
              {absentEmployees.map(employee => (
                <EmployeeCard
                  key={employee.userId}
                  employee={employee}
                />
              ))}
            </div>
          </div>
        )}

        {/* Empty State */}
        {department.employees.length === 0 && (
          <div className="empty-state">
            <p>Nessun dipendente in questo dipartimento</p>
          </div>
        )}
      </div>
    </div>
  );
}

export default DepartmentDetailView;
