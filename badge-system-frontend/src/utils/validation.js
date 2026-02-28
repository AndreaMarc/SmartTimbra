/**
 * Validation utility functions
 */

/**
 * Check if value is empty
 */
export const isEmpty = (value) => {
    return value === undefined || value === null || value === '';
};

/**
 * Check if string is valid email
 */
export const isValidEmail = (email) => {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
};

/**
 * Check if string is valid phone number (Italian format)
 */
export const isValidPhone = (phone) => {
    const phoneRegex = /^[+]?[(]?[0-9]{1,4}[)]?[-\s./0-9]*$/;
    return phoneRegex.test(phone);
};

/**
 * Check if string is valid URL
 */
export const isValidUrl = (url) => {
    try {
        new URL(url);
        return true;
    } catch {
        return false;
    }
};

/**
 * Check if value is a valid number
 */
export const isValidNumber = (value, { min, max, integer = false } = {}) => {
    const num = Number(value);

    if (isNaN(num)) return false;
    if (integer && !Number.isInteger(num)) return false;
    if (min !== undefined && num < min) return false;
    if (max !== undefined && num > max) return false;

    return true;
};

/**
 * Check if date is valid
 */
export const isValidDate = (date) => {
    const d = new Date(date);
    return d instanceof Date && !isNaN(d);
};

/**
 * Check if date is in the future
 */
export const isFutureDate = (date) => {
    return new Date(date) > new Date();
};

/**
 * Check if date is in the past
 */
export const isPastDate = (date) => {
    return new Date(date) < new Date();
};

/**
 * Check if string meets minimum length
 */
export const meetsMinLength = (value, min) => {
    return value && value.length >= min;
};

/**
 * Check if string doesn't exceed maximum length
 */
export const meetsMaxLength = (value, max) => {
    return !value || value.length <= max;
};

/**
 * Common validation rules generator
 */
export const createValidationRules = (rules) => {
    return (values) => {
        const errors = {};

        Object.keys(rules).forEach(field => {
            const fieldRules = rules[field];
            const value = values[field];

            // Required check
            if (fieldRules.required && isEmpty(value)) {
                errors[field] = fieldRules.requiredMessage || 'Campo obbligatorio';
                return;
            }

            // Skip other validations if empty and not required
            if (isEmpty(value)) return;

            // Min length
            if (fieldRules.minLength && !meetsMinLength(value, fieldRules.minLength)) {
                errors[field] = fieldRules.minLengthMessage ||
                    `Minimo ${fieldRules.minLength} caratteri`;
                return;
            }

            // Max length
            if (fieldRules.maxLength && !meetsMaxLength(value, fieldRules.maxLength)) {
                errors[field] = fieldRules.maxLengthMessage ||
                    `Massimo ${fieldRules.maxLength} caratteri`;
                return;
            }

            // Email
            if (fieldRules.email && !isValidEmail(value)) {
                errors[field] = fieldRules.emailMessage || 'Email non valida';
                return;
            }

            // Phone
            if (fieldRules.phone && !isValidPhone(value)) {
                errors[field] = fieldRules.phoneMessage || 'Numero di telefono non valido';
                return;
            }

            // Number
            if (fieldRules.number) {
                const numOptions = {
                    min: fieldRules.min,
                    max: fieldRules.max,
                    integer: fieldRules.integer
                };
                if (!isValidNumber(value, numOptions)) {
                    errors[field] = fieldRules.numberMessage || 'Numero non valido';
                    return;
                }
            }

            // Date
            if (fieldRules.date && !isValidDate(value)) {
                errors[field] = fieldRules.dateMessage || 'Data non valida';
                return;
            }

            // Future date
            if (fieldRules.futureDate && !isFutureDate(value)) {
                errors[field] = fieldRules.futureDateMessage || 'La data deve essere futura';
                return;
            }

            // Past date
            if (fieldRules.pastDate && !isPastDate(value)) {
                errors[field] = fieldRules.pastDateMessage || 'La data deve essere passata';
                return;
            }

            // Custom validation
            if (fieldRules.custom) {
                const customError = fieldRules.custom(value, values);
                if (customError) {
                    errors[field] = customError;
                    return;
                }
            }
        });

        return errors;
    };
};
