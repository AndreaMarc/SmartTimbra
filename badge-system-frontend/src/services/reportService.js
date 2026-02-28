import api from './api';

/**
 * Report and BI Service
 * API methods for advanced reporting and business intelligence
 */
export const reportService = {
  // Executive Dashboard
  getDashboard: async () => {
    const response = await api.get(`/report/dashboard`);
    return response.data;
  },

  // Report Generation
  getAttendanceReport: async (filters) => {
    const response = await api.post(`/report/attendance`, filters);
    return response.data;
  },

  getLeaveReport: async (filters) => {
    const response = await api.post(`/report/leave`, filters);
    return response.data;
  },

  getProjectReport: async (filters) => {
    const response = await api.post(`/report/project`, filters);
    return response.data;
  },

  getWorkloadReport: async (filters) => {
    const response = await api.post(`/report/workload`, filters);
    return response.data;
  },

  // Chart Data
  getChartData: async (chartType, filters) => {
    const response = await api.post(`/report/chart/${chartType}`, filters);
    return response.data;
  },

  // Export Reports
  exportReport: async (exportRequest) => {
    const response = await api.post(`/report/export`, exportRequest, {
      responseType: 'blob'
    });
    return response.data;
  },

  exportAttendanceReport: async (exportRequest) => {
    const response = await api.post(`/report/export/attendance`, exportRequest, {
      responseType: 'blob'
    });
    return response.data;
  },

  exportLeaveReport: async (exportRequest) => {
    const response = await api.post(`/report/export/leave`, exportRequest, {
      responseType: 'blob'
    });
    return response.data;
  },

  exportProjectReport: async (exportRequest) => {
    const response = await api.post(`/report/export/project`, exportRequest, {
      responseType: 'blob'
    });
    return response.data;
  },

  exportWorkloadReport: async (exportRequest) => {
    const response = await api.post(`/report/export/workload`, exportRequest, {
      responseType: 'blob'
    });
    return response.data;
  },

  // Report Definitions
  getReportDefinitions: async () => {
    const response = await api.get(`/report/definitions`);
    return response.data;
  },

  getAvailableCharts: async () => {
    const response = await api.get(`/report/charts`);
    return response.data;
  },

  // Helper function to download exported file
  downloadFile: (blob, filename) => {
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute('download', filename);
    document.body.appendChild(link);
    link.click();
    link.parentNode.removeChild(link);
    window.URL.revokeObjectURL(url);
  }
};
