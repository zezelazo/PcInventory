import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook, act, waitFor } from '@testing-library/react';
import { ReactNode } from 'react';
import { BrowserRouter } from 'react-router-dom';
import { AuthProvider, useAuth } from './AuthContext';
import { authApi } from '../api/authApi';
import { STORAGE_KEYS } from '../lib/constants';

// Mock the authApi module
vi.mock('../api/authApi', () => ({
  authApi: {
    login: vi.fn(),
    register: vi.fn(),
  },
}));

// Helper to create a valid JWT token for testing
const createMockToken = (payload: { sub: string; email: string; role: string; exp: number }) => {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload));
  const signature = 'mock-signature';
  return `${header}.${body}.${signature}`;
};

const wrapper = ({ children }: { children: ReactNode }) => (
  <BrowserRouter>
    <AuthProvider>{children}</AuthProvider>
  </BrowserRouter>
);

describe('AuthContext', () => {
  beforeEach(() => {
    localStorage.clear();
    vi.clearAllMocks();
  });

  describe('initial state', () => {
    it('should have null user when no token is stored', async () => {
      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isLoading).toBe(false);
      });

      expect(result.current.user).toBeNull();
      expect(result.current.isAuthenticated).toBe(false);
      expect(result.current.isAdmin).toBe(false);
    });

    it('should restore user from valid stored token', async () => {
      const futureExp = Math.floor(Date.now() / 1000) + 3600; // 1 hour from now
      const mockToken = createMockToken({
        sub: 'user-123',
        email: 'test@example.com',
        role: 'User',
        exp: futureExp,
      });

      localStorage.setItem(STORAGE_KEYS.TOKEN, mockToken);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isLoading).toBe(false);
      });

      expect(result.current.user).toEqual({
        userId: 'user-123',
        email: 'test@example.com',
        role: 'User',
      });
      expect(result.current.isAuthenticated).toBe(true);
      expect(result.current.isAdmin).toBe(false);
    });

    it('should clear expired token on mount', async () => {
      const pastExp = Math.floor(Date.now() / 1000) - 3600; // 1 hour ago
      const mockToken = createMockToken({
        sub: 'user-123',
        email: 'test@example.com',
        role: 'User',
        exp: pastExp,
      });

      localStorage.setItem(STORAGE_KEYS.TOKEN, mockToken);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isLoading).toBe(false);
      });

      expect(result.current.user).toBeNull();
      expect(result.current.isAuthenticated).toBe(false);
      expect(localStorage.getItem(STORAGE_KEYS.TOKEN)).toBeNull();
    });
  });

  describe('login', () => {
    it('should authenticate user on successful login', async () => {
      const futureExp = Math.floor(Date.now() / 1000) + 3600;
      const mockToken = createMockToken({
        sub: 'user-456',
        email: 'login@example.com',
        role: 'Admin',
        exp: futureExp,
      });

      vi.mocked(authApi.login).mockResolvedValue({
        token: mockToken,
        expiresAtUtc: new Date(futureExp * 1000).toISOString(),
      });

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isLoading).toBe(false);
      });

      await act(async () => {
        await result.current.login({ email: 'login@example.com', password: 'password' });
      });

      expect(result.current.user).toEqual({
        userId: 'user-456',
        email: 'login@example.com',
        role: 'Admin',
      });
      expect(result.current.isAuthenticated).toBe(true);
      expect(result.current.isAdmin).toBe(true);
      expect(localStorage.getItem(STORAGE_KEYS.TOKEN)).toBe(mockToken);
    });

    it('should throw error on failed login', async () => {
      vi.mocked(authApi.login).mockRejectedValue(new Error('Invalid credentials'));

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isLoading).toBe(false);
      });

      await expect(
        act(async () => {
          await result.current.login({ email: 'bad@example.com', password: 'wrong' });
        })
      ).rejects.toThrow('Invalid credentials');

      expect(result.current.user).toBeNull();
      expect(result.current.isAuthenticated).toBe(false);
    });
  });

  describe('register', () => {
    it('should authenticate user on successful registration', async () => {
      const futureExp = Math.floor(Date.now() / 1000) + 3600;
      const mockToken = createMockToken({
        sub: 'new-user',
        email: 'newuser@example.com',
        role: 'User',
        exp: futureExp,
      });

      vi.mocked(authApi.register).mockResolvedValue({
        token: mockToken,
        expiresAtUtc: new Date(futureExp * 1000).toISOString(),
      });

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isLoading).toBe(false);
      });

      await act(async () => {
        await result.current.register({
          email: 'newuser@example.com',
          password: 'Password123!',
          role: 'User',
        });
      });

      expect(result.current.user).toEqual({
        userId: 'new-user',
        email: 'newuser@example.com',
        role: 'User',
      });
      expect(result.current.isAuthenticated).toBe(true);
    });
  });

  describe('logout', () => {
    it('should clear user and token on logout', async () => {
      const futureExp = Math.floor(Date.now() / 1000) + 3600;
      const mockToken = createMockToken({
        sub: 'user-123',
        email: 'test@example.com',
        role: 'User',
        exp: futureExp,
      });

      localStorage.setItem(STORAGE_KEYS.TOKEN, mockToken);

      const { result } = renderHook(() => useAuth(), { wrapper });

      await waitFor(() => {
        expect(result.current.isLoading).toBe(false);
      });

      expect(result.current.isAuthenticated).toBe(true);

      act(() => {
        result.current.logout();
      });

      expect(result.current.user).toBeNull();
      expect(result.current.isAuthenticated).toBe(false);
      expect(localStorage.getItem(STORAGE_KEYS.TOKEN)).toBeNull();
    });
  });

  describe('useAuth hook', () => {
    it('should throw error when used outside AuthProvider', () => {
      const consoleError = vi.spyOn(console, 'error').mockImplementation(() => {});

      expect(() => {
        renderHook(() => useAuth());
      }).toThrow('useAuth must be used within an AuthProvider');

      consoleError.mockRestore();
    });
  });
});
