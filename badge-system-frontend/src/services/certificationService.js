import api from './api';

/**
 * Certification Service
 * API methods for managing employee certifications
 */
export const certificationService = {
  // Dashboard
  getDashboard: async (departmentId = null) => {
    const response = await api.get('/certification/dashboard', {
      params: { departmentId }
    });
    return response.data;
  },

  // Certification Types
  getAllTypes: async (includeInactive = false) => {
    const response = await api.get('/certification/types', {
      params: { includeInactive }
    });
    return response.data;
  },

  getTypeById: async (id) => {
    const response = await api.get(`/certification/types/${id}`);
    return response.data;
  },

  createType: async (data) => {
    const response = await api.post('/certification/types', data);
    return response.data;
  },

  updateType: async (id, data) => {
    const response = await api.put(`/certification/types/${id}`, data);
    return response.data;
  },

  // Employee Certifications
  getCertificationsByUser: async (userId, includeExpired = false) => {
    const response = await api.get(`/certification/user/${userId}`, {
      params: { includeExpired }
    });
    return response.data;
  },

  getExpiringCertifications: async (daysThreshold = 30, departmentId = null) => {
    const response = await api.get('/certification/expiring', {
      params: { daysThreshold, departmentId }
    });
    return response.data;
  },

  getCertificationById: async (id) => {
    const response = await api.get(`/certification/${id}`);
    return response.data;
  },

  createCertification: async (data) => {
    const response = await api.post('/certification', data);
    return response.data;
  },

  updateCertification: async (id, data) => {
    const response = await api.put(`/certification/${id}`, data);
    return response.data;
  },

  deleteCertification: async (id) => {
    await api.delete(`/certification/${id}`);
  },

  // Document Upload/Download
  uploadDocument: async (certificationId, file) => {
    const formData = new FormData();
    formData.append('file', file);

    const response = await api.post(
      `/certification/${certificationId}/document`,
      formData,
      {
        headers: {
          'Content-Type': 'multipart/form-data'
        }
      }
    );
    return response.data;
  },

  downloadDocument: async (certificationId) => {
    const response = await api.get(
      `/certification/${certificationId}/document`,
      {
        responseType: 'blob'
      }
    );
    return response;
  },

  getDocumentUrl: (certificationId) => {
    return `http://localhost:5000/api/certification/${certificationId}/document`;
  }
};
