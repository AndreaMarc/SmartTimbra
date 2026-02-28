import { useState, useCallback } from 'react';
import { MESSAGE_DISPLAY_DURATION } from '../constants';

/**
 * Custom hook for managing temporary notification messages
 *
 * @param {number} duration - Display duration in milliseconds (default: 3000)
 * @returns {Object} { successMessage, errorMessage, showSuccess, showError, clearMessages }
 *
 * @example
 * const { successMessage, errorMessage, showSuccess, showError } = useNotification();
 * showSuccess('Operazione completata!');
 * showError('Errore durante l\'operazione');
 */
export const useNotification = (duration = MESSAGE_DISPLAY_DURATION) => {
  const [successMessage, setSuccessMessage] = useState('');
  const [errorMessage, setErrorMessage] = useState('');

  const showSuccess = useCallback((message) => {
    setSuccessMessage(message);
    setTimeout(() => setSuccessMessage(''), duration);
  }, [duration]);

  const showError = useCallback((message) => {
    setErrorMessage(message);
    setTimeout(() => setErrorMessage(''), duration);
  }, [duration]);

  const clearMessages = useCallback(() => {
    setSuccessMessage('');
    setErrorMessage('');
  }, []);

  return {
    successMessage,
    errorMessage,
    showSuccess,
    showError,
    clearMessages,
  };
};

export default useNotification;
