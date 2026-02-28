import api from '../api';

const ppeImportApi = {
  // Import employees from Excel
  importEmployees: async (file) => {
    const formData = new FormData();
    formData.append('file', file);
    const response = await api.post('/ppe/import/employees', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  // Import sizes from Excel
  importSizes: async (file) => {
    const formData = new FormData();
    formData.append('file', file);
    const response = await api.post('/ppe/import/sizes', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  // Preview employees
  previewEmployees: async (file) => {
    const formData = new FormData();
    formData.append('file', file);
    const response = await api.post('/ppe/import/employees/preview', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  // Preview sizes
  previewSizes: async (file) => {
    const formData = new FormData();
    formData.append('file', file);
    const response = await api.post('/ppe/import/sizes/preview', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  // Download employees template
  downloadEmployeesTemplate: async () => {
    const response = await api.get('/ppe/import/employees/template');
    return response.data;
  },

  // Download sizes template
  downloadSizesTemplate: async () => {
    const response = await api.get('/ppe/import/sizes/template');
    return response.data;
  }
};

export default ppeImportApi;
