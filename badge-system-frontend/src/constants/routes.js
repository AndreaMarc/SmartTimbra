// Application Routes Constants

export const ROUTES = {
  // Auth
  LOGIN: '/login',
  UNAUTHORIZED: '/unauthorized',

  // Employee
  EMPLOYEE_DASHBOARD: '/employee',
  EMPLOYEE_HISTORY: '/employee/history',

  // Admin
  ADMIN_DASHBOARD: '/admin',
  ADMIN_USERS: '/admin/users',
  ADMIN_DEPARTMENTS: '/admin/departments',
  ADMIN_TIME_ENTRIES: '/admin/timeentries',

  // Manager
  MANAGER_DASHBOARD: '/manager',

  // Scanner
  SCANNER: '/scanner',

  // HR Module
  HR_DASHBOARD: '/hr',
  HR_SETTINGS: '/hr/settings',

  // Work Schedules
  HR_SCHEDULES: '/hr/schedules',
  HR_SCHEDULES_NEW: '/hr/schedules/new',
  HR_SCHEDULES_DETAIL: '/hr/schedules/:id',
  HR_SCHEDULES_EDIT: '/hr/schedules/:id/edit',

  // Sites
  HR_SITES: '/hr/sites',
  HR_SITES_NEW: '/hr/sites/new',
  HR_SITES_DETAIL: '/hr/sites/:id',
  HR_SITES_EDIT: '/hr/sites/:id/edit',

  // Groups
  HR_GROUPS: '/hr/groups',
  HR_GROUPS_NEW: '/hr/groups/new',
  HR_GROUPS_DETAIL: '/hr/groups/:id',
  HR_GROUPS_EDIT: '/hr/groups/:id/edit',

  // Vehicles
  HR_VEHICLES: '/hr/vehicles',
  HR_VEHICLES_NEW: '/hr/vehicles/new',
  HR_VEHICLES_DETAIL: '/hr/vehicles/:id',
  HR_VEHICLES_EDIT: '/hr/vehicles/:id/edit',
  HR_VEHICLES_ASSIGN: '/hr/vehicles/:id/assign',
  HR_VEHICLES_CALENDAR: '/hr/vehicles/calendar',

  // Overtime
  HR_OVERTIME: '/hr/overtime',
  HR_OVERTIME_LIST: '/hr/overtime/list',
  HR_OVERTIME_APPROVAL: '/hr/overtime/approval',
  HR_OVERTIME_SUMMARY: '/hr/overtime/summary',

  // Workload
  HR_WORKLOAD: '/hr/workload',
  HR_WORKLOAD_ALERTS: '/hr/workload/alerts',
  HR_WORKLOAD_ANALYSIS: '/hr/workload/analysis',
  HR_WORKLOAD_CHARTS: '/hr/workload/charts',
};

// Helper functions
export const buildRoute = (route, params = {}) => {
  let path = route;
  Object.entries(params).forEach(([key, value]) => {
    path = path.replace(`:${key}`, value);
  });
  return path;
};

// Example: buildRoute(ROUTES.HR_SCHEDULES_DETAIL, { id: 123 }) => '/hr/schedules/123'
