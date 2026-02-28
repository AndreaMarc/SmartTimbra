import React, { lazy, Suspense } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import { useAuth } from './context/AuthContext';
import ProtectedRoute from './views/auth/ProtectedRoute';
import Login from './views/auth/Login';
import Layout from './components/layout/Layout';
import ErrorBoundary from './components/layout/ErrorBoundary';

// Employee Components
import EmployeeDashboard from './views/employee/Dashboard';
import EmployeeHistory from './views/employee/History';

// Admin Components
import AdminDashboard from './views/admin/Dashboard';
import UserManagement from './views/admin/UserManagement';
import DepartmentManagement from './views/admin/DepartmentManagement';
import TimeEntriesView from './views/admin/TimeEntriesView';

// Manager Components
import ManagerDashboard from './views/manager/Dashboard';

// Scanner
import ReaderMode from './views/scanner/ReaderMode';

// HR Module Components (Lazy Loaded)
const HRDashboard = lazy(() => import('./views/hr/HRDashboard'));
const HRSettings = lazy(() => import('./views/hr/HRSettings'));
const WorkScheduleList = lazy(() => import('./views/hr/schedules/WorkScheduleList'));
const WorkScheduleForm = lazy(() => import('./views/hr/schedules/WorkScheduleForm'));
const WorkScheduleDetail = lazy(() => import('./views/hr/schedules/WorkScheduleDetail'));
const SitesList = lazy(() => import('./views/hr/sites/SitesList'));
const SiteForm = lazy(() => import('./views/hr/sites/SiteForm'));
const SiteDetail = lazy(() => import('./views/hr/sites/SiteDetail'));
const GroupsList = lazy(() => import('./views/hr/groups/GroupsList'));
const GroupForm = lazy(() => import('./views/hr/groups/GroupForm'));
const GroupDetail = lazy(() => import('./views/hr/groups/GroupDetail'));
const VehiclesList = lazy(() => import('./views/hr/vehicles/VehiclesList'));
const VehiclesGantt = lazy(() => import('./views/hr/vehicles/VehiclesGantt'));
const VehicleForm = lazy(() => import('./views/hr/vehicles/VehicleForm'));
const VehicleDetail = lazy(() => import('./views/hr/vehicles/VehicleDetail'));
const VehicleAssignment = lazy(() => import('./views/hr/vehicles/VehicleAssignment'));
const MaintenanceCalendar = lazy(() => import('./views/hr/vehicles/MaintenanceCalendar'));
const OvertimeDashboard = lazy(() => import('./views/hr/overtime/OvertimeDashboard'));
const OvertimeList = lazy(() => import('./views/hr/overtime/OvertimeList'));
const OvertimeApproval = lazy(() => import('./views/hr/overtime/OvertimeApproval'));
const OvertimeSummary = lazy(() => import('./views/hr/overtime/OvertimeSummary'));
const WorkloadDashboard = lazy(() => import('./views/hr/workload/WorkloadDashboard'));
const AlertsList = lazy(() => import('./views/hr/workload/AlertsList'));
const WorkloadAnalysis = lazy(() => import('./views/hr/workload/WorkloadAnalysis'));
const WorkloadCharts = lazy(() => import('./views/hr/workload/WorkloadCharts'));

// Attendance Components (Lazy Loaded)
const LiveAttendanceDashboard = lazy(() => import('./views/attendance/LiveAttendanceDashboard'));

// Safety Module Components (Lazy Loaded)
const PPEDashboard = lazy(() => import('./views/safety/PPEDashboard'));
const PPETypesList = lazy(() => import('./views/safety/PPETypesList'));
const PPEItemsList = lazy(() => import('./views/safety/PPEItemsList'));
const CertificationDashboard = lazy(() => import('./views/safety/CertificationDashboard'));
const CertificationTypesList = lazy(() => import('./views/safety/CertificationTypesList'));
const EmployeeCertificationsList = lazy(() => import('./views/safety/EmployeeCertificationsList'));

// PPE Advanced Module Components (NEW)
const PPERequestsDashboard = lazy(() => import('./views/safety/PPERequestsDashboard'));
const PPESizeForm = lazy(() => import('./views/safety/PPESizeForm'));
const PPEInventoryDashboard = lazy(() => import('./views/safety/PPEInventoryDashboard'));
const PPEInventoryCharts = lazy(() => import('./views/safety/PPEInventoryCharts'));
const PPEAssignmentForm = lazy(() => import('./views/safety/PPEAssignmentForm'));
const PPEImportEmployees = lazy(() => import('./views/safety/PPEImportEmployees'));
const PPEImportSizes = lazy(() => import('./views/safety/PPEImportSizes'));

