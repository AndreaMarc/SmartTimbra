import React, { useState, useEffect } from 'react';
import { attendanceService } from '../../services/attendanceService';
import { usePolling } from '../../hooks/usePolling';
import './ActivityTimeline.css';

function ActivityTimeline({ departmentId = null }) {
  const [activities, setActivities] = useState([]);
  const [loading, setLoading] = useState(true);

  // Fetch activities
  const fetchActivities = async () => {
    try {
      const data = await attendanceService.getRecentActivity(20, departmentId);
      setActivities(data);
      setLoading(false);
    } catch (error) {
      console.error('Error loading activity timeline:', error);
      setLoading(false);
    }
  };

  // Initial fetch
  useEffect(() => {
    fetchActivities();
  }, [departmentId]);

  // Auto-refresh every 30 seconds
  usePolling(fetchActivities, 30000, true);

  // Format timestamp
  const formatTime = (timestamp) => {
    const date = new Date(timestamp);
    return date.toLocaleTimeString('it-IT', {
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  // Get icon for activity type
  const getActivityIcon = (type) => {
    return type === 'Entry' ? '🟢' : '🔴';
  };

  // Get label for activity type
  const getActivityLabel = (type) => {
    return type === 'Entry' ? 'Entrata' : 'Uscita';
  };

  return (
    <div className="activity-timeline">
      <h3 className="timeline-header">
        ⏱️ Attività Recenti
      </h3>
      <div className="timeline-content">
        {loading ? (
          <div className="timeline-loading">
            <p>Caricamento...</p>
          </div>
        ) : activities.length === 0 ? (
          <div className="timeline-empty">
            <p>Nessuna attività recente</p>
            <small>Le timbrature appariranno qui</small>
          </div>
        ) : (
          <div className="timeline-list">
            {activities.map((activity) => (
              <div key={activity.timeEntryId} className={`timeline-item ${activity.type.toLowerCase()}`}>
                <div className="timeline-icon">
                  {getActivityIcon(activity.type)}
                </div>
                <div className="timeline-content-item">
                  <div className="timeline-main">
                    <span className="timeline-user">{activity.userName}</span>
                    <span className="timeline-badge">{getActivityLabel(activity.type)}</span>
                  </div>
                  <div className="timeline-meta">
                    {activity.departmentName && (
                      <span className="timeline-dept">{activity.departmentName}</span>
                    )}
                    <span className="timeline-time">{formatTime(activity.timestamp)}</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}

export default ActivityTimeline;
