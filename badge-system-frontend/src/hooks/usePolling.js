import { useState, useEffect, useRef } from 'react';

/**
 * Custom hook for automatic polling with configurable interval
 *
 * @param {Function} callback - Function to call on each interval
 * @param {number} interval - Polling interval in milliseconds (default: 10000)
 * @param {boolean} enabled - Enable/disable polling (default: true)
 * @returns {Object} - { isPolling, startPolling, stopPolling, togglePolling }
 *
 * @example
 * const { isPolling, togglePolling } = usePolling(async () => {
 *   await fetchData();
 * }, 10000);
 */
export const usePolling = (callback, interval = 10000, enabled = true) => {
  const [isPolling, setIsPolling] = useState(enabled);
  const savedCallback = useRef();

  // Remember the latest callback
  useEffect(() => {
    savedCallback.current = callback;
  }, [callback]);

  // Set up the polling interval
  useEffect(() => {
    if (!isPolling) return;

    const tick = () => {
      if (savedCallback.current) {
        savedCallback.current();
      }
    };

    // Call immediately on mount/resume
    tick();

    // Setup interval
    const id = setInterval(tick, interval);

    // Cleanup on unmount or when polling is stopped
    return () => clearInterval(id);
  }, [interval, isPolling]);

  // Pause polling when page is hidden (tab switch, minimize)
  useEffect(() => {
    const handleVisibilityChange = () => {
      if (document.hidden) {
        setIsPolling(false);
      } else if (enabled) {
        setIsPolling(true);
      }
    };

    document.addEventListener('visibilitychange', handleVisibilityChange);

    return () => {
      document.removeEventListener('visibilitychange', handleVisibilityChange);
    };
  }, [enabled]);

  return {
    isPolling,
    startPolling: () => setIsPolling(true),
    stopPolling: () => setIsPolling(false),
    togglePolling: () => setIsPolling(prev => !prev)
  };
};
