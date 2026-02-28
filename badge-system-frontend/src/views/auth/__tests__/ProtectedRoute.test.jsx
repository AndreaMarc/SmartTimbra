import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import ProtectedRoute from '../ProtectedRoute';
import { AuthContext } from '../../../context/AuthContext';

describe('ProtectedRoute', () => {
  const TestComponent = () => <div>Protected Content</div>;

  const renderWithAuth = (authContextValue, initialRoute = '/') => {
    return render(
      <AuthContext.Provider value={authContextValue}>
        <MemoryRouter initialEntries={[initialRoute]}>
          <Routes>
            <Route
              path="/"
              element={
                <ProtectedRoute>
                  <TestComponent />
                </ProtectedRoute>
              }
            />
            <Route path="/login" element={<div>Login Page</div>} />
            <Route path="/unauthorized" element={<div>Unauthorized Page</div>} />
          </Routes>
        </MemoryRouter>
      </AuthContext.Provider>
    );
  };

  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('Loading state', () => {
    it('should show loading indicator when loading', () => {
      const authContextValue = {
        user: null,
        loading: true,
        login: vi.fn(),
        logout: vi.fn(),
        updateUser: vi.fn(),
        isAuthenticated: false,
      };

      renderWithAuth(authContextValue);

      expect(screen.getByText('Caricamento...')).toBeInTheDocument();
      expect(screen.queryByText('Protected Content')).not.toBeInTheDocument();
    });
  });

  describe('Authentication', () => {
    it('should render children when user is authenticated', () => {
      const authContextValue = {
        user: { id: 1, username: 'admin', role: 'Admin' },
        loading: false,
        login: vi.fn(),
        logout: vi.fn(),
        updateUser: vi.fn(),
        isAuthenticated: true,
      };

      renderWithAuth(authContextValue);

      expect(screen.getByText('Protected Content')).toBeInTheDocument();
      expect(screen.queryByText('Login Page')).not.toBeInTheDocument();
    });

    it('should redirect to login when user is not authenticated', () => {
      const authContextValue = {
        user: null,
        loading: false,
        login: vi.fn(),
        logout: vi.fn(),
        updateUser: vi.fn(),
        isAuthenticated: false,
      };

      renderWithAuth(authContextValue);

      expect(screen.getByText('Login Page')).toBeInTheDocument();
      expect(screen.queryByText('Protected Content')).not.toBeInTheDocument();
    });
  });

  describe('Role-based authorization', () => {
    it('should render children when user has allowed role', () => {
      const authContextValue = {
        user: { id: 1, username: 'admin', role: 'Admin' },
        loading: false,
        login: vi.fn(),
        logout: vi.fn(),
        updateUser: vi.fn(),
        isAuthenticated: true,
      };

      render(
        <AuthContext.Provider value={authContextValue}>
          <MemoryRouter initialEntries={['/']}>
            <Routes>
              <Route
                path="/"
                element={
                  <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                    <TestComponent />
                  </ProtectedRoute>
                }
              />
              <Route path="/unauthorized" element={<div>Unauthorized Page</div>} />
            </Routes>
          </MemoryRouter>
        </AuthContext.Provider>
      );

      expect(screen.getByText('Protected Content')).toBeInTheDocument();
      expect(screen.queryByText('Unauthorized Page')).not.toBeInTheDocument();
    });

    it('should redirect to unauthorized when user role is not allowed', () => {
      const authContextValue = {
        user: { id: 3, username: 'employee', role: 'Employee' },
        loading: false,
        login: vi.fn(),
        logout: vi.fn(),
        updateUser: vi.fn(),
        isAuthenticated: true,
      };

      render(
        <AuthContext.Provider value={authContextValue}>
          <MemoryRouter initialEntries={['/']}>
            <Routes>
              <Route
                path="/"
                element={
                  <ProtectedRoute allowedRoles={['Admin', 'Manager']}>
                    <TestComponent />
                  </ProtectedRoute>
                }
              />
              <Route path="/unauthorized" element={<div>Unauthorized Page</div>} />
            </Routes>
          </MemoryRouter>
        </AuthContext.Provider>
      );

      expect(screen.getByText('Unauthorized Page')).toBeInTheDocument();
      expect(screen.queryByText('Protected Content')).not.toBeInTheDocument();
    });

    it('should allow access when no role restrictions (allowedRoles undefined)', () => {
      const authContextValue = {
        user: { id: 3, username: 'employee', role: 'Employee' },
        loading: false,
        login: vi.fn(),
        logout: vi.fn(),
        updateUser: vi.fn(),
        isAuthenticated: true,
      };

      renderWithAuth(authContextValue);

      expect(screen.getByText('Protected Content')).toBeInTheDocument();
    });
  });

  describe('Edge cases', () => {
    it('should handle empty allowedRoles array', () => {
      const authContextValue = {
        user: { id: 1, username: 'admin', role: 'Admin' },
        loading: false,
        login: vi.fn(),
        logout: vi.fn(),
        updateUser: vi.fn(),
        isAuthenticated: true,
      };

      render(
        <AuthContext.Provider value={authContextValue}>
          <MemoryRouter initialEntries={['/']}>
            <Routes>
              <Route
                path="/"
                element={
                  <ProtectedRoute allowedRoles={[]}>
                    <TestComponent />
                  </ProtectedRoute>
                }
              />
              <Route path="/unauthorized" element={<div>Unauthorized Page</div>} />
            </Routes>
          </MemoryRouter>
        </AuthContext.Provider>
      );

      expect(screen.getByText('Unauthorized Page')).toBeInTheDocument();
    });

    it('should handle single allowed role', () => {
      const authContextValue = {
        user: { id: 1, username: 'admin', role: 'Admin' },
        loading: false,
        login: vi.fn(),
        logout: vi.fn(),
        updateUser: vi.fn(),
        isAuthenticated: true,
      };

      render(
        <AuthContext.Provider value={authContextValue}>
          <MemoryRouter initialEntries={['/']}>
            <Routes>
              <Route
                path="/"
                element={
                  <ProtectedRoute allowedRoles={['Admin']}>
                    <TestComponent />
                  </ProtectedRoute>
                }
              />
              <Route path="/unauthorized" element={<div>Unauthorized Page</div>} />
            </Routes>
          </MemoryRouter>
        </AuthContext.Provider>
      );

      expect(screen.getByText('Protected Content')).toBeInTheDocument();
    });
  });
});
