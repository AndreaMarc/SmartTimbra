import api from '../api';

/**
 * PPE Inventory API Service
 * Handles inventory management for Personal Protective Equipment
 *
 * @module services/api/ppeInventory
 */
const ppeInventoryApi = {
  /**
   * Get all PPE inventory with optional filters
   *
   * @async
   * @param {number|null} ppeTypeId - Optional PPE type filter
   * @param {boolean} lowStockOnly - Only return items with low stock
   * @returns {Promise<Array<Object>>} Array of inventory items
   * @throws {Error} If request fails
   *
   * @example
   * const allInventory = await ppeInventoryApi.getAllInventory();
   * const lowStock = await ppeInventoryApi.getAllInventory(null, true);
   */
  getAllInventory: async (ppeTypeId = null, lowStockOnly = false) => {
    const params = {};
    if (ppeTypeId) params.ppeTypeId = ppeTypeId;
    if (lowStockOnly) params.lowStockOnly = true;
    const response = await api.get('/ppe/inventory', { params });
    return response.data;
  },

  /**
   * Get specific inventory item by ID
   *
   * @async
   * @param {number} id - Inventory item ID
   * @returns {Promise<Object>} Inventory item details
   * @throws {Error} If item not found or request fails
   */
  getInventoryById: async (id) => {
    const response = await api.get(`/ppe/inventory/${id}`);
    return response.data;
  },

  /**
   * Get inventory for a specific PPE type and size
   *
   * @async
   * @param {number} ppeTypeId - PPE type ID
   * @param {string|null} size - Optional size filter
   * @returns {Promise<Array<Object>>} Array of matching inventory items
   * @throws {Error} If request fails
   */
  getInventoryByTypeAndSize: async (ppeTypeId, size = null) => {
    const params = size ? { size } : {};
    const response = await api.get(`/ppe/inventory/type/${ppeTypeId}`, { params });
    return response.data;
  },

  /**
   * Get all low stock alerts (Admin/Manager only)
   *
   * @async
   * @returns {Promise<Array<Object>>} Array of low stock items
   * @throws {Error} If not authorized or request fails
   */
  getLowStockAlerts: async () => {
    const response = await api.get('/ppe/inventory/alerts');
    return response.data;
  },

  /**
   * Create a new inventory record (Admin only)
   *
   * @async
   * @param {Object} inventoryData - Inventory creation data
   * @param {number} inventoryData.ppeTypeId - PPE type ID
   * @param {string} inventoryData.size - Size
   * @param {number} inventoryData.quantity - Initial quantity
   * @param {number} inventoryData.minStockLevel - Minimum stock threshold
   * @returns {Promise<Object>} Created inventory item
   * @throws {Error} If not authorized or validation fails
   */
  createInventory: async (inventoryData) => {
    const response = await api.post('/ppe/inventory', inventoryData);
    return response.data;
  },

  /**
   * Update existing inventory record (Admin only)
   *
   * @async
   * @param {number} id - Inventory item ID
   * @param {Object} inventoryData - Updated inventory data
   * @returns {Promise<Object>} Updated inventory item
   * @throws {Error} If not authorized or item not found
   */
  updateInventory: async (id, inventoryData) => {
    const response = await api.put(`/ppe/inventory/${id}`, inventoryData);
    return response.data;
  },

  /**
   * Adjust inventory quantity (Admin/Manager only)
   *
   * @async
   * @param {number} ppeTypeId - PPE type ID
   * @param {Object} adjustmentData - Adjustment data
   * @param {string} adjustmentData.size - Size to adjust
   * @param {number} adjustmentData.quantityChange - Change amount (positive or negative)
   * @param {string} adjustmentData.reason - Reason for adjustment
   * @returns {Promise<Object>} Updated inventory item
   * @throws {Error} If not authorized or request fails
   */
  adjustInventory: async (ppeTypeId, adjustmentData) => {
    const response = await api.post(`/ppe/inventory/${ppeTypeId}/adjust`, adjustmentData);
    return response.data;
  },

  /**
   * Sync inventory quantities with actual assignments (Admin only)
   *
   * @async
   * @param {number} ppeTypeId - PPE type ID to sync
   * @returns {Promise<Object>} Sync result with updated quantities
   * @throws {Error} If not authorized or request fails
   */
  syncInventory: async (ppeTypeId) => {
    const response = await api.post(`/ppe/inventory/sync/${ppeTypeId}`);
    return response.data;
  },

  /**
   * Check and update alert status for inventory item (Admin only)
   *
   * @async
   * @param {number} id - Inventory item ID
   * @returns {Promise<Object>} Alert check result
   * @throws {Error} If not authorized or item not found
   */
  checkAlerts: async (id) => {
    const response = await api.post(`/ppe/inventory/${id}/check-alerts`);
    return response.data;
  }
};

export default ppeInventoryApi;
