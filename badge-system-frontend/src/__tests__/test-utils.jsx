import { render } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { AuthProvider } from '../context/AuthContext';

/**
 * Render component with React Router
 */
export function renderWithRouter(ui, options) {
  return render(ui, { wrapper: BrowserRouter, ...options });
}

/**
 * Render component with AuthContext and React Router
 */
export function renderWithAuth(ui, options) {
  return render(
    <AuthProvider>
      <BrowserRouter>{ui}</BrowserRouter>
    </AuthProvider>,
    options
  );
}

/**
 * Mock localStorage for testing
 */
export function mockLocalStorage() {
  const storage = {};

  return {
    getItem: (key) => storage[key] || null,
    setItem: (key, value) => {
      storage[key] = value.toString();
    },
    removeItem: (key) => {
      delete storage[key];
    },
    clear: () => {
      Object.keys(storage).forEach(key => delete storage[key]);
    },
  };
}

/**
 * Mock successful API response
 */
export function mockApiSuccess(data) {
  return Promise.resolve({ data });
}

/**
 * Mock API error response
 */
export function mockApiError(message, status = 400) {
  return Promise.reject({ response: { data: { message }, status } });
}

// Re-export everything from @testing-library/react
export * from '@testing-library/react';
