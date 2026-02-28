import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './SiteDetail.css';

function SiteDetail() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [site, setSite] = useState(null);
  const [assignedUsers, setAssignedUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetchSiteDetails();
  }, [id]);

  const fetchSiteDetails = async () => {
    try {
      setLoading(true);
      setError(null);

      // Fetch site data
      const siteData = await hrApi.getSiteById(id);
      setSite(siteData);

      // getUsersBySite is not implemented yet, set empty array for now
      setAssignedUsers([]);
    } catch (err) {
      console.error('Error fetching site details:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento sede');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async () => {
    if (!confirm(`Sei sicuro di voler eliminare la sede "${site.name}"?\n\nQuesta azione è irreversibile.`)) {
      return;
    }

    try {
      await hrApi.deleteSite(id);
      navigate('/hr/sites');
    } catch (err) {
      console.error('Error deleting site:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
    }
  };

  if (loading) {
    return (
      <div className="site-detail">
        <div className="loading">Caricamento dettagli sede...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="site-detail">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={() => navigate('/hr/sites')} className="btn-secondary">
            Torna alla Lista
          </button>
        </div>
      </div>
    );
  }

  if (!site) {
    return (
      <div className="site-detail">
        <div className="error-message">
          <h3>Sede non trovata</h3>
          <p>La sede richiesta non esiste o è stata eliminata.</p>
          <button onClick={() => navigate('/hr/sites')} className="btn-secondary">
            Torna alla Lista
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="site-detail">
      {/* Breadcrumb */}
      <div className="breadcrumb">
        <Link to="/hr">HR Dashboard</Link>
        <span className="separator">›</span>
        <Link to="/hr/sites">Sedi</Link>
        <span className="separator">›</span>
        <span className="current">{site.name}</span>
      </div>

      {/* Header */}
      <div className="detail-header">
        <div className="header-info">
          <h1>🏢 {site.name}</h1>
          {site.code && (
            <span className="site-code">{site.code}</span>
          )}
        </div>
        <div className="header-actions">
          <Link to={`/hr/sites/${id}/edit`} className="btn-primary">
            ✏️ Modifica
          </Link>
          <button onClick={handleDelete} className="btn-danger">
            🗑️ Elimina
          </button>
        </div>
      </div>

      {/* Info Cards */}
      <div className="info-cards">
        <div className="info-card">
          <div className="card-icon">📍</div>
          <div className="card-content">
            <div className="card-label">Indirizzo</div>
            <div className="card-value">{site.address || 'Non specificato'}</div>
          </div>
        </div>

        <div className="info-card">
          <div className="card-icon">👤</div>
          <div className="card-content">
            <div className="card-label">Site Manager</div>
            <div className="card-value">{site.siteManagerName || 'Nessuno'}</div>
          </div>
        </div>

        <div className="info-card">
          <div className="card-icon">👥</div>
          <div className="card-content">
            <div className="card-label">Dipendenti Assegnati</div>
            <div className="card-value">{assignedUsers.length}</div>
          </div>
        </div>

        {(site.latitude && site.longitude) && (
          <div className="info-card">
            <div className="card-icon">🗺️</div>
            <div className="card-content">
              <div className="card-label">Coordinate GPS</div>
              <div className="card-value gps-coords">
                {site.latitude.toFixed(6)}, {site.longitude.toFixed(6)}
              </div>
            </div>
          </div>
        )}
      </div>

      {/* GPS Map (if coordinates available) */}
      {(site.latitude && site.longitude) && (
        <div className="map-section">
          <h3>🗺️ Posizione sulla Mappa</h3>
          <div className="map-container">
            <a
              href={`https://www.google.com/maps?q=${site.latitude},${site.longitude}`}
              target="_blank"
              rel="noopener noreferrer"
              className="map-link"
            >
              <div className="map-placeholder">
                <div className="map-icon">📍</div>
                <div className="map-text">
                  <strong>Apri in Google Maps</strong>
                  <span>Lat: {site.latitude.toFixed(6)}, Lng: {site.longitude.toFixed(6)}</span>
                </div>
              </div>
            </a>
          </div>
        </div>
      )}

      {/* Assigned Users */}
      <div className="users-section">
        <div className="section-header">
          <h3>👥 Dipendenti Assegnati ({assignedUsers.length})</h3>
        </div>

        {assignedUsers.length === 0 ? (
          <div className="no-data">
            <p>Nessun dipendente assegnato a questa sede</p>
          </div>
        ) : (
          <div className="users-table">
            <table>
              <thead>
                <tr>
                  <th>Nome</th>
                  <th>Username</th>
                  <th>Ruolo</th>
                  <th>Email</th>
                  <th>Dipartimento</th>
                </tr>
              </thead>
              <tbody>
                {assignedUsers.map(user => (
                  <tr key={user.id}>
                    <td>
                      <strong>{user.fullName || '-'}</strong>
                    </td>
                    <td>{user.username}</td>
                    <td>
                      <span className={`role-badge ${user.role.toLowerCase()}`}>
                        {user.role}
                      </span>
                    </td>
                    <td>{user.email || '-'}</td>
                    <td>{user.departmentName || '-'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Site Info */}
      <div className="info-section">
        <h3>ℹ️ Informazioni Sede</h3>
        <div className="info-grid">
          <div className="info-item">
            <span className="info-label">ID Sede:</span>
            <span className="info-value">{site.id}</span>
          </div>
          <div className="info-item">
            <span className="info-label">Codice:</span>
            <span className="info-value">{site.code || 'Non specificato'}</span>
          </div>
          {site.createdAt && (
            <div className="info-item">
              <span className="info-label">Creata il:</span>
              <span className="info-value">
                {new Date(site.createdAt).toLocaleDateString('it-IT')}
              </span>
            </div>
          )}
          {site.updatedAt && (
            <div className="info-item">
              <span className="info-label">Ultima modifica:</span>
              <span className="info-value">
                {new Date(site.updatedAt).toLocaleDateString('it-IT')}
              </span>
            </div>
          )}
        </div>
      </div>

      {/* Actions Footer */}
      <div className="detail-footer">
        <button onClick={() => navigate('/hr/sites')} className="btn-secondary">
          ← Torna alla Lista
        </button>
        <div className="footer-actions">
          <Link to={`/hr/sites/${id}/edit`} className="btn-primary">
            ✏️ Modifica Sede
          </Link>
          <button onClick={handleDelete} className="btn-danger">
            🗑️ Elimina Sede
          </button>
        </div>
      </div>
    </div>
  );
}

export default SiteDetail;
