import api from '../api';

const ppeNotificationsApi = {
  // Get my notifications
  getMyNotifications: async (unreadOnly = false, limit = null) => {
    const params = {};
    if (unreadOnly) params.unreadOnly = true;
    if (limit) params.limit = limit;
    const response = await api.get('/ppe/notifications/my', { params });
    return response.data;
  },

  // Get notification summary
  getSummary: async () => {
    const response = await api.get('/ppe/notifications/summary');
    return response.data;
  },

  // Get user notifications (Admin/Manager)
  getUserNotifications: async (userId, unreadOnly = false, limit = null) => {
    const params = {};
    if (unreadOnly) params.unreadOnly = true;
    if (limit) params.limit = limit;
    const response = await api.get(`/ppe/notifications/user/${userId}`, { params });
    return response.data;
  },

  // Mark as read
  markAsRead: async (id) => {
    const response = await api.post(`/ppe/notifications/${id}/read`);
    return response.data;
  },

  // Mark all as read
  markAllAsRead: async () => {
    const response = await api.post('/ppe/notifications/read-all');
    return response.data;
  },

  // Delete notification
  deleteNotification: async (id) => {
    const response = await api.delete(`/ppe/notifications/${id}`);
    return response.data;
  }
};

export default ppeNotificationsApi;
