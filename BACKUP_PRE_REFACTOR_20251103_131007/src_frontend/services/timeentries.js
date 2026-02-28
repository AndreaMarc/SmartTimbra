import api from './api';

export const timeEntriesService = {
  async createTimeEntry(entryData) {
    const response = await api.post('/timeentries', entryData);
    return response.data;
  },

  async scanBadge(entryData) {
    const response = await api.post('/timeentries/scan', entryData);
    return response.data;
  },

  async getMyTimeEntries(startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get('/timeentries/my', { params });
    return response.data;
  },

  async getMyLastTimeEntry() {
    const response = await api.get('/timeentries/my/last');
    return response.data;
  },

  async getUserTimeEntries(userId, startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get(`/timeentries/user/${userId}`, { params });
    return response.data;
  },

  async getAllTimeEntries(startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get('/timeentries', { params });
    return response.data;
  },

  async getMyWorkSessions(startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get('/timeentries/my/sessions', { params });
    return response.data;
  },

  async getUserWorkSessions(userId, startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get(`/timeentries/user/${userId}/sessions`, {
      params,
    });
    return response.data;
  },
};
