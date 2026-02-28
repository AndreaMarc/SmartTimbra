import api from '../api';

const ppeSizesApi = {
  // Get user's sizes
  getMySizes: async () => {
    const response = await api.get('/ppe/sizes/my');
    return response.data;
  },

  // Get sizes for specific user (Admin/Manager)
  getUserSizes: async (userId) => {
    const response = await api.get(`/ppe/sizes/user/${userId}`);
    return response.data;
  },

  // Submit size form
  submitSizeForm: async (formData) => {
    const response = await api.post('/ppe/sizes/form/submit', formData);
    return response.data;
  },

  // Get form status
  getFormStatus: async () => {
    const response = await api.get('/ppe/sizes/form/status');
    return response.data;
  },

  // Update single size
  updateSize: async (id, sizeData) => {
    const response = await api.put(`/ppe/sizes/${id}`, sizeData);
    return response.data;
  },

  // Add size
  addSize: async (sizeData) => {
    const response = await api.post('/ppe/sizes', sizeData);
    return response.data;
  },

  // Delete size
  deleteSize: async (id) => {
    const response = await api.delete(`/ppe/sizes/${id}`);
    return response.data;
  },

  // Get users without sizes (Admin/Manager)
  getUsersWithoutSizes: async () => {
    const response = await api.get('/ppe/sizes/missing');
    return response.data;
  },

  // Get statistics
  getStatistics: async () => {
    const response = await api.get('/ppe/sizes/statistics');
    return response.data;
  }
};

export default ppeSizesApi;
