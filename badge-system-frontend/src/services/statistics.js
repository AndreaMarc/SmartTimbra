import api from './api';

export const statisticsService = {
  async getDashboardStats() {
    const response = await api.get('/statistics/dashboard');
    return response.data;
  },

  async getDepartmentStats(departmentId) {
    const response = await api.get(`/statistics/department/${departmentId}`);
    return response.data;
  },

  async getPresentEmployees(departmentId) {
    const params = departmentId ? { departmentId } : {};
    const response = await api.get('/statistics/present', { params });
    return response.data;
  },

  async getAbsentEmployees(departmentId) {
    const params = departmentId ? { departmentId } : {};
    const response = await api.get('/statistics/absent', { params });
    return response.data;
  },
};
