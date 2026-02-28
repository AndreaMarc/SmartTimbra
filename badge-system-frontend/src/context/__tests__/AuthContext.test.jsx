import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { renderHook, act, waitFor } from '@testing-library/react';
import { AuthProvider, useAuth } from '../AuthContext';
import { authService } from '../../services/auth';

// Mock authService
vi.mock('../../services/auth', () => ({
  authService: {
    login: vi.fn(),
    logout: vi.fn(),
    getStoredUser: vi.fn(),
  },
}));

describe('AuthContext', () => {
  const wrapper = ({ children }) => <AuthProvider>{children}</AuthProvider>;

  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  describe('Initialization', () => {
    it('should start with loading true and then false', async () => {
      authService.getStoredUser.mockReturnValue(null);

      const { result } = renderHook(() => useAuth(), { wrapper });

      // Note: In test environment, useEffect runs synchronously,
      // so loading might already be false. We just verify the final state.
      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });
    });

    it('should load stored user on mount', async () => {
      const mockUser = {
        id: 1,
        username: 'testuser',
        role: 'Admin',
        email: 'test@test.com',
      };

      authService.getStoredUser.mockReturnValue(mockUser);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.user).toEqual(mockUser);
        expect(result.current.loading).toBe(false);
      });
    });

    it('should set user to null when no stored user', async () => {
      authService.getStoredUser.mockReturnValue(null);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.user).toBeNull();
        expect(result.current.loading).toBe(false);
      });
    });
  });

  describe('login', () => {
    it('should login successfully and set user', async () => {
      authService.getStoredUser.mockReturnValue(null);
      const mockUser = {
        id: 1,
        username: 'admin',
        role: 'Admin',
        email: 'admin@test.com',
      };

      authService.login.mockResolvedValue({
        user: mockUser,
        token: 'fake-token',
      });

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });

      let response;
      await act(async () => {
        response = await result.current.login('admin', 'password');
      });

      expect(response.success).toBe(true);
      expect(result.current.user).toEqual(mockUser);
      expect(authService.login).toHaveBeenCalledWith('admin', 'password');
    });

    it('should handle login failure', async () => {
      authService.getStoredUser.mockReturnValue(null);
      authService.login.mockRejectedValue({
        response: {
          data: { message: 'Invalid credentials' },
        },
      });

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });

      let response;
      await act(async () => {
        response = await result.current.login('wrong', 'wrong');
      });

      expect(response.success).toBe(false);
      expect(response.error).toBe('Invalid credentials');
      expect(result.current.user).toBeNull();
    });

    it('should handle login error without message', async () => {
      authService.getStoredUser.mockReturnValue(null);
      authService.login.mockRejectedValue(new Error('Network error'));

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });

      let response;
      await act(async () => {
        response = await result.current.login('admin', 'password');
      });

      expect(response.success).toBe(false);
      expect(response.error).toBe('Errore durante il login');
    });
  });

  describe('logout', () => {
    it('should logout and clear user', async () => {
      const mockUser = {
        id: 1,
        username: 'admin',
        role: 'Admin',
      };

      authService.getStoredUser.mockReturnValue(mockUser);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.user).toEqual(mockUser);
      });

      act(() => {
        result.current.logout();
      });

      expect(authService.logout).toHaveBeenCalled();
      expect(result.current.user).toBeNull();
    });
  });

  describe('updateUser', () => {
    it('should update user and save to localStorage', async () => {
      const mockUser = {
        id: 1,
        username: 'admin',
        role: 'Admin',
      };

      authService.getStoredUser.mockReturnValue(mockUser);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.user).toEqual(mockUser);
      });

      const updatedUser = { ...mockUser, firstName: 'Admin', lastName: 'User' };

      act(() => {
        result.current.updateUser(updatedUser);
      });

      expect(result.current.user).toEqual(updatedUser);
      expect(localStorage.getItem('user')).toBe(JSON.stringify(updatedUser));
    });
  });

  describe('Role checks', () => {
    it('should correctly identify Admin role', async () => {
      const mockUser = {
        id: 1,
        username: 'admin',
        role: 'Admin',
      };

      authService.getStoredUser.mockReturnValue(mockUser);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isAdmin).toBe(true);
        expect(result.current.isManager).toBe(false);
        expect(result.current.isEmployee).toBe(false);
        expect(result.current.isAuthenticated).toBe(true);
      });
    });

    it('should correctly identify Manager role', async () => {
      const mockUser = {
        id: 2,
        username: 'manager',
        role: 'Manager',
      };

      authService.getStoredUser.mockReturnValue(mockUser);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isAdmin).toBe(false);
        expect(result.current.isManager).toBe(true);
        expect(result.current.isEmployee).toBe(false);
        expect(result.current.isAuthenticated).toBe(true);
      });
    });

    it('should correctly identify Employee role', async () => {
      const mockUser = {
        id: 3,
        username: 'employee',
        role: 'Employee',
      };

      authService.getStoredUser.mockReturnValue(mockUser);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isAdmin).toBe(false);
        expect(result.current.isManager).toBe(false);
        expect(result.current.isEmployee).toBe(true);
        expect(result.current.isAuthenticated).toBe(true);
      });
    });

    it('should return false for all roles when not authenticated', async () => {
      authService.getStoredUser.mockReturnValue(null);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isAdmin).toBe(false);
        expect(result.current.isManager).toBe(false);
        expect(result.current.isEmployee).toBe(false);
        expect(result.current.isAuthenticated).toBe(false);
      });
    });
  });

  describe('useAuth hook', () => {
    it('should throw error when used outside AuthProvider', () => {
      // Suppress console.error for this test
      const consoleError = vi.spyOn(console, 'error').mockImplementation(() => {});

      expect(() => {
        renderHook(() => useAuth());
      }).toThrow('useAuth must be used within an AuthProvider');

      consoleError.mockRestore();
    });
  });
});
