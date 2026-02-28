// Application Status Constants
// NOTE: All status values MUST match backend constants exactly (PascalCase)

// ============ PPE Request Status ============
/**
 * PPE (Personal Protective Equipment) request status constants
 * Must match: BadgeSystem.API.Models.Enums.PPERequestStatus
 */
export const PPE_REQUEST_STATUS = {
  PENDING: 'Pending',
  APPROVED: 'Approved',
  REJECTED: 'Rejected',
  FULFILLED: 'Fulfilled',
  CANCELLED: 'Cancelled',
};

export const PPE_REQUEST_STATUS_LABELS = {
  [PPE_REQUEST_STATUS.PENDING]: 'In Attesa',
  [PPE_REQUEST_STATUS.APPROVED]: 'Approvato',
  [PPE_REQUEST_STATUS.REJECTED]: 'Rifiutato',
  [PPE_REQUEST_STATUS.FULFILLED]: 'Consegnato',
  [PPE_REQUEST_STATUS.CANCELLED]: 'Annullato',
};

// ============ Leave Request Status ============
/**
 * Leave request status constants
 * Must match: BadgeSystem.API.Models.Enums.LeaveRequestStatus
 */
export const LEAVE_REQUEST_STATUS = {
  PENDING: 'Pending',
  APPROVED: 'Approved',
  REJECTED: 'Rejected',
  CANCELLED: 'Cancelled',
};

export const LEAVE_REQUEST_STATUS_LABELS = {
  [LEAVE_REQUEST_STATUS.PENDING]: 'In Attesa',
  [LEAVE_REQUEST_STATUS.APPROVED]: 'Approvato',
  [LEAVE_REQUEST_STATUS.REJECTED]: 'Rifiutato',
  [LEAVE_REQUEST_STATUS.CANCELLED]: 'Annullato',
};

// ============ Overtime Status ============
export const OVERTIME_STATUS = {
  PENDING: 'Pending',
  APPROVED: 'Approved',
  REJECTED: 'Rejected',
};

export const OVERTIME_STATUS_LABELS = {
  [OVERTIME_STATUS.PENDING]: 'In Attesa',
  [OVERTIME_STATUS.APPROVED]: 'Approvato',
  [OVERTIME_STATUS.REJECTED]: 'Rifiutato',
};

export const OVERTIME_TYPES = {
  STANDARD: 'Standard',
  HOLIDAY: 'Holiday',
  NIGHT: 'Night',
  WEEKEND: 'Weekend',
};

export const OVERTIME_TYPES_LABELS = {
  [OVERTIME_TYPES.STANDARD]: 'Standard',
  [OVERTIME_TYPES.HOLIDAY]: 'Festivo',
  [OVERTIME_TYPES.NIGHT]: 'Notturno',
  [OVERTIME_TYPES.WEEKEND]: 'Weekend',
};

export const WORKLOAD_STATUS = {
  OVERWORKED: 'Overworked',
  BALANCED: 'Balanced',
  UNDERWORKED: 'Underworked',
};

export const WORKLOAD_STATUS_LABELS = {
  [WORKLOAD_STATUS.OVERWORKED]: 'Sovraccarico',
  [WORKLOAD_STATUS.BALANCED]: 'Bilanciato',
  [WORKLOAD_STATUS.UNDERWORKED]: 'Sottoutilizzo',
};

export const ALERT_SEVERITY = {
  CRITICAL: 'Critical',
  WARNING: 'Warning',
  INFO: 'Info',
};

export const ALERT_SEVERITY_LABELS = {
  [ALERT_SEVERITY.CRITICAL]: 'Critico',
  [ALERT_SEVERITY.WARNING]: 'Avviso',
  [ALERT_SEVERITY.INFO]: 'Info',
};

export const ALERT_STATUS = {
  ACTIVE: 'Active',
  RESOLVED: 'Resolved',
};

export const ALERT_STATUS_LABELS = {
  [ALERT_STATUS.ACTIVE]: 'Attivo',
  [ALERT_STATUS.RESOLVED]: 'Risolto',
};

export const VEHICLE_TYPES = {
  CAR: 'Car',
  VAN: 'Van',
  TRUCK: 'Truck',
  MOTORCYCLE: 'Motorcycle',
};
