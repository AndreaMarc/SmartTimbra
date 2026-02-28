import api from './api';
import { createCrudService, createExtendedService } from './baseApi';

// ============================================================================
// HR SETTINGS (3 endpoints)
// ============================================================================

export const getHRSettings = async () => {
  const response = await api.get('/hr-settings');
  return response.data;
};

export const updateHRSettings = async (data) => {
  const response = await api.put('/hr-settings', data);
  return response.data;
};

export const toggleHRModule = async () => {
  const response = await api.post('/hr-settings/toggle');
  return response.data;
};

// ============================================================================
// WORK SCHEDULES (11 endpoints)
// ============================================================================

export const getAllSchedules = async () => {
  const response = await api.get('/work-schedules');
  return response.data;
};

export const getScheduleById = async (id) => {
  const response = await api.get(`/work-schedules/${id}`);
  return response.data;
};

export const getSchedulesByUser = async (userId) => {
  const response = await api.get(`/work-schedules/user/${userId}`);
  return response.data;
};

export const getActiveSchedule = async (userId, date = null) => {
  const url = date
    ? `/work-schedules/active/${userId}?date=${date}`
    : `/work-schedules/active/${userId}`;
  const response = await api.get(url);
  return response.data;
};

export const createSchedule = async (data) => {
  const response = await api.post('/work-schedules', data);
  return response.data;
};

export const updateSchedule = async (id, data) => {
  const response = await api.put(`/work-schedules/${id}`, data);
  return response.data;
};

export const deleteSchedule = async (id) => {
  const response = await api.delete(`/work-schedules/${id}`);
  return response.data;
};

export const activateSchedule = async (id, effectiveFrom = null) => {
  const data = effectiveFrom ? { effectiveFrom } : {};
  const response = await api.post(`/work-schedules/${id}/activate`, data);
  return response.data;
};

export const deactivateSchedule = async (id, effectiveTo = null) => {
  const data = effectiveTo ? { effectiveTo } : {};
  const response = await api.post(`/work-schedules/${id}/deactivate`, data);
  return response.data;
};

export const getScheduleHistory = async (id) => {
  const response = await api.get(`/work-schedules/${id}/history`);
  return response.data;
};

export const getUserScheduleHistory = async (userId) => {
  const response = await api.get(`/work-schedules/user/${userId}/history`);
  return response.data;
};

// ============================================================================
// SITES (7 endpoints) - REFACTORED with baseApi
// ============================================================================

const sitesService = createExtendedService('/sites', {
  assignUsers: async (siteId, userIds, isPrimary = false) => {
    const response = await api.post(`/sites/${siteId}/assign-users`, {
      userIds,
      isPrimary
    });
    return response.data;
  },

  removeUsers: async (siteId, userIds) => {
    const response = await api.post(`/sites/${siteId}/remove-users`, { userIds });
    return response.data;
  }
});

// Export individual functions for backward compatibility
export const getAllSites = sitesService.getAll;
export const getSiteById = sitesService.getById;
export const createSite = sitesService.create;
export const updateSite = sitesService.update;
export const deleteSite = sitesService.delete;
export const assignUsersToSite = sitesService.assignUsers;
export const removeUsersFromSite = sitesService.removeUsers;

// ============================================================================
// EMPLOYEE GROUPS (8 endpoints) - REFACTORED with baseApi
// ============================================================================

const groupsService = createExtendedService('/employee-groups', {
  addMembers: async (groupId, members) => {
    // members: [{ userId, roleInGroup }]
    const response = await api.post(`/employee-groups/${groupId}/add-members`, { members });
    return response.data;
  },

  removeMembers: async (groupId, userIds) => {
    const response = await api.post(`/employee-groups/${groupId}/remove-members`, { userIds });
    return response.data;
  },

  updateMemberRole: async (groupId, userId, roleInGroup) => {
    const response = await api.put(`/employee-groups/${groupId}/members/${userId}/role`, {
      roleInGroup
    });
    return response.data;
  }
});

// Export individual functions for backward compatibility
export const getAllGroups = groupsService.getAll;
export const getGroupById = groupsService.getById;
export const createGroup = groupsService.create;
export const updateGroup = groupsService.update;
export const deleteGroup = groupsService.delete;
export const addGroupMembers = groupsService.addMembers;
export const removeGroupMembers = groupsService.removeMembers;
export const updateMemberRole = groupsService.updateMemberRole;

// ============================================================================
// VEHICLES (12 endpoints) - REFACTORED with baseApi
// ============================================================================

