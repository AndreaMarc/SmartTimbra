import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import { useAuth } from './context/AuthContext';
import ProtectedRoute from './components/Auth/ProtectedRoute';
import Login from './components/Auth/Login';
import Layout from './components/Common/Layout';

// Employee Components
import EmployeeDashboard from './components/Employee/Dashboard';
import EmployeeHistory from './components/Employee/History';

// Admin Components
import AdminDashboard from './components/Admin/Dashboard';
import UserManagement from './components/Admin/UserManagement';
import DepartmentManagement from './components/Admin/DepartmentManagement';
import TimeEntriesView from './components/Admin/TimeEntriesView';

// Manager Components
import ManagerDashboard from './components/Manager/Dashboard';

// Scanner
import ReaderMode from './components/Scanner/ReaderMode';

// HR Module Components
import HRDashboard from './components/hr/HRDashboard';
import HRSettings from './components/hr/HRSettings';
import WorkScheduleList from './components/hr/WorkSchedules/WorkScheduleList';
import WorkScheduleForm from './components/hr/WorkSchedules/WorkScheduleForm';
import WorkScheduleDetail from './components/hr/WorkSchedules/WorkScheduleDetail';
import SitesList from './components/hr/Sites/SitesList';
import SiteForm from './components/hr/Sites/SiteForm';
import SiteDetail from './components/hr/Sites/SiteDetail';
import GroupsList from './components/hr/Groups/GroupsList';
import GroupForm from './components/hr/Groups/GroupForm';
import GroupDetail from './components/hr/Groups/GroupDetail';
import VehiclesList from './components/hr/Vehicles/VehiclesList';
import VehicleForm from './components/hr/Vehicles/VehicleForm';
import VehicleDetail from './components/hr/Vehicles/VehicleDetail';
import VehicleAssignment from './components/hr/Vehicles/VehicleAssignment';
import MaintenanceCalendar from './components/hr/Vehicles/MaintenanceCalendar';
import OvertimeDashboard from './components/hr/Overtime/OvertimeDashboard';
import OvertimeList from './components/hr/Overtime/OvertimeList';
import OvertimeApproval from './components/hr/Overtime/OvertimeApproval';
import OvertimeSummary from './components/hr/Overtime/OvertimeSummary';
import WorkloadDashboard from './components/hr/Workload/WorkloadDashboard';
import AlertsList from './components/hr/Workload/AlertsList';
import WorkloadAnalysis from './components/hr/Workload/WorkloadAnalysis';
import WorkloadCharts from './components/hr/Workload/WorkloadCharts';

import './App.css';

const Unauthorized = () => (
  <div className="placeholder">
    <h2>Accesso Negato</h2>
    <p>Non hai i permessi per accedere a questa pagina</p>
  </div>
);

// Dashboard Switcher - redirect based on role
const DashboardRedirect = () => {
  const { user } = useAuth();

  if (!user) return <Navigate to="/login" replace />;

  if (user.role === 'Admin') {
    return <Navigate to="/admin" replace />;
  } else if (user.role === 'Manager') {
    return <Navigate to="/manager" replace />;
  } else {
    return <Navigate to="/employee" replace />;
  }
};

function App() {
  return (
    <AuthProvider>
      <Router>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route path="/unauthorized" element={<Unauthorized />} />

          {/* Root - Redirect to role-based dashboard */}
          <Route path="/" element={<DashboardRedirect />} />

          {/* Employee Routes */}
          <Route
            path="/employee"
            element={
              <ProtectedRoute>
                <Layout>
                  <EmployeeDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/employee/history"
            element={
              <ProtectedRoute>
                <Layout>
                  <EmployeeHistory />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Admin Routes */}
          <Route
            path="/admin"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <AdminDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/admin/users"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <UserManagement />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/admin/departments"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <DepartmentManagement />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/admin/timeentries"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <TimeEntriesView />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Manager Routes */}
          <Route
            path="/manager"
            element={
              <ProtectedRoute allowedRoles={['Manager', 'Admin']}>
                <Layout>
                  <ManagerDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* HR Module Routes (Admin & Manager) */}
          <Route
            path="/hr"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <HRDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/settings"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <HRSettings />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Work Schedules */}
          <Route
            path="/hr/schedules"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <WorkScheduleList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/schedules/new"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <WorkScheduleForm />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/schedules/:id"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <WorkScheduleDetail />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/schedules/:id/edit"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <WorkScheduleForm />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Sites */}
          <Route
            path="/hr/sites"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <SitesList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/sites/new"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <SiteForm />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/sites/:id"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <SiteDetail />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/sites/:id/edit"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <SiteForm />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Groups */}
          <Route
            path="/hr/groups"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <GroupsList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/groups/new"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <GroupForm />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/groups/:id"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <GroupDetail />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/groups/:id/edit"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <GroupForm />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Vehicles */}
          <Route
            path="/hr/vehicles"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <VehiclesList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/vehicles/new"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <VehicleForm />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/vehicles/calendar"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <MaintenanceCalendar />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/vehicles/:id"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <VehicleDetail />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/vehicles/:id/edit"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <VehicleForm />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/vehicles/:id/assign"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <VehicleAssignment />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Overtime */}
          <Route
            path="/hr/overtime"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <OvertimeDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/overtime/list"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <OvertimeList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/overtime/approval"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <OvertimeApproval />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/overtime/summary"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <OvertimeSummary />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Workload */}
          <Route
            path="/hr/workload"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <WorkloadDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/workload/alerts"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <AlertsList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/workload/analysis"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <WorkloadAnalysis />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/hr/workload/charts"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <WorkloadCharts />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Scanner (All Roles) */}
          <Route
            path="/scanner"
            element={
              <ProtectedRoute>
                <Layout>
                  <ReaderMode />
                </Layout>
              </ProtectedRoute>
            }
          />

          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </Router>
    </AuthProvider>
  );
}

export default App;
