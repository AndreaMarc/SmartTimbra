import api from '../api';

/**
 * PPE (Personal Protective Equipment) Requests API Service
 * Handles all API calls related to PPE request management
 *
 * @module services/api/ppeRequests
 */
const ppeRequestsApi = {
  /**
   * Get all PPE requests with optional status filter (Admin/Manager only)
   *
   * @async
   * @param {string|null} status - Optional status filter (Pending, Approved, Rejected, Fulfilled, Cancelled)
   * @returns {Promise<Array<Object>>} Array of PPE request objects
   * @throws {Error} If user is not authorized or request fails
   *
   * @example
   * // Get all pending requests
   * const requests = await ppeRequestsApi.getAllRequests('Pending');
   *
   * @example
   * // Get all requests regardless of status
   * const allRequests = await ppeRequestsApi.getAllRequests();
   */
  getAllRequests: async (status = null) => {
    const params = status ? { status } : {};
    const response = await api.get('/ppe/requests', { params });
    return response.data;
  },

  /**
   * Get current user's own PPE requests
   *
   * @async
   * @returns {Promise<Array<Object>>} Array of user's PPE request objects
   * @throws {Error} If request fails
   *
   * @example
   * const myRequests = await ppeRequestsApi.getMyRequests();
   */
  getMyRequests: async () => {
    const response = await api.get('/ppe/requests/my');
    return response.data;
  },

  /**
   * Get a specific PPE request by ID
   *
   * @async
   * @param {number} id - PPE request ID
   * @returns {Promise<Object>} PPE request object with full details
   * @throws {Error} If request not found or user not authorized
   *
   * @example
   * const request = await ppeRequestsApi.getRequestById(123);
   */
  getRequestById: async (id) => {
    const response = await api.get(`/ppe/requests/${id}`);
    return response.data;
  },

  /**
   * Create a new PPE request for the current user
   *
   * @async
   * @param {Object} requestData - Request creation data
   * @param {number} requestData.ppeTypeId - ID of the PPE type being requested
   * @param {string} requestData.size - Size required (e.g., "M", "L", "42")
   * @param {string} requestData.reason - Reason for the request
   * @param {string} [requestData.notes] - Optional additional notes
   * @returns {Promise<Object>} Created PPE request object
   * @throws {Error} If validation fails or request creation fails
   *
   * @example
   * const newRequest = await ppeRequestsApi.createRequest({
   *   ppeTypeId: 5,
   *   size: 'L',
   *   reason: 'Replacement for worn out equipment'
   * });
   */
  createRequest: async (requestData) => {
    const response = await api.post('/ppe/requests', requestData);
    return response.data;
  },

  /**
   * Approve a PPE request (Admin/Manager only)
   *
   * @async
   * @param {number} id - PPE request ID
   * @param {Object} approvalData - Approval data
   * @param {string} [approvalData.notes] - Optional approval notes
   * @returns {Promise<Object>} Updated PPE request object with Approved status
   * @throws {Error} If not authorized, request not found, or not in Pending status
   *
   * @example
   * const approved = await ppeRequestsApi.approveRequest(123, {
   *   notes: 'Approved for immediate fulfillment'
   * });
   */
  approveRequest: async (id, approvalData) => {
    const response = await api.post(`/ppe/requests/${id}/approve`, approvalData);
    return response.data;
  },

  /**
   * Reject a PPE request (Admin/Manager only)
   *
   * @async
   * @param {number} id - PPE request ID
   * @param {Object} rejectionData - Rejection data
   * @param {string} rejectionData.rejectionReason - Mandatory reason for rejection
   * @param {string} [rejectionData.notes] - Optional additional notes
   * @returns {Promise<Object>} Updated PPE request object with Rejected status
   * @throws {Error} If not authorized, request not found, not in Pending status, or rejection reason missing
   *
   * @example
   * const rejected = await ppeRequestsApi.rejectRequest(123, {
   *   rejectionReason: 'Insufficient budget for this period',
   *   notes: 'Can be re-requested next quarter'
   * });
   */
  rejectRequest: async (id, rejectionData) => {
    const response = await api.post(`/ppe/requests/${id}/reject`, rejectionData);
    return response.data;
  },

  /**
   * Fulfill a PPE request by assigning a PPE item (Admin/Manager only)
   *
   * @async
   * @param {number} id - PPE request ID
   * @param {Object} fulfillmentData - Fulfillment data
   * @param {number} fulfillmentData.ppeItemId - ID of the PPE item being assigned
   * @param {string} [fulfillmentData.conditionAtIssue] - Condition of item when issued
   * @param {string} [fulfillmentData.notes] - Optional fulfillment notes
   * @returns {Promise<Object>} Updated PPE request object with Fulfilled status
   * @throws {Error} If not authorized, request not in Approved status, or item not available
   *
   * @example
   * const fulfilled = await ppeRequestsApi.fulfillRequest(123, {
   *   ppeItemId: 456,
   *   conditionAtIssue: 'New',
   *   notes: 'Delivered to employee locker'
   * });
   */
  fulfillRequest: async (id, fulfillmentData) => {
    const response = await api.post(`/ppe/requests/${id}/fulfill`, fulfillmentData);
    return response.data;
  },

  /**
   * Get PPE request statistics (Admin/Manager only)
   *
   * @async
   * @returns {Promise<Object>} Statistics object with counts by status
   * @returns {number} return.totalRequests - Total number of requests
   * @returns {number} return.pendingRequests - Count of pending requests
   * @returns {number} return.approvedRequests - Count of approved requests
   * @returns {number} return.fulfilledRequests - Count of fulfilled requests
   * @returns {number} return.rejectedRequests - Count of rejected requests
   * @returns {number} return.cancelledRequests - Count of cancelled requests
   * @throws {Error} If not authorized or request fails
   *
   * @example
   * const stats = await ppeRequestsApi.getStatistics();
   * console.log(`Pending: ${stats.pendingRequests}`);
   */
  getStatistics: async () => {
    const response = await api.get('/ppe/requests/statistics');
    return response.data;
  }
};

export default ppeRequestsApi;
