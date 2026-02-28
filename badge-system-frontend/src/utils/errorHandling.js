/**
 * Error handling utilities
 */

/**
 * Extract error message from various error formats
 */
export const getErrorMessage = (error) => {
    // Axios error with response
    if (error.response) {
        if (error.response.data?.message) {
            return error.response.data.message;
        }
        if (error.response.data?.error) {
            return error.response.data.error;
        }
        if (typeof error.response.data === 'string') {
            return error.response.data;
        }
        return `Errore ${error.response.status}: ${error.response.statusText}`;
    }

    // Network error
    if (error.request) {
        return 'Errore di connessione. Verifica la tua connessione internet.';
    }

    // General error
    if (error.message) {
        return error.message;
    }

    return 'Si è verificato un errore imprevisto';
};

/**
 * Handle API errors with user-friendly messages
 */
export const handleApiError = (error, context = '') => {
    const message = getErrorMessage(error);
    const fullMessage = context ? `${context}: ${message}` : message;

    console.error('API Error:', {
        context,
        error,
        message: fullMessage
    });

    return fullMessage;
};

/**
 * Create error handler for specific operations
 */
export const createErrorHandler = (operationName) => {
    return (error) => {
        return handleApiError(error, operationName);
    };
};

/**
 * Check if error is authentication error
 */
export const isAuthError = (error) => {
    return error.response && (error.response.status === 401 || error.response.status === 403);
};

/**
 * Check if error is validation error
 */
export const isValidationError = (error) => {
    return error.response && error.response.status === 400;
};

/**
 * Check if error is not found error
 */
export const isNotFoundError = (error) => {
    return error.response && error.response.status === 404;
};

/**
 * Check if error is server error
 */
export const isServerError = (error) => {
    return error.response && error.response.status >= 500;
};

/**
 * Format validation errors from API
 */
export const formatValidationErrors = (error) => {
    if (!isValidationError(error)) return {};

    const data = error.response.data;

    // Handle different validation error formats
    if (data.errors && typeof data.errors === 'object') {
        // Format: { errors: { field1: ['error1', 'error2'], field2: ['error'] } }
        const formatted = {};
        Object.keys(data.errors).forEach(key => {
            const errors = data.errors[key];
            formatted[key] = Array.isArray(errors) ? errors[0] : errors;
        });
        return formatted;
    }

    if (data.message) {
        // Single validation message
        return { _general: data.message };
    }

    return {};
};

/**
 * Show alert for error (can be replaced with toast notification)
 */
export const showErrorAlert = (error, context = '') => {
    const message = handleApiError(error, context);
    alert(message);
};

/**
 * Retry function with exponential backoff
 */
export const retryWithBackoff = async (fn, maxRetries = 3, baseDelay = 1000) => {
    let lastError;

    for (let i = 0; i < maxRetries; i++) {
        try {
            return await fn();
        } catch (error) {
            lastError = error;

            // Don't retry on client errors (4xx)
            if (error.response && error.response.status >= 400 && error.response.status < 500) {
                throw error;
            }

            // Wait before retrying (exponential backoff)
            if (i < maxRetries - 1) {
                const delay = baseDelay * Math.pow(2, i);
                await new Promise(resolve => setTimeout(resolve, delay));
            }
        }
    }

    throw lastError;
};
