import { useState, useEffect, useCallback } from 'react';

/**
 * Custom hook for data fetching with loading, error, and refetch capabilities
 *
 * @param {Function} fetchFunction - Async function that fetches data
 * @param {Array} dependencies - Optional dependencies array for refetching
 * @param {boolean} fetchOnMount - Whether to fetch data on component mount (default: true)
 * @returns {Object} { data, loading, error, refetch }
 */
export function useDataFetch(fetchFunction, dependencies = [], fetchOnMount = true) {
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(fetchOnMount);
    const [error, setError] = useState(null);

    const refetch = useCallback(async () => {
        try {
            setLoading(true);
            setError(null);
            const result = await fetchFunction();
            setData(result);
        } catch (err) {
            console.error('Error fetching data:', err);
            setError(err.response?.data?.message || err.message || 'Errore nel caricamento dei dati');
        } finally {
            setLoading(false);
        }
    }, [fetchFunction, ...dependencies]);

    useEffect(() => {
        if (fetchOnMount) {
            refetch();
        }
    }, [refetch, fetchOnMount]);

    return { data, loading, error, refetch, setData };
}
