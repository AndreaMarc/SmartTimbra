import React, { memo, useMemo } from 'react';
import './EmployeeCard.css';

/**
 * Employee Card Component
 * Displays a single employee with presence status (green=present, red=absent)
 * Now includes schedule info and contact buttons
 *
 * @param {Object} employee - Employee data
 * @param {boolean} isPresent - Whether employee is present
 */
const EmployeeCard = memo(function EmployeeCard({ employee, isPresent }) {
  // Generate initials for avatar (memoized)
  const initials = useMemo(() => {
    const first = employee.firstName?.charAt(0) || '';
    const last = employee.lastName?.charAt(0) || '';
    return (first + last).toUpperCase();
  }, [employee.firstName, employee.lastName]);

  // Format entry time (memoized)
  const formattedTime = useMemo(() => {
    if (!isPresent || !employee.entryTime) return null;
    return new Date(employee.entryTime).toLocaleTimeString('it-IT', {
      hour: '2-digit',
      minute: '2-digit'
    });
  }, [isPresent, employee.entryTime]);

  // Format expected schedule time (memoized)
  const scheduleInfo = useMemo(() => {
    if (!employee.expectedStartTime || !employee.expectedEndTime) return null;

    // Convert TimeSpan strings (HH:mm:ss) to readable format
    const formatTimeSpan = (timeSpan) => {
      if (!timeSpan) return '';
      const parts = timeSpan.split(':');
      return `${parts[0]}:${parts[1]}`;
    };

    const start = formatTimeSpan(employee.expectedStartTime);
    const end = formatTimeSpan(employee.expectedEndTime);

    return start && end ? `${start} - ${end}` : null;
  }, [employee.expectedStartTime, employee.expectedEndTime]);

  // Determine status badge label and class
  const statusInfo = useMemo(() => {
    if (isPresent) {
      return { label: 'Presente', icon: '🟢', className: 'present' };
    } else if (!employee.isExpectedPresent) {
      return { label: 'Fuori Turno', icon: '🟡', className: 'off-duty' };
    } else {
      return { label: 'Assente', icon: '🔴', className: 'absent' };
    }
  }, [isPresent, employee.isExpectedPresent]);

  // Handle contact button clicks
  const handleCall = () => {
    if (employee.phoneNumber) {
      window.location.href = `tel:${employee.phoneNumber}`;
    }
  };

  const handleEmail = () => {
    if (employee.email) {
      window.location.href = `mailto:${employee.email}`;
    }
  };

  return (
    <div className={`employee-card ${isPresent ? 'present' : 'absent'}`}>
      <div className="employee-card-avatar">
        <div className="avatar-circle">
          {initials}
        </div>
        <span className={`status-dot ${isPresent ? 'present' : 'absent'}`} />
      </div>

      <div className="employee-card-info">
        <div className="employee-name">
          {employee.firstName} {employee.lastName}
        </div>
        <div className="employee-details">
          {employee.role && (
            <span className="employee-role">{employee.role}</span>
          )}
          {employee.departmentName && (
            <span className="employee-department">• {employee.departmentName}</span>
          )}
          {employee.primarySiteName && (
            <span className="employee-site">• {employee.primarySiteName}</span>
          )}
        </div>
      </div>

      <div className="employee-card-status">
        <div className={`status-badge ${statusInfo.className}`}>
          <span className="status-icon">{statusInfo.icon}</span>
          <span className="status-label">{statusInfo.label}</span>
        </div>
        {formattedTime && (
          <div className="entry-time">
            Entrato: {formattedTime}
          </div>
        )}
        {scheduleInfo && (
          <div className="schedule-info">
            Orario: {scheduleInfo}
          </div>
        )}

        {/* Contact Buttons */}
        <div className="contact-buttons">
          {employee.phoneNumber && (
            <button
              className="contact-btn call-btn"
              onClick={handleCall}
              title={`Chiama ${employee.phoneNumber}`}
              aria-label={`Chiama ${employee.firstName} ${employee.lastName}`}
            >
              📞
            </button>
          )}
          {employee.email && (
            <button
              className="contact-btn email-btn"
              onClick={handleEmail}
              title={`Email ${employee.email}`}
              aria-label={`Invia email a ${employee.firstName} ${employee.lastName}`}
            >
              ✉️
            </button>
          )}
        </div>
      </div>
    </div>
  );
});

export default EmployeeCard;
