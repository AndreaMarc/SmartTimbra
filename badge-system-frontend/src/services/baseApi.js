import api from './api';

/**
 * Factory function to create a CRUD service for a given API endpoint
 *
 * @param {string} basePath - The base API path (e.g., '/sites', '/vehicles')
 * @returns {Object} CRUD service object with standard methods
 */
export function createCrudService(basePath) {
    return {
        /**
         * Get all items
         * @param {Object} params - Query parameters
         * @returns {Promise<Array>}
         */
        getAll: async (params = {}) => {
            const response = await api.get(basePath, { params });
            return response.data;
        },

        /**
         * Get single item by ID
         * @param {number} id - Item ID
         * @returns {Promise<Object>}
         */
        getById: async (id) => {
            const response = await api.get(`${basePath}/${id}`);
            return response.data;
        },

        /**
         * Create new item
         * @param {Object} data - Item data
         * @returns {Promise<Object>}
         */
        create: async (data) => {
            const response = await api.post(basePath, data);
            return response.data;
        },

        /**
         * Update existing item
         * @param {number} id - Item ID
         * @param {Object} data - Updated item data
         * @returns {Promise<Object>}
         */
        update: async (id, data) => {
            const response = await api.put(`${basePath}/${id}`, data);
            return response.data;
        },

        /**
         * Delete item
         * @param {number} id - Item ID
         * @returns {Promise<void>}
         */
        delete: async (id) => {
            await api.delete(`${basePath}/${id}`);
        }
    };
}

/**
 * Create a service with custom methods in addition to CRUD
 *
 * @param {string} basePath - The base API path
 * @param {Object} customMethods - Additional methods to add to the service
 * @returns {Object} Extended CRUD service
 */
export function createExtendedService(basePath, customMethods = {}) {
    const crudService = createCrudService(basePath);
    return {
        ...crudService,
        ...customMethods
    };
}
