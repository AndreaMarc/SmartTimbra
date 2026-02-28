import React from 'react';
import {
  OVERTIME_STATUS, OVERTIME_STATUS_LABELS,
  WORKLOAD_STATUS, WORKLOAD_STATUS_LABELS,
  ALERT_SEVERITY, ALERT_SEVERITY_LABELS,
  ALERT_STATUS, ALERT_STATUS_LABELS
} from '../../constants';
import './StatusBadge.css';

/**
 * Reusable Status Badge Component
 *
 * @param {string} status - Status value
 * @param {string} type - Badge type ('overtime', 'workload', 'alert-severity', 'alert-status', 'custom')
 * @param {string} label - Custom label (optional, overrides default)
 * @param {string} color - Color for custom badges ('red', 'yellow', 'green', 'blue', 'gray')
 * @param {string} className - Additional CSS classes
 */
const StatusBadge = ({ status, type = 'custom', label, color, className = '' }) => {
  const getLabel = () => {
    if (label) return label;

    switch (type) {
      case 'overtime':
        return OVERTIME_STATUS_LABELS[status] || status;
      case 'workload':
        return WORKLOAD_STATUS_LABELS[status] || status;
      case 'alert-severity':
        return ALERT_SEVERITY_LABELS[status] || status;
      case 'alert-status':
        return ALERT_STATUS_LABELS[status] || status;
      default:
        return status;
    }
  };

  const getColorClasses = () => {
    if (!color) return '';

    const colorMap = {
      red: 'bg-red-100 text-red-800',
      yellow: 'bg-yellow-100 text-yellow-800',
      green: 'bg-green-100 text-green-800',
      blue: 'bg-blue-100 text-blue-800',
      gray: 'bg-gray-100 text-gray-800'
    };

    return colorMap[color] || '';
  };

  const getCssClass = () => {
    if (color) {
      // Use Tailwind classes for custom colors
      return `inline-block px-3 py-1 rounded-full text-xs font-semibold ${getColorClasses()} ${className}`.trim();
    }

    // Use CSS classes for predefined types
    const baseClass = 'status-badge';
    const typeClass = type !== 'custom' ? `${type}-` : '';
    const statusClass = status ? status.toLowerCase() : '';
    return `${baseClass} ${typeClass}${statusClass} ${className}`.trim();
  };

  return (
    <span className={getCssClass()}>
      {getLabel()}
    </span>
  );
};

export default StatusBadge;
