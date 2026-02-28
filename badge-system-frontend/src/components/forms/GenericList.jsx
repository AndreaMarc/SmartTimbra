import React from 'react';
import { useNavigate } from 'react-router-dom';
import { useDataFetch, useSearch } from '../../hooks';
import { LoadingSpinner, ErrorMessage, SearchBar, InfoBox } from './';
import styles from './GenericList.module.css';

/**
 * Generic List Component - Reusable list component with search, filtering, and CRUD operations
 *
 * @param {Object} props
 * @param {string} props.title - Page title (e.g., "Sedi Aziendali")
 * @param {string} props.icon - Icon to display (e.g., "🏢")
 * @param {string} props.description - Page description
 * @param {Function} props.fetchFunction - Async function to fetch data
 * @param {Function} props.deleteFunction - Async function to delete item
 * @param {string} props.createRoute - Route for creating new item
 * @param {string} props.detailRoute - Route pattern for item details (e.g., "/hr/sites/:id")
 * @param {Array<string>} props.searchFields - Fields to search in (e.g., ['name', 'code', 'address'])
 * @param {Function} props.renderCard - Function to render individual card: (item) => JSX
 * @param {Object|JSX} props.infoContent - Content for info box at bottom
 * @param {string} props.deleteConfirmMessage - Custom delete confirmation message: (item) => string
 * @param {string} props.className - Additional CSS class
 */
export function GenericList({
  title,
  icon,
  description,
  fetchFunction,
  deleteFunction,
  createRoute,
  detailRoute,
  searchFields = [],
  renderCard,
  infoContent,
  deleteConfirmMessage,
  className = ''
}) {
  const navigate = useNavigate();

  // Fetch data
  const { data, loading, error, refetch, setData } = useDataFetch(fetchFunction);

  // Search/filter
  const { filtered, searchTerm, setSearchTerm, clearSearch } = useSearch(data || [], searchFields);

  // Delete handler
  const handleDelete = async (item) => {
    const message = deleteConfirmMessage
      ? deleteConfirmMessage(item)
      : `Sei sicuro di voler eliminare "${item.name}"?`;

    if (!confirm(message)) {
      return;
    }

    try {
      await deleteFunction(item.id);
      setData(data.filter(d => d.id !== item.id));
    } catch (err) {
      console.error('Error deleting item:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
    }
  };

  // Loading state
  if (loading) {
    return (
      <div className={`${styles.container} ${className}`}>
        <LoadingSpinner message={`Caricamento ${title.toLowerCase()}...`} />
      </div>
    );
  }

  // Error state
  if (error) {
    return (
      <div className={`${styles.container} ${className}`}>
        <ErrorMessage message={error} onRetry={refetch} />
      </div>
    );
  }

  return (
    <div className={`${styles.container} ${className}`}>
      {/* Header */}
      <div className={styles.header}>
        <div className={styles.headerText}>
          <h1>
            {icon && <span className={styles.icon}>{icon}</span>}
            {title}
          </h1>
          {description && <p className={styles.description}>{description}</p>}
        </div>
        {createRoute && (
          <button
            onClick={() => navigate(createRoute)}
            className={styles.createButton}
          >
            ➕ Nuovo
          </button>
        )}
      </div>

      {/* Search Section */}
      <div className={styles.searchSection}>
        <SearchBar
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          placeholder={`Cerca ${title.toLowerCase()}...`}
        />
        <div className={styles.searchStats}>
          Visualizzati: <strong>{filtered.length}</strong> / {data.length}
        </div>
      </div>

      {/* Items Grid */}
      {filtered.length === 0 ? (
        <div className={styles.noData}>
          <p>😕 Nessun elemento trovato</p>
          {searchTerm ? (
            <button onClick={clearSearch} className={styles.secondaryButton}>
              Rimuovi Filtro
            </button>
          ) : createRoute ? (
            <button onClick={() => navigate(createRoute)} className={styles.createButton}>
              Crea Primo Elemento
            </button>
          ) : null}
        </div>
      ) : (
        <div className={styles.grid}>
          {filtered.map(item => (
            <div key={item.id}>
              {renderCard(item, { handleDelete, navigate, detailRoute })}
            </div>
          ))}
        </div>
      )}

      {/* Info Box */}
      {infoContent && (
        <InfoBox variant="info">
          {infoContent}
        </InfoBox>
      )}
    </div>
  );
}
