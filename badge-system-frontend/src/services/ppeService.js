import api from './api';

/**
 * PPE (Personal Protective Equipment) Service
 * API methods for managing DPI (Dispositivi di Protezione Individuale)
 */
export const ppeService = {
  // Dashboard
  getDashboard: async () => {
    const response = await api.get('/ppe/dashboard');
    return response.data;
  },

  // PPE Types
  getAllTypes: async (includeInactive = false) => {
    const response = await api.get('/ppe/types', {
      params: { includeInactive }
    });
    return response.data;
  },

  getTypeById: async (id) => {
    const response = await api.get(`/ppe/types/${id}`);
    return response.data;
  },

  createType: async (data) => {
    const response = await api.post('/ppe/types', data);
    return response.data;
  },

  updateType: async (id, data) => {
    const response = await api.put(`/ppe/types/${id}`, data);
    return response.data;
  },

  deleteType: async (id) => {
    await api.delete(`/ppe/types/${id}`);
  },

  // PPE Items
  getAllItems: async (typeId = null, status = null) => {
    const response = await api.get('/ppe/items', {
      params: { typeId, status }
    });
    return response.data;
  },

  getItemById: async (id) => {
    const response = await api.get(`/ppe/items/${id}`);
    return response.data;
  },

  createItem: async (data) => {
    const response = await api.post('/ppe/items', data);
    return response.data;
  },

  updateItem: async (id, data) => {
    const response = await api.put(`/ppe/items/${id}`, data);
    return response.data;
  },

  // PPE Assignments
  getAssignmentsByUser: async (userId, activeOnly = true) => {
    const response = await api.get(`/ppe/assignments/user/${userId}`, {
      params: { activeOnly }
    });
    return response.data;
  },

  assignPPE: async (data) => {
    const response = await api.post('/ppe/assignments', data);
    return response.data;
  },

  returnPPE: async (assignmentId, data) => {
    const response = await api.post(`/ppe/assignments/${assignmentId}/return`, data);
    return response.data;
  },

  acknowledgePPE: async (assignmentId) => {
    const response = await api.post(`/ppe/assignments/${assignmentId}/acknowledge`);
    return response.data;
  }
};
