import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import axios from 'axios';
import MockAdapter from 'axios-mock-adapter';
import axiosClient from './axiosClient';
import { STORAGE_KEYS } from '../lib/constants';

describe('axiosClient', () => {
  let mock: MockAdapter;
  const originalLocation = window.location;

  beforeEach(() => {
    mock = new MockAdapter(axiosClient);
    localStorage.clear();

    // Mock window.location
    Object.defineProperty(window, 'location', {
      value: { href: '' },
      writable: true,
    });
  });

  afterEach(() => {
    mock.reset();
    mock.restore();
    Object.defineProperty(window, 'location', {
      value: originalLocation,
      writable: true,
    });
  });

  describe('request interceptor', () => {
    it('should add Authorization header when token exists', async () => {
      const testToken = 'test-jwt-token';
      localStorage.setItem(STORAGE_KEYS.TOKEN, testToken);

      mock.onGet('/test').reply((config) => {
        expect(config.headers?.Authorization).toBe(`Bearer ${testToken}`);
        return [200, { success: true }];
      });

      await axiosClient.get('/test');
    });

    it('should not add Authorization header when no token exists', async () => {
      mock.onGet('/test').reply((config) => {
        expect(config.headers?.Authorization).toBeUndefined();
        return [200, { success: true }];
      });

      await axiosClient.get('/test');
    });
  });

  describe('response interceptor', () => {
    it('should pass through successful responses', async () => {
      const responseData = { data: 'test' };
      mock.onGet('/test').reply(200, responseData);

      const response = await axiosClient.get('/test');
      expect(response.data).toEqual(responseData);
    });

    it('should clear localStorage and redirect on 401 error', async () => {
      localStorage.setItem(STORAGE_KEYS.TOKEN, 'some-token');
      localStorage.setItem(STORAGE_KEYS.USER, 'some-user');

      mock.onGet('/test').reply(401, { error: 'Unauthorized' });

      await expect(axiosClient.get('/test')).rejects.toThrow();

      expect(localStorage.getItem(STORAGE_KEYS.TOKEN)).toBeNull();
      expect(localStorage.getItem(STORAGE_KEYS.USER)).toBeNull();
      expect(window.location.href).toBe('/login');
    });

    it('should reject other errors without redirecting', async () => {
      mock.onGet('/test').reply(500, { error: 'Server Error' });

      await expect(axiosClient.get('/test')).rejects.toThrow();
      expect(window.location.href).not.toBe('/login');
    });

    it('should reject 400 errors without redirecting', async () => {
      mock.onPost('/test').reply(400, { error: 'Bad Request' });

      await expect(axiosClient.post('/test', {})).rejects.toThrow();
      expect(window.location.href).not.toBe('/login');
    });

    it('should reject 403 errors without redirecting', async () => {
      mock.onGet('/test').reply(403, { error: 'Forbidden' });

      await expect(axiosClient.get('/test')).rejects.toThrow();
      expect(window.location.href).not.toBe('/login');
    });
  });

  describe('base configuration', () => {
    it('should have correct base URL', () => {
      expect(axiosClient.defaults.baseURL).toBeDefined();
    });

    it('should have correct Content-Type header', () => {
      expect(axiosClient.defaults.headers['Content-Type']).toBe('application/json');
    });
  });
});
