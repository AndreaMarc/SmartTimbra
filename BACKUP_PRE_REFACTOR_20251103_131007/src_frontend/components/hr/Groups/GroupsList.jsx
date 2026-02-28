import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './GroupsList.css';

function GroupsList() {
  const navigate = useNavigate();
  const [groups, setGroups] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [searchTerm, setSearchTerm] = useState('');

  useEffect(() => {
    fetchGroups();
  }, []);

  const fetchGroups = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await hrApi.getAllGroups();
      setGroups(data || []);
    } catch (err) {
      console.error('Error fetching groups:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento gruppi');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id, name) => {
    if (!confirm(`Sei sicuro di voler eliminare il gruppo "${name}"?\n\nI membri del gruppo non saranno eliminati, ma perderanno l'associazione al gruppo.`)) {
      return;
    }

    try {
      await hrApi.deleteGroup(id);
      setGroups(groups.filter(g => g.id !== id));
    } catch (err) {
      console.error('Error deleting group:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
    }
  };

  // Filter groups
  const filteredGroups = groups.filter(group => {
    if (!searchTerm) return true;
    const search = searchTerm.toLowerCase();
    return (
      group.name.toLowerCase().includes(search) ||
      group.description?.toLowerCase().includes(search)
    );
  });

  if (loading) {
    return (
      <div className="groups-list">
        <div className="loading">Caricamento gruppi...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="groups-list">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={fetchGroups} className="btn-retry">Riprova</button>
        </div>
      </div>
    );
  }

  return (
    <div className="groups-list">
      {/* Header */}
      <div className="list-header">
        <div>
          <h1>👥 Gruppi</h1>
          <p>Gestione gruppi e team aziendali</p>
        </div>
        <button
          onClick={() => navigate('/hr/groups/new')}
          className="btn-primary"
        >
          ➕ Nuovo Gruppo
        </button>
      </div>

      {/* Search */}
      <div className="search-section">
        <input
          type="text"
          placeholder="🔍 Cerca per nome o descrizione..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          className="search-input"
        />
        <div className="search-stats">
          Visualizzati: <strong>{filteredGroups.length}</strong> / {groups.length}
        </div>
      </div>

      {/* Groups Grid */}
      {filteredGroups.length === 0 ? (
        <div className="no-data">
          <p>😕 Nessun gruppo trovato</p>
          {searchTerm ? (
            <button onClick={() => setSearchTerm('')} className="btn-secondary">
              Rimuovi Filtro
            </button>
          ) : (
            <button onClick={() => navigate('/hr/groups/new')} className="btn-primary">
              Crea Primo Gruppo
            </button>
          )}
        </div>
      ) : (
        <div className="groups-grid">
          {filteredGroups.map(group => (
            <div key={group.id} className="group-card">
              <div className="group-header">
                <div className="group-title">
                  <Link to={`/hr/groups/${group.id}`} className="group-name">
                    {group.name}
                  </Link>
                </div>
                <div className="group-actions">
                  <Link
                    to={`/hr/groups/${group.id}`}
                    className="btn-icon"
                    title="Dettagli"
                  >
                    👁️
                  </Link>
                  <Link
                    to={`/hr/groups/${group.id}/edit`}
                    className="btn-icon"
                    title="Modifica"
                  >
                    ✏️
                  </Link>
                  <button
                    onClick={() => handleDelete(group.id, group.name)}
                    className="btn-icon btn-danger"
                    title="Elimina"
                  >
                    🗑️
                  </button>
                </div>
              </div>

              <div className="group-body">
                {group.description && (
                  <div className="group-description">
                    <p>{group.description}</p>
                  </div>
                )}

                <div className="group-stats">
                  <div className="stat-item">
                    <span className="stat-icon">👥</span>
                    <div className="stat-info">
                      <span className="stat-value">{group.membersCount || 0}</span>
                      <span className="stat-label">Membri</span>
                    </div>
                  </div>

                  {group.leaderName && (
                    <div className="stat-item">
                      <span className="stat-icon">⭐</span>
                      <div className="stat-info">
                        <span className="stat-value">{group.leaderName}</span>
                        <span className="stat-label">Team Leader</span>
                      </div>
                    </div>
                  )}
                </div>
              </div>

              <div className="group-footer">
                <Link
                  to={`/hr/groups/${group.id}`}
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
      <div className="info-box">
        <h4>ℹ️ Gestione Gruppi</h4>
        <ul>
          <li><strong>Gruppi:</strong> Organizza dipendenti in team o reparti</li>
          <li><strong>Team Leader:</strong> Assegna un responsabile per ogni gruppo</li>
          <li><strong>Membri:</strong> Aggiungi e gestisci membri del gruppo</li>
          <li><strong>Flessibilità:</strong> Un dipendente può appartenere a più gruppi</li>
        </ul>
      </div>
    </div>
  );
}

export default GroupsList;
