import api from './api';

export const badgesService = {
  async createPhysicalBadge(userId, badgeCode) {
    const response = await api.post('/badges/physical', { userId, badgeCode });
    return response.data;
  },

  async getUserPhysicalBadges(userId) {
    const response = await api.get(`/badges/physical/user/${userId}`);
    return response.data;
  },

  async getAllPhysicalBadges() {
    const response = await api.get('/badges/physical');
    return response.data;
  },

  async lookupBadge(badgeCode) {
    const response = await api.get(`/badges/lookup/${badgeCode}`);
    return response.data;
  },

  async deactivatePhysicalBadge(badgeId) {
    const response = await api.delete(`/badges/physical/${badgeId}`);
    return response.data;
  },

  async scanBadge(badgeCode, badgeType, deviceInfo) {
    const response = await api.post('/timeentries/scan', {
      badgeCode,
      badgeType,
      deviceInfo,
    });
    return response.data;
  },
};