const vehiclesService = createExtendedService('/vehicles', {
  getAvailable: async () => {
    const response = await api.get('/vehicles/available');
    return response.data;
  },

  getHistory: async (id) => {
    const response = await api.get(`/vehicles/${id}/history`);
    return response.data;
  },

  assign: async (id, data) => {
    // data: { userId, assignedDate, estimatedReturnDate, notes, startingKm }
    const response = await api.post(`/vehicles/${id}/assign`, data);
    return response.data;
  },

  return: async (id, data) => {
    // data: { returnDate, endingKm, notes }
    const response = await api.post(`/vehicles/${id}/return`, data);
    return response.data;
  },

  setMaintenance: async (id, lastMaintenanceDate = null, nextMaintenanceDate = null) => {
    const params = new URLSearchParams();
    if (lastMaintenanceDate) params.append('lastMaintenanceDate', lastMaintenanceDate);
    if (nextMaintenanceDate) params.append('nextMaintenanceDate', nextMaintenanceDate);

    const response = await api.put(`/vehicles/${id}/maintenance?${params.toString()}`);
    return response.data;
  },

  getUserHistory: async (userId) => {
    const response = await api.get(`/vehicles/user/${userId}/history`);
    return response.data;
  }
});

// Export individual functions for backward compatibility
export const getAllVehicles = vehiclesService.getAll;
export const getAvailableVehicles = vehiclesService.getAvailable;
export const getVehicleById = vehiclesService.getById;
export const createVehicle = vehiclesService.create;
export const updateVehicle = vehiclesService.update;
export const deleteVehicle = vehiclesService.delete;
export const getVehicleHistory = vehiclesService.getHistory;
export const assignVehicle = vehiclesService.assign;
export const returnVehicle = vehiclesService.return;
export const setVehicleMaintenance = vehiclesService.setMaintenance;
export const getUserVehicleHistory = vehiclesService.getUserHistory;

// ============================================================================
// OVERTIME (7 endpoints)
// ============================================================================

export const calculateOvertime = async (userId, date) => {
  const response = await api.post('/overtime/calculate', { userId, date });
  return response.data;
};

export const calculateBatchOvertime = async (data) => {
  // data: { userIds, departmentId, startDate, endDate }
  const response = await api.post('/overtime/calculate/batch', data);
  return response.data;
};

export const getUserOvertime = async (userId, filters = {}) => {
  // filters: { startDate, endDate, approvedOnly }
  const params = new URLSearchParams();
  if (filters.startDate) params.append('startDate', filters.startDate);
  if (filters.endDate) params.append('endDate', filters.endDate);
  if (filters.approvedOnly !== undefined) params.append('approvedOnly', filters.approvedOnly);

  const response = await api.get(`/overtime/user/${userId}?${params.toString()}`);
  return response.data;
};

export const getDepartmentOvertime = async (departmentId, filters = {}) => {
  // filters: { startDate, endDate }
  const params = new URLSearchParams();
  if (filters.startDate) params.append('startDate', filters.startDate);
  if (filters.endDate) params.append('endDate', filters.endDate);

  const response = await api.get(`/overtime/department/${departmentId}?${params.toString()}`);
  return response.data;
};

export const getPendingApprovals = async (departmentId = null) => {
  const url = departmentId
    ? `/overtime/pending-approval?departmentId=${departmentId}`
    : '/overtime/pending-approval';
  const response = await api.get(url);
  return response.data;
};

export const approveOvertime = async (overtimeRecordIds, notes = null) => {
  const response = await api.post('/overtime/approve', {
    overtimeRecordIds,
    notes
  });
  return response.data;
};

export const getOvertimeSummary = async (startDate, endDate, departmentId = null) => {
  const params = new URLSearchParams({
    startDate,
    endDate
  });
  if (departmentId) params.append('departmentId', departmentId);

  const response = await api.get(`/overtime/summary?${params.toString()}`);
  return response.data;
};

// ============================================================================
// WORKLOAD ANALYSIS (5 endpoints)
// ============================================================================

export const getAllAlerts = async (includeAcknowledged = false) => {
  const response = await api.get(`/workload/alerts?includeAcknowledged=${includeAcknowledged}`);
  return response.data;
};

export const getUserAlerts = async (userId, includeAcknowledged = false) => {
  const response = await api.get(`/workload/alerts/user/${userId}?includeAcknowledged=${includeAcknowledged}`);
  return response.data;
};

export const acknowledgeAlerts = async (alertIds) => {
  const response = await api.post('/workload/alerts/acknowledge', { alertIds });
  return response.data;
};

export const analyzeWorkload = async (data) => {
  // data: { userIds, departmentId, periodStart, periodEnd }
  const response = await api.post('/workload/analyze', data);
  return response.data;
};

