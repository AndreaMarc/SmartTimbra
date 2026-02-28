import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import Login from '../Login';
import { AuthProvider } from '../../../context/AuthContext';
import { authService } from '../../../services/auth';

// Mock authService
vi.mock('../../../services/auth', () => ({
  authService: {
    login: vi.fn(),
    getStoredUser: vi.fn(),
  },
}));

// Mock useNavigate
const mockNavigate = vi.fn();
vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual('react-router-dom');
  return {
    ...actual,
    useNavigate: () => mockNavigate,
  };
});

describe('Login', () => {
  const renderLogin = () => {
    return render(
      <BrowserRouter>
        <AuthProvider>
          <Login />
        </AuthProvider>
      </BrowserRouter>
    );
  };

  beforeEach(() => {
    vi.clearAllMocks();
    authService.getStoredUser.mockReturnValue(null);
  });

  describe('Rendering', () => {
    it('should render login form', () => {
      renderLogin();

      expect(screen.getByText('SmartTimbra')).toBeInTheDocument();
      expect(screen.getByText('Sistema di Rilevazione Presenze')).toBeInTheDocument();
      expect(screen.getByLabelText(/username/i)).toBeInTheDocument();
      expect(screen.getByLabelText(/password/i)).toBeInTheDocument();
      expect(screen.getByRole('button', { name: /accedi/i })).toBeInTheDocument();
    });

    it('should render test credentials section', () => {
      renderLogin();

      expect(screen.getByText('Credenziali di Test')).toBeInTheDocument();
      expect(screen.getByText(/admin \/ admin123/i)).toBeInTheDocument();
    });

    it('should have empty input fields initially', () => {
      renderLogin();

      const usernameInput = screen.getByLabelText(/username/i);
      const passwordInput = screen.getByLabelText(/password/i);

      expect(usernameInput).toHaveValue('');
      expect(passwordInput).toHaveValue('');
    });
  });

  describe('Form interaction', () => {
    it('should update username field when typing', () => {
      renderLogin();

      const usernameInput = screen.getByLabelText(/username/i);
      fireEvent.change(usernameInput, { target: { value: 'testuser' } });

      expect(usernameInput).toHaveValue('testuser');
    });

    it('should update password field when typing', () => {
      renderLogin();

      const passwordInput = screen.getByLabelText(/password/i);
      fireEvent.change(passwordInput, { target: { value: 'testpass' } });

      expect(passwordInput).toHaveValue('testpass');
    });

    it('should have required attributes on inputs', () => {
      renderLogin();

      const usernameInput = screen.getByLabelText(/username/i);
      const passwordInput = screen.getByLabelText(/password/i);

      expect(usernameInput).toBeRequired();
      expect(passwordInput).toBeRequired();
    });
  });

  describe('Login submission', () => {
    it('should call login with correct credentials on submit', async () => {
      authService.login.mockResolvedValue({
        user: { id: 1, username: 'admin' },
        token: 'fake-token',
      });

      renderLogin();

      const usernameInput = screen.getByLabelText(/username/i);
      const passwordInput = screen.getByLabelText(/password/i);
      const submitButton = screen.getByRole('button', { name: /accedi/i });

      fireEvent.change(usernameInput, { target: { value: 'admin' } });
      fireEvent.change(passwordInput, { target: { value: 'admin123' } });
      fireEvent.click(submitButton);

      await waitFor(() => {
        expect(authService.login).toHaveBeenCalledWith('admin', 'admin123');
      });
    });

    it('should navigate to home on successful login', async () => {
      authService.login.mockResolvedValue({
        user: { id: 1, username: 'admin' },
        token: 'fake-token',
      });

      renderLogin();

      const usernameInput = screen.getByLabelText(/username/i);
      const passwordInput = screen.getByLabelText(/password/i);
      const submitButton = screen.getByRole('button', { name: /accedi/i });

      fireEvent.change(usernameInput, { target: { value: 'admin' } });
      fireEvent.change(passwordInput, { target: { value: 'admin123' } });
      fireEvent.click(submitButton);

      await waitFor(() => {
        expect(mockNavigate).toHaveBeenCalledWith('/');
      });
    });

    it('should display error message on failed login', async () => {
      authService.login.mockRejectedValue({
        response: { data: { message: 'Credenziali non valide' } },
      });

      renderLogin();

      const usernameInput = screen.getByLabelText(/username/i);
      const passwordInput = screen.getByLabelText(/password/i);
      const submitButton = screen.getByRole('button', { name: /accedi/i });

      fireEvent.change(usernameInput, { target: { value: 'wrong' } });
      fireEvent.change(passwordInput, { target: { value: 'wrong' } });
      fireEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText(/credenziali non valide/i)).toBeInTheDocument();
      });
    });

    it('should show loading state during login', async () => {
      let resolveLogin;
      const loginPromise = new Promise((resolve) => {
        resolveLogin = resolve;
      });

      authService.login.mockReturnValue(loginPromise);

      renderLogin();

      const usernameInput = screen.getByLabelText(/username/i);
      const passwordInput = screen.getByLabelText(/password/i);
      const submitButton = screen.getByRole('button', { name: /accedi/i });

      fireEvent.change(usernameInput, { target: { value: 'admin' } });
      fireEvent.change(passwordInput, { target: { value: 'admin123' } });
      fireEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText(/accesso in corso/i)).toBeInTheDocument();
        expect(submitButton).toBeDisabled();
      });

      resolveLogin({
        user: { id: 1, username: 'admin' },
        token: 'fake-token',
      });

      await waitFor(() => {
        expect(screen.queryByText(/accesso in corso/i)).not.toBeInTheDocument();
      });
    });

    it('should clear error on new submission attempt', async () => {
      authService.login
        .mockRejectedValueOnce({
          response: { data: { message: 'Errore 1' } },
        })
        .mockRejectedValueOnce({
          response: { data: { message: 'Errore 2' } },
        });

      renderLogin();

      const usernameInput = screen.getByLabelText(/username/i);
      const passwordInput = screen.getByLabelText(/password/i);
      const submitButton = screen.getByRole('button', { name: /accedi/i });

      // First attempt
      fireEvent.change(usernameInput, { target: { value: 'user1' } });
      fireEvent.change(passwordInput, { target: { value: 'pass1' } });
      fireEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.getByText('Errore 1')).toBeInTheDocument();
      });

      // Second attempt
      fireEvent.change(usernameInput, { target: { value: 'user2' } });
      fireEvent.change(passwordInput, { target: { value: 'pass2' } });
      fireEvent.click(submitButton);

      await waitFor(() => {
        expect(screen.queryByText('Errore 1')).not.toBeInTheDocument();
        expect(screen.getByText('Errore 2')).toBeInTheDocument();
      });
    });
  });
});
