import api from './api';

export const timeEntriesService = {
  async createTimeEntry(entryData) {
    const response = await api.post('/time-entries', entryData);
    return response.data;
  },

  async scanBadge(entryData) {
    const response = await api.post('/time-entries/scan', entryData);
    return response.data;
  },

  async getMyTimeEntries(startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get('/time-entries/my', { params });
    return response.data;
  },

  async getMyLastTimeEntry() {
    const response = await api.get('/time-entries/my/last');
    return response.data;
  },

  async getUserTimeEntries(userId, startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get(`/time-entries/user/${userId}`, { params });
    return response.data;
  },

  async getAllTimeEntries(startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get('/time-entries', { params });
    return response.data;
  },

  async getMyWorkSessions(startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get('/time-entries/my/sessions', { params });
    return response.data;
  },

  async getUserWorkSessions(userId, startDate, endDate) {
    const params = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;

    const response = await api.get(`/time-entries/user/${userId}/sessions`, {
      params,
    });
    return response.data;
  },
};
