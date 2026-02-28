import { useState, useEffect, useCallback } from 'react';

/**
 * Custom hook for managing API data fetching with loading and error states
 *
 * @param {Function} apiFunction - The API function to call
 * @param {Array} dependencies - Dependencies array for useEffect (optional)
 * @param {Object} options - Configuration options
 * @param {boolean} options.loadOnMount - Whether to load data on component mount (default: true)
 * @param {string} options.errorMessage - Custom error message (default: 'Errore nel caricamento dei dati')
 *
 * @returns {Object} { data, loading, error, refetch, setData }
 *
 * @example
 * const { data: employees, loading, error, refetch } = useApiData(() => hrApi.employees.getAll());
 */
export const useApiData = (apiFunction, dependencies = [], options = {}) => {
  const {
    loadOnMount = true,
    errorMessage = 'Errore nel caricamento dei dati'
  } = options;

  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(loadOnMount);
  const [error, setError] = useState('');

  const fetchData = useCallback(async () => {
    try {
      setLoading(true);
      setError('');
      const result = await apiFunction();
      setData(result);
      return result;
    } catch (err) {
      console.error('API Error:', err);
      const message = err.response?.data?.message || err.message || errorMessage;
      setError(message);
      throw err;
    } finally {
      setLoading(false);
    }
  }, [apiFunction, errorMessage]);

  useEffect(() => {
    if (loadOnMount) {
      fetchData();
    }
  }, dependencies); // eslint-disable-line react-hooks/exhaustive-deps

  return {
    data,
    loading,
    error,
    refetch: fetchData,
    setData,
    setError,
  };
};

export default useApiData;
