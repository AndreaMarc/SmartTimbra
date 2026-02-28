import { useFormState } from '../../hooks/useFormState';
import { LoadingSpinner, ErrorMessage } from './index';
import './GenericForm.css';

/**
 * GenericForm - Reusable form component
 *
 * @param {Object} props
 * @param {string} props.title - Form title
 * @param {string} props.subtitle - Form subtitle
 * @param {Object} props.initialData - Initial form data
 * @param {Array} props.fields - Array of field configurations
 * @param {Function} props.onSubmit - Submit handler
 * @param {Function} props.onCancel - Cancel handler
 * @param {Object} props.validationRules - Validation rules object
 * @param {boolean} props.isEditMode - Whether in edit mode
 * @param {boolean} props.loading - Loading state for fetching data
 * @param {string} props.error - Error message for fetching
 * @param {string} props.submitText - Custom submit button text
 * @param {string} props.icon - Icon for title
 */
export function GenericForm({
  title,
  subtitle,
  initialData = {},
  fields = [],
  onSubmit,
  onCancel,
  validationRules = {},
  isEditMode = false,
  loading = false,
  error = null,
  submitText,
  icon = '📝'
}) {
  const {
    formData,
    errors,
    touched,
    isSubmitting,
    submitError,
    handleChange,
    handleBlur,
    handleSubmit,
    setFormData
  } = useFormState(initialData, validationRules);

  // Handle form submission
  const onFormSubmit = async (e) => {
    e.preventDefault();
    const success = await handleSubmit(async () => {
      await onSubmit(formData);
    });
    // Form will stay on page if there are errors
    // Parent component handles navigation on success
  };

  // Loading state
  if (loading) {
    return <LoadingSpinner size="large" message="Caricamento..." />;
  }

  // Error state (only for initial load errors)
  if (error && isEditMode) {
    return (
      <div className="generic-form">
        <ErrorMessage
          message={error}
          onRetry={onCancel}
          retryText="Torna alla Lista"
        />
      </div>
    );
  }

  // Render field based on configuration
  const renderField = (field) => {
    const {
      name,
      label,
      type = 'text',
      required = false,
      placeholder = '',
      options = [],
      rows = 3,
      step,
      min,
      max,
      helpText,
      className = ''
    } = field;

    const fieldValue = formData[name] || '';
    const fieldError = touched[name] && errors[name];
    const fieldClass = fieldError ? 'error' : '';

    switch (type) {
      case 'textarea':
        return (
          <div key={name} className={`form-group ${className}`}>
            <label htmlFor={name}>
              {label} {required && <span className="required">*</span>}
            </label>
            <textarea
              id={name}
              name={name}
              value={fieldValue}
              onChange={handleChange}
              onBlur={handleBlur}
              placeholder={placeholder}
              rows={rows}
              className={fieldClass}
            />
            {helpText && <small>{helpText}</small>}
            {fieldError && <span className="error-text">{fieldError}</span>}
          </div>
        );

      case 'select':
        return (
          <div key={name} className={`form-group ${className}`}>
            <label htmlFor={name}>
              {label} {required && <span className="required">*</span>}
            </label>
            <select
              id={name}
              name={name}
              value={fieldValue}
              onChange={handleChange}
              onBlur={handleBlur}
              className={fieldClass}
            >
              <option value="">-- Seleziona --</option>
              {options.map(opt => (
                <option key={opt.value} value={opt.value}>
                  {opt.label}
                </option>
              ))}
            </select>
            {helpText && <small>{helpText}</small>}
            {fieldError && <span className="error-text">{fieldError}</span>}
          </div>
        );

      case 'checkbox':
        return (
          <div key={name} className={`form-group form-group-checkbox ${className}`}>
            <label htmlFor={name}>
              <input
                type="checkbox"
                id={name}
                name={name}
                checked={!!fieldValue}
                onChange={(e) => handleChange({ target: { name, value: e.target.checked } })}
                onBlur={handleBlur}
              />
              <span>{label}</span>
            </label>
            {helpText && <small>{helpText}</small>}
            {fieldError && <span className="error-text">{fieldError}</span>}
          </div>
        );

      case 'date':
      case 'datetime-local':
      case 'number':
      case 'email':
      case 'tel':
      case 'url':
      case 'password':
      case 'text':
      default:
        return (
          <div key={name} className={`form-group ${className}`}>
            <label htmlFor={name}>
              {label} {required && <span className="required">*</span>}
            </label>
            <input
              type={type}
              id={name}
              name={name}
              value={fieldValue}
              onChange={handleChange}
              onBlur={handleBlur}
              placeholder={placeholder}
              step={step}
              min={min}
              max={max}
              className={fieldClass}
            />
            {helpText && <small>{helpText}</small>}
            {fieldError && <span className="error-text">{fieldError}</span>}
          </div>
        );
    }
  };

  // Group fields by section
  const sections = [];
  let currentSection = { title: null, fields: [] };

  fields.forEach(field => {
    if (field.section) {
      // Start new section
      if (currentSection.fields.length > 0) {
        sections.push(currentSection);
      }
      currentSection = {
        title: field.section,
        icon: field.sectionIcon || '📋',
        fields: []
      };
    } else {
      currentSection.fields.push(field);
    }
  });

  // Add last section
  if (currentSection.fields.length > 0) {
    sections.push(currentSection);
  }

  return (
    <div className="generic-form">
      {/* Header */}
      <div className="form-header">
        <div>
          <h1>{icon} {title}</h1>
          {subtitle && <p>{subtitle}</p>}
        </div>
        <button onClick={onCancel} className="btn-secondary">
          ← Indietro
        </button>
      </div>

      {/* Form */}
      <form onSubmit={onFormSubmit} className="form-container">
        {sections.length > 0 ? (
          sections.map((section, idx) => (
            <div key={idx} className="form-section">
              {section.title && <h3>{section.icon} {section.title}</h3>}
              {section.fields.map(field => renderField(field))}
            </div>
          ))
        ) : (
          <div className="form-section">
            {fields.map(field => renderField(field))}
          </div>
        )}

        {/* Submit Error Display */}
        {submitError && (
          <div className="error-banner">
            ⚠️ {submitError}
          </div>
        )}

        {/* Actions */}
        <div className="form-actions">
          <button
            type="button"
            onClick={onCancel}
            className="btn-secondary"
            disabled={isSubmitting}
          >
            Annulla
          </button>
          <button
            type="submit"
            className="btn-primary"
            disabled={isSubmitting}
          >
            {isSubmitting
              ? 'Salvataggio...'
              : (submitText || (isEditMode ? '💾 Salva Modifiche' : '➕ Crea'))
            }
          </button>
        </div>
      </form>
    </div>
  );
}
