import { Link, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import { useDataFetch, useSearch } from '../../../hooks';
import { LoadingSpinner } from '../../../components/ui/LoadingSpinner';
import { ErrorMessage } from '../../../components/ui/ErrorMessage';
import { SearchBar } from '../../../components/ui/SearchBar';
import { InfoBox } from '../../../components/ui/InfoBox';
import './SitesList.css';

function SitesList() {
  const navigate = useNavigate();

  // Use custom hooks
  const { data: sites, loading, error, refetch, setData: setSites } = useDataFetch(hrApi.getAllSites);
  const { filtered: filteredSites, searchTerm, setSearchTerm } = useSearch(
    sites || [],
    ['name', 'code', 'address', 'siteManagerName']
  );

  const handleDelete = async (id, name) => {
    if (!confirm(`Sei sicuro di voler eliminare la sede "${name}"?`)) {
      return;
    }

    try {
      await hrApi.deleteSite(id);
      setSites(sites.filter(s => s.id !== id));
    } catch (err) {
      console.error('Error deleting site:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
    }
  };

  if (loading) {
    return (
      <div className="sites-list">
        <LoadingSpinner message="Caricamento sedi aziendali..." />
      </div>
    );
  }

  if (error) {
    return (
      <div className="sites-list">
        <ErrorMessage message={error} onRetry={refetch} />
      </div>
    );
  }

  return (
    <div className="sites-list">
      {/* Header */}
      <div className="list-header">
        <div>
          <h1>🏢 Sedi Aziendali</h1>
          <p>Gestione sedi e ubicazioni aziendali</p>
        </div>
        <div className="header-actions">
          <button className="btn-back" onClick={() => navigate('/hr')}>
            ← Torna a HR Dashboard
          </button>
          <button
            onClick={() => navigate('/hr/sites/new')}
            className="btn-primary"
          >
            ➕ Nuova Sede
          </button>
        </div>
      </div>

      {/* Search */}
      <div className="search-section">
        <SearchBar
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          placeholder="Cerca per nome, codice, indirizzo o site manager..."
        />
        <div className="search-stats">
          Visualizzate: <strong>{filteredSites.length}</strong> / {sites.length}
        </div>
      </div>

      {/* Sites Grid */}
      {filteredSites.length === 0 ? (
        <div className="no-data">
          <p>😕 Nessuna sede trovata</p>
          {searchTerm ? (
            <button onClick={() => setSearchTerm('')} className="btn-secondary">
              Rimuovi Filtro
            </button>
          ) : (
            <button onClick={() => navigate('/hr/sites/new')} className="btn-primary">
              Crea Prima Sede
            </button>
          )}
        </div>
      ) : (
        <div className="sites-grid">
          {filteredSites.map(site => (
            <div key={site.id} className="site-card">
              <div className="site-header">
                <div className="site-title">
                  <Link to={`/hr/sites/${site.id}`} className="site-name">
                    {site.name}
                  </Link>
                  {site.code && (
                    <span className="site-code">{site.code}</span>
                  )}
                </div>
                <div className="site-actions">
                  <Link
                    to={`/hr/sites/${site.id}`}
                    className="btn-icon"
                    title="Dettagli"
                  >
                    👁️
                  </Link>
                  <Link
                    to={`/hr/sites/${site.id}/edit`}
                    className="btn-icon"
                    title="Modifica"
                  >
                    ✏️
                  </Link>
                  <button
                    onClick={() => handleDelete(site.id, site.name)}
                    className="btn-icon btn-danger"
                    title="Elimina"
                  >
                    🗑️
                  </button>
                </div>
              </div>

              <div className="site-body">
                {site.address && (
                  <div className="site-info">
                    <span className="info-icon">📍</span>
                    <span className="info-text">{site.address}</span>
                  </div>
                )}

                {site.siteManagerName && (
                  <div className="site-info">
                    <span className="info-icon">👤</span>
                    <span className="info-text">
                      <strong>Site Manager:</strong> {site.siteManagerName}
                    </span>
                  </div>
                )}

                {(site.latitude && site.longitude) && (
                  <div className="site-info">
                    <span className="info-icon">🗺️</span>
                    <span className="info-text">
                      GPS: {site.latitude.toFixed(4)}, {site.longitude.toFixed(4)}
                    </span>
                  </div>
                )}

                <div className="site-info">
                  <span className="info-icon">👥</span>
                  <span className="info-text">
                    <strong>{site.assignedUsersCount || 0}</strong> dipendenti assegnati
                  </span>
                </div>
              </div>

              <div className="site-footer">
                <Link
                  to={`/hr/sites/${site.id}`}
                  className="btn-view-details"
                >
                  Vedi Dettagli →
                </Link>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Info Box */}
      <InfoBox variant="info">
        <h4>Gestione Sedi Aziendali</h4>
        <ul>
          <li><strong>Sedi:</strong> Definisci le ubicazioni operative dell'azienda</li>
          <li><strong>Site Manager:</strong> Assegna un responsabile per ogni sede</li>
          <li><strong>Coordinate GPS:</strong> Opzionali, utili per geolocalizzazione</li>
          <li><strong>Dipendenti:</strong> Assegna dipendenti alle sedi di competenza</li>
        </ul>
      </InfoBox>
    </div>
  );
}

export default SitesList;
