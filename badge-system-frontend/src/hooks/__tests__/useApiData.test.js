import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook, act, waitFor } from '@testing-library/react';
import { useApiData } from '../useApiData';

describe('useApiData', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('Initialization', () => {
    it('should initialize with correct default values', () => {
      const mockApi = vi.fn().mockResolvedValue({ data: 'test' });

      const { result } = renderHook(() => useApiData(mockApi, [], { loadOnMount: false }));

      expect(result.current.data).toBeNull();
      expect(result.current.loading).toBe(false);
      expect(result.current.error).toBe('');
    });

    it('should start loading when loadOnMount is true', () => {
      const mockApi = vi.fn().mockResolvedValue({ data: 'test' });

      const { result } = renderHook(() => useApiData(mockApi));

      expect(result.current.loading).toBe(true);
    });
  });

  describe('Successful data fetching', () => {
    it('should fetch data on mount when loadOnMount is true', async () => {
      const mockData = { users: ['user1', 'user2'] };
      const mockApi = vi.fn().mockResolvedValue(mockData);

      const { result } = renderHook(() => useApiData(mockApi));

      expect(result.current.loading).toBe(true);

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });

      expect(result.current.data).toEqual(mockData);
      expect(result.current.error).toBe('');
      expect(mockApi).toHaveBeenCalledTimes(1);
    });

    it('should not fetch data on mount when loadOnMount is false', () => {
      const mockApi = vi.fn().mockResolvedValue({ data: 'test' });

      renderHook(() => useApiData(mockApi, [], { loadOnMount: false }));

      expect(mockApi).not.toHaveBeenCalled();
    });

    it('should update data when refetch is called', async () => {
      const mockData1 = { count: 1 };
      const mockData2 = { count: 2 };
      const mockApi = vi.fn()
        .mockResolvedValueOnce(mockData1)
        .mockResolvedValueOnce(mockData2);

      const { result } = renderHook(() => useApiData(mockApi));

      await waitFor(() => {
        expect(result.current.data).toEqual(mockData1);
      });

      await act(async () => {
        await result.current.refetch();
      });

      expect(result.current.data).toEqual(mockData2);
      expect(mockApi).toHaveBeenCalledTimes(2);
    });
  });

  describe('Error handling', () => {
    it('should handle API errors with custom message', async () => {
      const errorMessage = 'Custom error message';
      const mockApi = vi.fn().mockRejectedValue({
        response: { data: { message: errorMessage } },
      });

      const { result } = renderHook(() => useApiData(mockApi));

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });

      expect(result.current.error).toBe(errorMessage);
      expect(result.current.data).toBeNull();
    });

    it('should use default error message when no message provided', async () => {
      const mockApi = vi.fn().mockRejectedValue(new Error());

      const { result } = renderHook(() => useApiData(mockApi));

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });

      expect(result.current.error).toBe('Errore nel caricamento dei dati');
    });

    it('should use custom default error message from options', async () => {
      const customErrorMessage = 'Errore personalizzato';
      const mockApi = vi.fn().mockRejectedValue(new Error());

      const { result } = renderHook(() =>
        useApiData(mockApi, [], { errorMessage: customErrorMessage })
      );

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });

      expect(result.current.error).toBe(customErrorMessage);
    });

    it('should clear previous error on successful refetch', async () => {
      const mockApi = vi.fn()
        .mockRejectedValueOnce(new Error('Error'))
        .mockResolvedValueOnce({ data: 'success' });

      const { result } = renderHook(() => useApiData(mockApi));

      await waitFor(() => {
        expect(result.current.error).toBeTruthy();
      });

      await act(async () => {
        await result.current.refetch();
      });

      expect(result.current.error).toBe('');
      expect(result.current.data).toEqual({ data: 'success' });
    });
  });

  describe('Loading state', () => {
    it('should set loading to false after successful fetch', async () => {
      const mockApi = vi.fn().mockResolvedValue({ data: 'test' });

      const { result } = renderHook(() => useApiData(mockApi));

      expect(result.current.loading).toBe(true);

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });
    });

    it('should set loading to false after failed fetch', async () => {
      const mockApi = vi.fn().mockRejectedValue(new Error('Error'));

      const { result } = renderHook(() => useApiData(mockApi));

      expect(result.current.loading).toBe(true);

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });
    });

    it('should set loading to true during refetch', async () => {
      const mockApi = vi.fn().mockResolvedValue({ data: 'test' });

      const { result } = renderHook(() => useApiData(mockApi));

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });

      act(() => {
        result.current.refetch();
      });

      expect(result.current.loading).toBe(true);

      await waitFor(() => {
        expect(result.current.loading).toBe(false);
      });
    });
  });

  describe('setData and setError', () => {
    it('should manually update data using setData', async () => {
      const mockApi = vi.fn().mockResolvedValue({ data: 'initial' });

      const { result } = renderHook(() => useApiData(mockApi));

      await waitFor(() => {
        expect(result.current.data).toEqual({ data: 'initial' });
      });

      act(() => {
        result.current.setData({ data: 'manual' });
      });

      expect(result.current.data).toEqual({ data: 'manual' });
    });

    it('should manually update error using setError', async () => {
      const mockApi = vi.fn().mockResolvedValue({ data: 'test' });

      const { result } = renderHook(() => useApiData(mockApi, [], { loadOnMount: false }));

      expect(result.current.error).toBe('');

      act(() => {
        result.current.setError('Manual error');
      });

      expect(result.current.error).toBe('Manual error');
    });
  });

  describe('Dependencies', () => {
    it('should refetch when dependencies change', async () => {
      const mockApi = vi.fn().mockResolvedValue({ data: 'test' });
      let dep = 1;

      const { rerender } = renderHook(() => useApiData(mockApi, [dep]));

      await waitFor(() => {
        expect(mockApi).toHaveBeenCalledTimes(1);
      });

      dep = 2;
      rerender();

      await waitFor(() => {
        expect(mockApi).toHaveBeenCalledTimes(2);
      });
    });
  });
});
