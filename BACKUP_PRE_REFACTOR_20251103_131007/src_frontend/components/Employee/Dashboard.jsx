import React from 'react';
import TimeEntry from './TimeEntry';
import BadgeCard from './BadgeCard';
import './Dashboard.css';

const Dashboard = () => {
  return (
    <div className="employee-dashboard">
      <div className="dashboard-grid">
        <div className="dashboard-section">
          <TimeEntry />
        </div>
        <div className="dashboard-section">
          <BadgeCard />
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
