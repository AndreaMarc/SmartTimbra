// Color Palette Constants

export const COLORS = {
  // Status Colors
  SUCCESS: '#10b981',
  WARNING: '#f59e0b',
  ERROR: '#ef4444',
  INFO: '#3b82f6',

  // Workload Colors
  OVERWORKED: '#ef4444',
  BALANCED: '#10b981',
  UNDERWORKED: '#f59e0b',

  // Primary Colors
  PRIMARY: '#4f46e5',
  SECONDARY: '#8b5cf6',

  // Neutral Colors
  GRAY_50: '#f9fafb',
  GRAY_100: '#f3f4f6',
  GRAY_200: '#e5e7eb',
  GRAY_300: '#d1d5db',
  GRAY_400: '#9ca3af',
  GRAY_500: '#6b7280',
  GRAY_600: '#4b5563',
  GRAY_700: '#374151',
  GRAY_800: '#1f2937',
  GRAY_900: '#111827',

  // Semantic Colors
  TEXT_PRIMARY: '#1a1a1a',
  TEXT_SECONDARY: '#666',
  BORDER: '#e5e7eb',
  BACKGROUND: '#ffffff',
};

export const STATUS_COLORS = {
  pending: COLORS.WARNING,
  approved: COLORS.SUCCESS,
  rejected: COLORS.ERROR,
  critical: COLORS.ERROR,
  warning: COLORS.WARNING,
  info: COLORS.INFO,
  active: COLORS.WARNING,
  resolved: COLORS.SUCCESS,
};

export const WORKLOAD_BAR_COLORS = {
  CRITICAL: '#ef4444',    // >= 110%
  GOOD: '#10b981',        // 90-109%
  MODERATE: '#f59e0b',    // 70-89%
  LOW: '#3b82f6',         // < 70%
};

export const getWorkloadColor = (percentage) => {
  if (percentage >= 110) return WORKLOAD_BAR_COLORS.CRITICAL;
  if (percentage >= 90) return WORKLOAD_BAR_COLORS.GOOD;
  if (percentage >= 70) return WORKLOAD_BAR_COLORS.MODERATE;
  return WORKLOAD_BAR_COLORS.LOW;
};

export const CHART_COLORS = {
  PRIMARY: '#4f46e5',
  SECONDARY: '#8b5cf6',
  SUCCESS: '#10b981',
  WARNING: '#f59e0b',
  ERROR: '#ef4444',
  INFO: '#3b82f6',
};