// Sprint 1 Modules (Lazy Loaded)
// Module A - Leave Management
const LeaveDashboard = lazy(() => import('./views/leave/LeaveDashboard'));
const LeaveRequestForm = lazy(() => import('./views/leave/LeaveRequestForm'));
const LeaveRequestsList = lazy(() => import('./views/leave/LeaveRequestsList'));
const LeaveLowBalanceList = lazy(() => import('./views/leave/LeaveLowBalanceList'));
const LeaveCalendar = lazy(() => import('./views/leave/LeaveCalendar'));

// Module E - Project Management
const ProjectDashboard = lazy(() => import('./views/project/ProjectDashboard'));
const ProjectForm = lazy(() => import('./views/project/ProjectForm'));

// Module B - Reporting and BI
const ReportDashboard = lazy(() => import('./views/report/ReportDashboard'));

// Module C - Document Management
const DocumentManager = lazy(() => import('./views/document/DocumentManager'));

// Module D - Training and Skills
const TrainingDashboard = lazy(() => import('./views/training/TrainingDashboard'));

// Notifications Page
const Notifications = lazy(() => import('./pages/Notifications'));

import './App.css';

// Loading fallback component
const LoadingFallback = () => (
  <div style={{
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
    height: '100vh',
    fontSize: '18px',
    color: '#6b7280'
  }}>
    <div>Caricamento...</div>
  </div>
);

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
    <ErrorBoundary>
      <AuthProvider>
        <Router>
          <Suspense fallback={<LoadingFallback />}>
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
            path="/hr/vehicles/gantt"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <VehiclesGantt />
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

          {/* Live Attendance Dashboard (Admin & Manager) */}
          <Route
            path="/attendance/live"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <LiveAttendanceDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Safety Module Routes (Admin & Manager) */}
          {/* PPE Management */}
          <Route
            path="/safety/ppe"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <PPEDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/ppe/types"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <PPETypesList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/ppe/items"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <PPEItemsList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/ppe/items/:itemId/assign"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <PPEAssignmentForm />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* PPE Advanced Module - NEW */}
          <Route
            path="/safety/ppe/requests"
            element={
              <ProtectedRoute>
                <Layout>
                  <PPERequestsDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/ppe/sizes"
            element={
              <ProtectedRoute>
                <Layout>
                  <PPESizeForm />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/ppe/inventory"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <PPEInventoryDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/ppe/charts"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <PPEInventoryCharts />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/ppe/import/employees"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <Layout>
                  <PPEImportEmployees />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/ppe/import/sizes"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <PPEImportSizes />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Certification Management */}
          <Route
            path="/safety/certifications/dashboard"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <CertificationDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/certifications/types"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <CertificationTypesList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/safety/certifications"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <EmployeeCertificationsList />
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

          {/* Sprint 1 Module Routes */}
          {/* Module A - Leave Management (All Employees) */}
          <Route
            path="/leave"
            element={
              <ProtectedRoute>
                <Layout>
                  <LeaveDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/leave/request"
            element={
              <ProtectedRoute>
                <Layout>
                  <LeaveRequestForm />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/leave/requests"
            element={
              <ProtectedRoute>
                <Layout>
                  <LeaveRequestsList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/leave/low-balance"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <LeaveLowBalanceList />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/leave/calendar"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <LeaveCalendar />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Module E - Project Management (Admin & Manager) */}
          <Route
            path="/projects"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <ProjectDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/projects/new"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <ProjectForm />
                </Layout>
              </ProtectedRoute>
            }
          />
          <Route
            path="/projects/:id"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <ProjectForm />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Module B - Reporting and BI (Admin & Manager) */}
          <Route
            path="/reports"
            element={
              <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                <Layout>
                  <ReportDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Module C - Document Management (All Employees) */}
          <Route
            path="/documents"
            element={
              <ProtectedRoute>
                <Layout>
                  <DocumentManager />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Module D - Training and Skills (All Employees) */}
          <Route
            path="/training"
            element={
              <ProtectedRoute>
                <Layout>
                  <TrainingDashboard />
                </Layout>
              </ProtectedRoute>
            }
          />

          {/* Notifications Page (All Authenticated Users) */}
          <Route
            path="/notifications"
            element={
              <ProtectedRoute>
                <Layout>
                  <Notifications />
                </Layout>
              </ProtectedRoute>
            }
          />

          <Route path="*" element={<Navigate to="/" replace />} />
            </Routes>
          </Suspense>
        </Router>
      </AuthProvider>
    </ErrorBoundary>
  );
}

export default App;
