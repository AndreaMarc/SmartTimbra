import api from './api';

/**
 * Project Management Service
 * API methods for managing projects, tasks, and time tracking
 */
export const projectService = {
  // Dashboard
  getDashboard: async () => {
    const response = await api.get(`/project/dashboard`);
    return response.data;
  },

  // Projects
  getAllProjects: async (status = null) => {
    const response = await api.get(`/project`, {
      params: { status }
    });
    return response.data;
  },

  getProjectById: async (id) => {
    const response = await api.get(`/project/${id}`);
    return response.data;
  },

  createProject: async (data) => {
    const response = await api.post(`/project`, data);
    return response.data;
  },

  updateProject: async (id, data) => {
    const response = await api.put(`/project/${id}`, data);
    return response.data;
  },

  deleteProject: async (id) => {
    await api.delete(`/project/${id}`);
  },

  getProjectStats: async (id) => {
    const response = await api.get(`/project/${id}/stats`);
    return response.data;
  },

  // Project Assignments
  getAssignments: async (projectId = null, userId = null) => {
    const response = await api.get(`/project/assignments`, {
      params: { projectId, userId }
    });
    return response.data;
  },

  createAssignment: async (data) => {
    const response = await api.post(`/project/assignments`, data);
    return response.data;
  },

  deleteAssignment: async (id) => {
    await api.delete(`/project/assignments/${id}`);
  },

  // Time Entries
  getTimeEntries: async (filters = {}) => {
    const response = await api.get(`/project/timeentries`, {
      params: filters // projectId, userId, startDate, endDate, status
    });
    return response.data;
  },

  createTimeEntry: async (data) => {
    const response = await api.post(`/project/timeentries`, data);
    return response.data;
  },

  approveTimeEntry: async (id) => {
    const response = await api.post(`/project/timeentries/${id}/approve`);
    return response.data;
  },

  rejectTimeEntry: async (id) => {
    const response = await api.post(`/project/timeentries/${id}/reject`);
    return response.data;
  },

  deleteTimeEntry: async (id) => {
    await api.delete(`/project/timeentries/${id}`);
  },

  // Tasks
  getTasks: async (projectId, status = null) => {
    const response = await api.get(`/project/tasks`, {
      params: { projectId, status }
    });
    return response.data;
  },

  createTask: async (data) => {
    const response = await api.post(`/project/tasks`, data);
    return response.data;
  },

  updateTask: async (id, data) => {
    const response = await api.put(`/project/tasks/${id}`, data);
    return response.data;
  },

  deleteTask: async (id) => {
    await api.delete(`/project/tasks/${id}`);
  }
};
