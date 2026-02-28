import api from './api';

/**
 * Document Management Service
 * API methods for employee document management with GDPR compliance
 */
export const documentService = {
  // Dashboard
  getDashboard: async (departmentId = null) => {
    const response = await api.get(`/document/dashboard`, {
      params: { departmentId }
    });
    return response.data;
  },

  // Document Categories
  getAllCategories: async (includeInactive = false) => {
    const response = await api.get(`/document/categories`, {
      params: { includeInactive }
    });
    return response.data;
  },

  getCategoryById: async (id) => {
    const response = await api.get(`/document/categories/${id}`);
    return response.data;
  },

  createCategory: async (data) => {
    const response = await api.post(`/document/categories`, data);
    return response.data;
  },

  updateCategory: async (id, data) => {
    const response = await api.put(`/document/categories/${id}`, data);
    return response.data;
  },

  deleteCategory: async (id) => {
    await api.delete(`/document/categories/${id}`);
  },

  // Documents
  searchDocuments: async (searchCriteria) => {
    const response = await api.post(`/document/search`, searchCriteria);
    return response.data;
  },

  getAllDocuments: async (userId = null, categoryId = null) => {
    const searchCriteria = {};
    if (userId) searchCriteria.userId = userId;
    if (categoryId) searchCriteria.categoryId = categoryId;

    const response = await api.post(`/document/search`, searchCriteria);
    return response.data.documents || response.data;
  },

  getMyDocuments: async (searchCriteria = {}) => {
    // Get documents visible to current user (owned by, uploaded by, or assigned to)
    // Uses dedicated endpoint that filters by current user automatically
    const response = await api.post(`/document/my-documents`, searchCriteria);
    return response.data.documents || response.data;
  },

  getDocumentById: async (id) => {
    const response = await api.get(`/document/${id}`);
    return response.data;
  },

  uploadDocument: async (documentData, file) => {
    const formData = new FormData();

    // Append file
    formData.append('file', file);

    // Append document metadata
    Object.keys(documentData).forEach(key => {
      if (documentData[key] !== null && documentData[key] !== undefined) {
        formData.append(key, documentData[key]);
      }
    });

    const response = await api.post(`/document/upload`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    });
    return response.data;
  },

  updateDocument: async (id, data) => {
    const response = await api.put(`/document/${id}`, data);
    return response.data;
  },

  deleteDocument: async (id) => {
    await api.delete(`/document/${id}`);
  },

  downloadDocument: async (id) => {
    const response = await api.get(`/document/${id}/download`, {
      responseType: 'blob'
    });
    return response;
  },

  // Approval Workflow
  approveDocument: async (id, approvalNotes = '') => {
    const response = await api.post(`/document/${id}/approve`, {
      approvalNotes
    });
    return response.data;
  },

  rejectDocument: async (id, rejectionReason) => {
    const response = await api.post(`/document/${id}/reject`, {
      rejectionReason
    });
    return response.data;
  },

  // GDPR Compliance
  getGdprCompliance: async () => {
    const response = await api.get(`/document/gdpr/compliance`);
    return response.data;
  },

  deleteUserData: async (userId) => {
    const response = await api.post(`/document/gdpr/delete-user-data/${userId}`);
    return response.data;
  },

  // Helper function to download file
  downloadFile: (blob, filename) => {
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute('download', filename);
    document.body.appendChild(link);
    link.click();
    link.parentNode.removeChild(link);
    window.URL.revokeObjectURL(url);
  },

  // Helper function to format file size
  formatFileSize: (bytes) => {
    const sizes = ['B', 'KB', 'MB', 'GB', 'TB'];
    if (bytes === 0) return '0 B';
    const i = Math.floor(Math.log(bytes) / Math.log(1024));
    return Math.round(bytes / Math.pow(1024, i) * 100) / 100 + ' ' + sizes[i];
  }
};
