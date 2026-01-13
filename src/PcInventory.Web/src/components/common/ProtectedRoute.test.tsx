import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import { ProtectedRoute } from './ProtectedRoute';
import * as AuthContext from '../../contexts/AuthContext';

// Mock the useAuth hook
vi.mock('../../contexts/AuthContext', () => ({
  useAuth: vi.fn(),
}));

const TestComponent = () => <div data-testid="protected-content">Protected Content</div>;
const LoginPage = () => <div data-testid="login-page">Login Page</div>;
const ComputersPage = () => <div data-testid="computers-page">Computers Page</div>;

const renderWithRouter = (
  initialRoute: string,
  mockAuth: Partial<ReturnType<typeof AuthContext.useAuth>>
) => {
  vi.mocked(AuthContext.useAuth).mockReturnValue({
    user: null,
    token: null,
    isAuthenticated: false,
    isAdmin: false,
    isLoading: false,
    login: vi.fn(),
    register: vi.fn(),
    logout: vi.fn(),
    ...mockAuth,
  });

  return render(
    <MemoryRouter initialEntries={[initialRoute]}>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/computers" element={<ComputersPage />} />
        <Route
          path="/protected"
          element={
            <ProtectedRoute>
              <TestComponent />
            </ProtectedRoute>
          }
        />
        <Route
          path="/admin"
          element={
            <ProtectedRoute requireAdmin>
              <TestComponent />
            </ProtectedRoute>
          }
        />
      </Routes>
    </MemoryRouter>
  );
};

describe('ProtectedRoute', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('when loading', () => {
    it('should show loading spinner', () => {
      renderWithRouter('/protected', {
        isLoading: true,
      });

      // ProgressSpinner should render, content should not
      expect(screen.queryByTestId('protected-content')).not.toBeInTheDocument();
      expect(screen.queryByTestId('login-page')).not.toBeInTheDocument();
    });
  });

  describe('when not authenticated', () => {
    it('should redirect to login page', () => {
      renderWithRouter('/protected', {
        isAuthenticated: false,
        isLoading: false,
      });

      expect(screen.getByTestId('login-page')).toBeInTheDocument();
      expect(screen.queryByTestId('protected-content')).not.toBeInTheDocument();
    });
  });

  describe('when authenticated', () => {
    it('should render children', () => {
      renderWithRouter('/protected', {
        isAuthenticated: true,
        isLoading: false,
        user: { userId: '123', email: 'test@test.com', role: 'User' },
      });

      expect(screen.getByTestId('protected-content')).toBeInTheDocument();
    });
  });

  describe('when requireAdmin is true', () => {
    it('should redirect non-admin users to computers page', () => {
      renderWithRouter('/admin', {
        isAuthenticated: true,
        isAdmin: false,
        isLoading: false,
        user: { userId: '123', email: 'test@test.com', role: 'User' },
      });

      expect(screen.getByTestId('computers-page')).toBeInTheDocument();
      expect(screen.queryByTestId('protected-content')).not.toBeInTheDocument();
    });

    it('should render children for admin users', () => {
      renderWithRouter('/admin', {
        isAuthenticated: true,
        isAdmin: true,
        isLoading: false,
        user: { userId: '123', email: 'admin@test.com', role: 'Admin' },
      });

      expect(screen.getByTestId('protected-content')).toBeInTheDocument();
    });
  });
});
