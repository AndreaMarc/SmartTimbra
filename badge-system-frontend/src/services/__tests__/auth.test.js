import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { authService } from '../auth';
import api from '../api';

// Mock the api module
vi.mock('../api', () => ({
  default: {
    post: vi.fn(),
    get: vi.fn(),
  },
}));

describe('authService', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
  });

  afterEach(() => {
    localStorage.clear();
  });

  describe('login', () => {
    it('should login successfully and store token and user', async () => {
      const mockResponse = {
        data: {
          token: 'fake-jwt-token',
          user: {
            id: 1,
            username: 'admin',
            role: 'Admin',
            email: 'admin@test.com',
          },
        },
      };

      api.post.mockResolvedValue(mockResponse);

      const result = await authService.login('admin', 'password');

      expect(api.post).toHaveBeenCalledWith('/auth/login', {
        username: 'admin',
        password: 'password',
      });

      expect(localStorage.getItem('token')).toBe('fake-jwt-token');
      expect(localStorage.getItem('user')).toBe(JSON.stringify(mockResponse.data.user));
      expect(result).toEqual(mockResponse.data);
    });

    it('should handle login without token', async () => {
      const mockResponse = {
        data: {
          user: {
            id: 1,
            username: 'admin',
          },
        },
      };

      api.post.mockResolvedValue(mockResponse);

      const result = await authService.login('admin', 'password');

      expect(localStorage.getItem('token')).toBeNull();
      expect(localStorage.getItem('user')).toBeNull();
      expect(result).toEqual(mockResponse.data);
    });

    it('should throw error on failed login', async () => {
      const error = new Error('Invalid credentials');
      api.post.mockRejectedValue(error);

      await expect(authService.login('wrong', 'wrong')).rejects.toThrow('Invalid credentials');
    });
  });

  describe('getCurrentUser', () => {
    it('should fetch current user', async () => {
      const mockUser = {
        id: 1,
        username: 'admin',
        role: 'Admin',
        department: { id: 1, name: 'IT' },
      };

      api.get.mockResolvedValue({ data: mockUser });

      const result = await authService.getCurrentUser();

      expect(api.get).toHaveBeenCalledWith('/auth/me');
      expect(result).toEqual(mockUser);
    });

    it('should throw error when not authenticated', async () => {
      const error = new Error('Unauthorized');
      api.get.mockRejectedValue(error);

      await expect(authService.getCurrentUser()).rejects.toThrow('Unauthorized');
    });
  });

  describe('logout', () => {
    it('should clear token and user from localStorage', () => {
      localStorage.setItem('token', 'fake-token');
      localStorage.setItem('user', JSON.stringify({ id: 1, username: 'admin' }));

      authService.logout();

      expect(localStorage.getItem('token')).toBeNull();
      expect(localStorage.getItem('user')).toBeNull();
    });

    it('should work even if localStorage is empty', () => {
      expect(() => authService.logout()).not.toThrow();
    });
  });

  describe('getStoredUser', () => {
    it('should return stored user', () => {
      const mockUser = { id: 1, username: 'admin', role: 'Admin' };
      localStorage.setItem('user', JSON.stringify(mockUser));

      const result = authService.getStoredUser();

      expect(result).toEqual(mockUser);
    });

    it('should return null when no user stored', () => {
      const result = authService.getStoredUser();

      expect(result).toBeNull();
    });

    it('should handle invalid JSON and clear localStorage', () => {
      const consoleErrorSpy = vi.spyOn(console, 'error').mockImplementation(() => {});
      localStorage.setItem('user', 'invalid-json');
      localStorage.setItem('token', 'fake-token');

      const result = authService.getStoredUser();

      expect(result).toBeNull();
      expect(localStorage.getItem('user')).toBeNull();
      expect(localStorage.getItem('token')).toBeNull();
      expect(consoleErrorSpy).toHaveBeenCalled();

      consoleErrorSpy.mockRestore();
    });
  });

  describe('getToken', () => {
    it('should return stored token', () => {
      localStorage.setItem('token', 'fake-token');

      const result = authService.getToken();

      expect(result).toBe('fake-token');
    });

    it('should return null when no token stored', () => {
      const result = authService.getToken();

      expect(result).toBeNull();
    });
  });

  describe('isAuthenticated', () => {
    it('should return true when token exists', () => {
      localStorage.setItem('token', 'fake-token');

      const result = authService.isAuthenticated();

      expect(result).toBe(true);
    });

    it('should return false when no token', () => {
      const result = authService.isAuthenticated();

      expect(result).toBe(false);
    });

    it('should return false when token is empty string', () => {
      localStorage.setItem('token', '');

      const result = authService.isAuthenticated();

      expect(result).toBe(false);
    });
  });
});
