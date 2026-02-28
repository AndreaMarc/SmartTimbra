import api from './api';

/**
 * Training and Skills Service
 * API methods for training management and competency tracking
 */
export const trainingService = {
  // Dashboard
  getDashboard: async () => {
    const response = await api.get(`/training/dashboard`);
    return response.data;
  },

  // Courses
  getAllCourses: async (includeInactive = false) => {
    const response = await api.get(`/training/courses`, {
      params: { includeInactive }
    });
    return response.data;
  },

  getCourseById: async (id) => {
    const response = await api.get(`/training/courses/${id}`);
    return response.data;
  },

  createCourse: async (data) => {
    const response = await api.post(`/training/courses`, data);
    return response.data;
  },

  updateCourse: async (id, data) => {
    const response = await api.put(`/training/courses/${id}`, data);
    return response.data;
  },

  deleteCourse: async (id) => {
    await api.delete(`/training/courses/${id}`);
  },

  // Training Sessions
  getAllTrainingSessions: async (status = null, fromDate = null, toDate = null) => {
    const response = await api.get(`/training/sessions`, {
      params: { status, fromDate, toDate }
    });
    return response.data;
  },

  getAllTrainings: async (status = null, fromDate = null, toDate = null) => {
    const response = await api.get(`/training/sessions`, {
      params: { status, fromDate, toDate }
    });
    return response.data;
  },

  getTrainingById: async (id) => {
    const response = await api.get(`/training/sessions/${id}`);
    return response.data;
  },

  createTraining: async (data) => {
    const response = await api.post(`/training/sessions`, data);
    return response.data;
  },

  updateTraining: async (id, data) => {
    const response = await api.put(`/training/sessions/${id}`, data);
    return response.data;
  },

  deleteTraining: async (id) => {
    await api.delete(`/training/sessions/${id}`);
  },

  // Enrollment and Participation
  enrollParticipant: async (trainingId, userId, notes = null) => {
    const response = await api.post(`/training/enroll`, {
      trainingId,
      userId,
      notes
    });
    return response.data;
  },

  recordAttendance: async (participantId, isAttended, attendancePercentage = null) => {
    const response = await api.post(`/training/participants/${participantId}/attendance`, {
      isAttended,
      attendancePercentage
    });
    return response.data;
  },

  recordCompletion: async (participantId, completionData) => {
    const response = await api.post(`/training/participants/${participantId}/completion`, completionData);
    return response.data;
  },

  rateTraining: async (participantId, rating, feedback = null) => {
    const response = await api.post(`/training/participants/${participantId}/rating`, {
      rating,
      feedback
    });
    return response.data;
  },

  // Skills
  getAllSkills: async (includeInactive = false) => {
    const response = await api.get(`/training/skills`, {
      params: { includeInactive }
    });
    return response.data;
  },

  getSkillById: async (id) => {
    const response = await api.get(`/training/skills/${id}`);
    return response.data;
  },

  createSkill: async (data) => {
    const response = await api.post(`/training/skills`, data);
    return response.data;
  },

  // My Enrollments and Skills
  getMyEnrollments: async () => {
    // Get enrollments for current user - returns empty array for now
    // TODO: Implement proper endpoint in backend
    return [];
  },

  getMySkills: async () => {
    // Get skills for current user - returns empty array for now
    // TODO: Implement proper endpoint in backend
    return [];
  },

  enrollInTraining: async (trainingId) => {
    // Get current user ID from localStorage
    const user = JSON.parse(localStorage.getItem('user') || '{}');
    const response = await api.post(`/training/enroll`, {
      trainingId,
      userId: user.id
    });
    return response.data;
  },

  // Helper functions
  formatDuration: (hours) => {
    if (hours < 1) {
      return `${Math.round(hours * 60)} minuti`;
    } else if (hours === 1) {
      return '1 ora';
    } else if (hours < 8) {
      return `${hours} ore`;
    } else {
      const days = Math.floor(hours / 8);
      const remainingHours = hours % 8;
      if (remainingHours === 0) {
        return `${days} ${days === 1 ? 'giorno' : 'giorni'}`;
      } else {
        return `${days}g ${remainingHours}h`;
      }
    }
  },

  getStatusBadgeColor: (status) => {
    const colors = {
      'Planned': 'info',
      'InProgress': 'warning',
      'Completed': 'success',
      'Cancelled': 'danger'
    };
    return colors[status] || 'secondary';
  },

  getProficiencyColor: (level) => {
    const colors = {
      'Beginner': '#94a3b8',
      'Intermediate': '#3b82f6',
      'Advanced': '#10b981',
      'Expert': '#f59e0b'
    };
    return colors[level] || '#94a3b8';
  }
};
