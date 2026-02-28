import api from './api';

/**
 * Attendance Service
 * API methods for live attendance dashboard
 */
export const attendanceService = {
  /**
   * Get live dashboard data with aggregated statistics
   * @param {number|null} departmentId - Filter by department
   * @param {number|null} siteId - Filter by site
   * @returns {Promise<Object>} Dashboard data with present/absent employees
   */
  getLiveDashboard: async (departmentId = null, siteId = null) => {
    const params = new URLSearchParams();
    if (departmentId) params.append('departmentId', departmentId);
    if (siteId) params.append('siteId', siteId);

    const response = await api.get(`/statistics/live-dashboard?${params}`);
    return response.data;
  },

  /**
   * Get list of present employees
   * @param {number|null} departmentId - Filter by department
   * @returns {Promise<Array>} List of present employees
   */
  getPresentEmployees: async (departmentId = null) => {
    const params = departmentId ? `?departmentId=${departmentId}` : '';
    const response = await api.get(`/statistics/present${params}`);
    return response.data;
  },

  /**
   * Get list of absent employees
   * @param {number|null} departmentId - Filter by department
   * @returns {Promise<Array>} List of absent employees
   */
  getAbsentEmployees: async (departmentId = null) => {
    const params = departmentId ? `?departmentId=${departmentId}` : '';
    const response = await api.get(`/statistics/absent${params}`);
    return response.data;
  },

  /**
   * Get recent time entries activity
   * @param {number} limit - Number of recent entries to fetch
   * @param {number|null} departmentId - Filter by department
   * @returns {Promise<Array>} Recent time entries
   */
  getRecentActivity: async (limit = 20, departmentId = null) => {
    try {
      const params = new URLSearchParams();
      params.append('limit', limit);
      if (departmentId) params.append('departmentId', departmentId);

      const response = await api.get(`/statistics/recent-activity?${params}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching recent activity:', error);
      return [];
    }
  },

  /**
   * Get all departments for filter dropdown
   * @returns {Promise<Array>} List of departments
   */
  getDepartments: async () => {
    try {
      const response = await api.get('/departments');
      return response.data;
    } catch (error) {
      console.error('Error fetching departments:', error);
      return [];
    }
  },

  /**
   * Get all sites for filter dropdown
   * @param {boolean} includeInactive - Include inactive sites
   * @returns {Promise<Array>} List of sites
   */
  getSites: async (includeInactive = false) => {
    try {
      const params = includeInactive ? '?includeInactive=true' : '';
      const response = await api.get(`/sites${params}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching sites:', error);
      return [];
    }
  },

  /**
   * Get alerts for delays, early exits, and unexpected absences
   * @param {number|null} departmentId - Filter by department
   * @returns {Promise<Object>} Alerts data with categorized alerts
   */
  getAlerts: async (departmentId = null) => {
    try {
      const params = departmentId ? `?departmentId=${departmentId}` : '';
      const response = await api.get(`/statistics/alerts${params}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching alerts:', error);
      return {
        lateArrivals: [],
        earlyExits: [],
        unexpectedAbsences: [],
        totalAlerts: 0
      };
    }
  },

  /**
   * Get overtime summary for dashboard widget
   * @param {number|null} departmentId - Filter by department
   * @returns {Promise<Object>} Overtime summary with pending approvals
   */
  getOvertimeSummary: async (departmentId = null) => {
    try {
      const params = departmentId ? `?departmentId=${departmentId}` : '';
      const response = await api.get(`/statistics/overtime-summary${params}`);
      return response.data;
    } catch (error) {
      console.error('Error fetching overtime summary:', error);
      return {
        pendingApprovalsCount: 0,
        todayOvertimeHours: 0,
        weekOvertimeHours: 0,
        pendingApprovals: []
      };
    }
  },

  /**
   * Acknowledge an alert
   * @param {number} alertId - Alert ID to acknowledge
   * @returns {Promise<boolean>} Success status
   */
  acknowledgeAlert: async (alertId) => {
    try {
      await api.post(`/statistics/alerts/${alertId}/acknowledge`);
      return true;
    } catch (error) {
      console.error('Error acknowledging alert:', error);
      return false;
    }
  }
};
