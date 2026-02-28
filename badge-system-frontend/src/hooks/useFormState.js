import { useState, useCallback } from 'react';

/**
 * Custom hook for form state management with validation
 *
 * @param {Object} initialValues - Initial form values
 * @param {Function} validationRules - Optional validation function that returns errors object
 * @returns {Object} Form state and handlers
 */
export function useFormState(initialValues = {}, validationRules = null) {
    const [formData, setFormData] = useState(initialValues);
    const [errors, setErrors] = useState({});
    const [touched, setTouched] = useState({});
    const [isSubmitting, setIsSubmitting] = useState(false);

    const handleChange = useCallback((e) => {
        const { name, value, type, checked } = e.target;
        const newValue = type === 'checkbox' ? checked : value;

        setFormData(prev => ({
            ...prev,
            [name]: newValue
        }));

        // Clear error for this field
        if (errors[name]) {
            setErrors(prev => ({
                ...prev,
                [name]: null
            }));
        }
    }, [errors]);

    const handleBlur = useCallback((e) => {
        const { name } = e.target;
        setTouched(prev => ({
            ...prev,
            [name]: true
        }));
    }, []);

    const validateForm = useCallback(() => {
        if (!validationRules) return {};

        const validationErrors = validationRules(formData);
        setErrors(validationErrors || {});
        return validationErrors || {};
    }, [formData, validationRules]);

    const handleSubmit = useCallback(async (onSubmit) => {
        // Mark all fields as touched
        const allTouched = Object.keys(formData).reduce((acc, key) => {
            acc[key] = true;
            return acc;
        }, {});
        setTouched(allTouched);

        // Validate
        const validationErrors = validateForm();
        if (Object.keys(validationErrors).length > 0) {
            return false;
        }

        // Submit
        try {
            setIsSubmitting(true);
            await onSubmit(formData);
            return true;
        } catch (error) {
            console.error('Form submission error:', error);
            return false;
        } finally {
            setIsSubmitting(false);
        }
    }, [formData, validateForm]);

    const resetForm = useCallback(() => {
        setFormData(initialValues);
        setErrors({});
        setTouched({});
        setIsSubmitting(false);
    }, [initialValues]);

    const setFieldValue = useCallback((name, value) => {
        setFormData(prev => ({
            ...prev,
            [name]: value
        }));
    }, []);

    const setFieldError = useCallback((name, error) => {
        setErrors(prev => ({
            ...prev,
            [name]: error
        }));
    }, []);

    return {
        formData,
        errors,
        touched,
        isSubmitting,
        handleChange,
        handleBlur,
        handleSubmit,
        validateForm,
        resetForm,
        setFormData,
        setFieldValue,
        setFieldError
    };
}