export const getWorkloadDashboard = async (departmentId = null) => {
  const url = departmentId
    ? `/workload/dashboard?departmentId=${departmentId}`
    : '/workload/dashboard';
  const response = await api.get(url);
  return response.data;
};

// ============================================================================
// HELPER: Export all as default object
// ============================================================================

const hrApi = {
  // HR Settings
  settings: {
    get: getHRSettings,
    update: updateHRSettings,
    toggle: toggleHRModule,
  },

  // Work Schedules
  schedules: {
    getAll: getAllSchedules,
    getById: getScheduleById,
    getByUser: getSchedulesByUser,
    getActive: getActiveSchedule,
    create: createSchedule,
    update: updateSchedule,
    delete: deleteSchedule,
    activate: activateSchedule,
    deactivate: deactivateSchedule,
    getHistory: getScheduleHistory,
    getUserHistory: getUserScheduleHistory,
  },

  // Sites
  sites: {
    getAll: getAllSites,
    getById: getSiteById,
    create: createSite,
    update: updateSite,
    delete: deleteSite,
    assignUsers: assignUsersToSite,
    removeUsers: removeUsersFromSite,
  },

  // Employee Groups
  groups: {
    getAll: getAllGroups,
    getById: getGroupById,
    create: createGroup,
    update: updateGroup,
    delete: deleteGroup,
    addMembers: addGroupMembers,
    removeMembers: removeGroupMembers,
    updateMemberRole: updateMemberRole,
  },

  // Vehicles
  vehicles: {
    getAll: getAllVehicles,
    getAvailable: getAvailableVehicles,
    getById: getVehicleById,
    create: createVehicle,
    update: updateVehicle,
    delete: deleteVehicle,
    getHistory: getVehicleHistory,
    assign: assignVehicle,
    return: returnVehicle,
    setMaintenance: setVehicleMaintenance,
    getUserHistory: getUserVehicleHistory,
  },

  // Overtime
  overtime: {
    getAll: async () => {
      const response = await api.get('/overtime');
      return response.data;
    },
    calculate: calculateOvertime,
    calculateBatch: calculateBatchOvertime,
    getByUser: getUserOvertime,
    getByDepartment: getDepartmentOvertime,
    getPending: getPendingApprovals,
    approve: async (id, data) => {
      const response = await api.post(`/overtime/${id}/approve`, data);
      return response.data;
    },
    reject: async (id, data) => {
      const response = await api.post(`/overtime/${id}/reject`, data);
      return response.data;
    },
    getSummary: getOvertimeSummary,
  },

  // Workload
  workload: {
    getAlerts: getAllAlerts,
    getUserAlerts: getUserAlerts,
    resolveAlert: async (id) => {
      const response = await api.post(`/workload/alerts/${id}/resolve`);
      return response.data;
    },
    acknowledgeAlerts: acknowledgeAlerts,
    analyze: analyzeWorkload,
    getDashboard: getWorkloadDashboard,
    getMonthlyAnalysis: async (month, year) => {
      const response = await api.get(`/workload/analysis/${year}/${month}`);
      return response.data;
    },
  },

  // Employees
  employees: {
    getAll: async () => {
      const response = await api.get('/users');
      return response.data;
    },
  },

  // Legacy flat exports (for backward compatibility)
  getHRSettings,
  updateHRSettings,
  toggleHRModule,
  getAllSchedules,
  getScheduleById,
  getSchedulesByUser,
  getActiveSchedule,
  createSchedule,
  updateSchedule,
  deleteSchedule,
  activateSchedule,
  deactivateSchedule,
  getScheduleHistory,
  getUserScheduleHistory,
  getAllSites,
  getSiteById,
  createSite,
  updateSite,
  deleteSite,
  assignUsersToSite,
  removeUsersFromSite,
  getAllGroups,
  getGroupById,
  createGroup,
  updateGroup,
  deleteGroup,
  addGroupMembers,
  removeGroupMembers,
  updateMemberRole,
  getAllVehicles,
  getAvailableVehicles,
  getVehicleById,
  createVehicle,
  updateVehicle,
  deleteVehicle,
  getVehicleHistory,
  assignVehicle,
  returnVehicle,
  setVehicleMaintenance,
  getUserVehicleHistory,
  calculateOvertime,
  calculateBatchOvertime,
  getUserOvertime,
  getDepartmentOvertime,
  getPendingApprovals,
  approveOvertime,
  getOvertimeSummary,
  getAllAlerts,
  getUserAlerts,
  acknowledgeAlerts,
  analyzeWorkload,
  getWorkloadDashboard,
};

export { hrApi };
export default hrApi;
