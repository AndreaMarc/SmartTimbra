import api from './api';

/**
 * Leave Management Service
 * API methods for managing employee leaves, vacations, and absences
 */
export const leaveService = {
  // Dashboard
  getDashboard: async (departmentId = null) => {
    const response = await api.get(`/leave/dashboard`, {
      params: { departmentId }
    });
    return response.data;
  },

  // Leave Types
  getAllTypes: async (includeInactive = false) => {
    const response = await api.get(`/leave/types`, {
      params: { includeInactive }
    });
    return response.data;
  },

  getTypeById: async (id) => {
    const response = await api.get(`/leave/types/${id}`);
    return response.data;
  },

  createType: async (data) => {
    const response = await api.post(`/leave/types`, data);
    return response.data;
  },

  updateType: async (id, data) => {
    const response = await api.put(`/leave/types/${id}`, data);
    return response.data;
  },

  // Leave Balance
  getAllBalances: async (year = null, departmentId = null) => {
    const response = await api.get(`/leave/balance`, {
      params: { year, departmentId }
    });
    return response.data;
  },

  getBalanceByUser: async (userId, year = null) => {
    const response = await api.get(`/leave/balance/user/${userId}`, {
      params: { year }
    });
    return response.data;
  },

  createBalance: async (data) => {
    const response = await api.post(`/leave/balance`, data);
    return response.data;
  },

  updateBalance: async (id, data) => {
    const response = await api.put(`/leave/balance/${id}`, data);
    return response.data;
  },

  // Leave Requests
  getAllRequests: async (filters = {}) => {
    const response = await api.get(`/leave/requests`, {
      params: filters // userId, status, startDate, endDate, departmentId
    });
    return response.data;
  },

  getRequestById: async (id) => {
    const response = await api.get(`/leave/requests/${id}`);
    return response.data;
  },

  createRequest: async (data) => {
    const response = await api.post(`/leave/requests`, data);
    return response.data;
  },

  updateRequest: async (id, data) => {
    const response = await api.put(`/leave/requests/${id}`, data);
    return response.data;
  },

  approveRequest: async (id, managerNotes = '') => {
    const response = await api.post(`/leave/requests/${id}/approve`, {
      managerNotes
    });
    return response.data;
  },

  rejectRequest: async (id, rejectionReason) => {
    const response = await api.post(`/leave/requests/${id}/reject`, {
      rejectionReason
    });
    return response.data;
  },

  cancelRequest: async (id, userId) => {
    const response = await api.post(`/leave/requests/${id}/cancel`, null, {
      params: { userId }
    });
    return response.data;
  },

  deleteRequest: async (id) => {
    await api.delete(`/leave/requests/${id}`);
  },

  // Calendar
  getCalendarEvents: async (startDate, endDate, departmentId = null, employeeGroupId = null) => {
    const response = await api.get(`/leave/calendar`, {
      params: { startDate, endDate, departmentId, employeeGroupId }
    });
    return response.data;
  },

  // Public Holidays
  getHolidays: async (year = null) => {
    const response = await api.get(`/leave/holidays`, {
      params: { year }
    });
    return response.data;
  },

  createHoliday: async (data) => {
    const response = await api.post(`/leave/holidays`, data);
    return response.data;
  },

  deleteHoliday: async (id) => {
    await api.delete(`/leave/holidays/${id}`);
  }
};
