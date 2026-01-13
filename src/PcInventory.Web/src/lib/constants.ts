// API Configuration
export const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

// LocalStorage Keys
export const STORAGE_KEYS = {
  TOKEN: 'token',
  USER: 'user',
} as const;

// Routes
export const ROUTES = {
  LOGIN: '/login',
  REGISTER: '/register',
  COMPUTERS: '/computers',
  CATALOGS: {
    RAMS: '/catalogs/rams',
    GPUS: '/catalogs/gpus',
    PROCESSORS: '/catalogs/processors',
    STORAGES: '/catalogs/storages',
    PSUS: '/catalogs/psus',
    MAINBOARDS: '/catalogs/mainboards',
  },
} as const;

// Roles
export const ROLES = {
  ADMIN: 'Admin',
  USER: 'User',
} as const;

// Weight Units
export const WEIGHT_UNITS = [
  { label: 'kg', value: 'kg' },
  { label: 'lb', value: 'lb' },
] as const;

// Password Requirements
export const PASSWORD_REQUIREMENTS = {
  MIN_LENGTH: 8,
  REQUIRE_UPPERCASE: true,
  REQUIRE_LOWERCASE: true,
  REQUIRE_DIGIT: true,
  REQUIRE_SPECIAL_CHAR: true,
} as const;

// Error Messages
export const ERROR_MESSAGES = {
  GENERIC: 'An unexpected error occurred',
  NETWORK: 'Network error. Please check your connection.',
  UNAUTHORIZED: 'Session expired. Please login again.',
  FORBIDDEN: 'You do not have permission to perform this action.',
  NOT_FOUND: 'Resource not found.',
  VALIDATION: 'Please check the form for errors.',
  PASSWORD_MISMATCH: 'Passwords do not match',
  PASSWORD_REQUIREMENTS: 'Password must be at least 8 characters and contain uppercase, lowercase, number, and special character',
  LOAD_FAILED: 'Failed to load data',
  SAVE_FAILED: 'Failed to save data',
} as const;

// Success Messages
export const SUCCESS_MESSAGES = {
  PASSWORD_CHANGED: 'Password changed successfully',
  COMPUTER_CREATED: 'Computer created successfully',
  COMPUTER_UPDATED: 'Computer updated successfully',
  SAVED: 'Changes saved successfully',
} as const;

// Pagination Defaults
export const PAGINATION = {
  DEFAULT_PAGE_SIZE: 10,
  PAGE_SIZE_OPTIONS: [10, 25, 50] as number[],
};

// Query Keys for TanStack Query
export const QUERY_KEYS = {
  COMPUTERS: 'computers',
  RAMS: 'rams',
  GPUS: 'gpus',
  PROCESSORS: 'processors',
  STORAGES: 'storages',
  PSUS: 'psus',
  MAINBOARDS: 'mainboards',
  LOOKUPS: 'lookups',
} as const;
