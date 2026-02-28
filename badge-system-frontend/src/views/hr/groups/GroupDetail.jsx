import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import hrApi from '../../../services/hrApi';
import './GroupDetail.css';

function GroupDetail() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [group, setGroup] = useState(null);
  const [members, setMembers] = useState([]);
  const [allUsers, setAllUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Members management state
  const [showAddMember, setShowAddMember] = useState(false);
  const [selectedUserId, setSelectedUserId] = useState('');
  const [selectedRole, setSelectedRole] = useState('Member');
  const [addingMember, setAddingMember] = useState(false);

  useEffect(() => {
    fetchGroupDetails();
    fetchAllUsers();
  }, [id]);

  const fetchGroupDetails = async () => {
    try {
      setLoading(true);
      setError(null);

      // Fetch group data
      const groupData = await hrApi.getGroupById(id);
      setGroup(groupData);

      // getGroupMembers not implemented yet, set empty for now
      setMembers([]);
    } catch (err) {
      console.error('Error fetching group details:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento gruppo');
    } finally {
      setLoading(false);
    }
  };

  const fetchAllUsers = async () => {
    try {
      // getAllUsers not implemented, fetch from base API
      const response = await fetch('http://localhost:5000/api/users', {
        headers: {
          'Authorization': `Bearer ${localStorage.getItem('token')}`
        }
      });
      const data = await response.json();
      setAllUsers(data || []);
    } catch (err) {
      console.error('Error fetching users:', err);
    }
  };

  const handleDelete = async () => {
    if (!confirm(`Sei sicuro di voler eliminare il gruppo "${group.name}"?\n\nQuesta azione è irreversibile.`)) {
      return;
    }

    try {
      await hrApi.deleteGroup(id);
      navigate('/hr/groups');
    } catch (err) {
      console.error('Error deleting group:', err);
      alert(err.response?.data?.message || 'Errore durante eliminazione');
    }
  };

  const handleAddMember = async () => {
    if (!selectedUserId) {
      alert('Seleziona un utente');
      return;
    }

    setAddingMember(true);
    try {
      await hrApi.addGroupMember(id, {
        userId: parseInt(selectedUserId),
        role: selectedRole
      });

      await fetchGroupDetails();
      setShowAddMember(false);
      setSelectedUserId('');
      setSelectedRole('Member');
    } catch (err) {
      console.error('Error adding member:', err);
      alert(err.response?.data?.message || 'Errore durante aggiunta membro');
    } finally {
      setAddingMember(false);
    }
  };

  const handleRemoveMember = async (userId, userName) => {
    if (!confirm(`Rimuovere ${userName} dal gruppo?`)) {
      return;
    }

    try {
      await hrApi.removeGroupMember(id, userId);
      await fetchGroupDetails();
    } catch (err) {
      console.error('Error removing member:', err);
      alert(err.response?.data?.message || 'Errore durante rimozione membro');
    }
  };

  const handleUpdateMemberRole = async (userId, currentRole) => {
    const newRole = prompt(`Inserisci nuovo ruolo per questo membro:`, currentRole);
    if (!newRole || newRole === currentRole) {
      return;
    }

    try {
      await hrApi.updateGroupMember(id, userId, { role: newRole });
      await fetchGroupDetails();
    } catch (err) {
      console.error('Error updating member role:', err);
      alert(err.response?.data?.message || 'Errore durante aggiornamento ruolo');
    }
  };

  // Available users to add (exclude already members)
  const availableUsers = allUsers.filter(
    user => !members.some(member => member.userId === user.id)
  );

  if (loading) {
    return (
      <div className="group-detail">
        <div className="loading">Caricamento dettagli gruppo...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="group-detail">
        <div className="error-message">
          <h3>Errore</h3>
          <p>{error}</p>
          <button onClick={() => navigate('/hr/groups')} className="btn-secondary">
            Torna alla Lista
          </button>
        </div>
      </div>
    );
  }

  if (!group) {
    return (
      <div className="group-detail">
        <div className="error-message">
          <h3>Gruppo non trovato</h3>
          <p>Il gruppo richiesto non esiste o è stato eliminato.</p>
          <button onClick={() => navigate('/hr/groups')} className="btn-secondary">
            Torna alla Lista
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="group-detail">
      {/* Breadcrumb */}
      <div className="breadcrumb">
        <Link to="/hr">HR Dashboard</Link>
        <span className="separator">›</span>
        <Link to="/hr/groups">Gruppi</Link>
        <span className="separator">›</span>
        <span className="current">{group.name}</span>
      </div>

      {/* Header */}
      <div className="detail-header">
        <div className="header-info">
          <h1>👥 {group.name}</h1>
        </div>
        <div className="header-actions">
          <Link to={`/hr/groups/${id}/edit`} className="btn-primary">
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
          <div className="card-icon">📝</div>
          <div className="card-content">
            <div className="card-label">Descrizione</div>
            <div className="card-value">{group.description || 'Nessuna descrizione'}</div>
          </div>
        </div>

        <div className="info-card">
          <div className="card-icon">⭐</div>
          <div className="card-content">
            <div className="card-label">Team Leader</div>
            <div className="card-value">{group.leaderName || 'Nessuno'}</div>
          </div>
        </div>

        <div className="info-card">
          <div className="card-icon">👥</div>
          <div className="card-content">
            <div className="card-label">Membri</div>
            <div className="card-value">{members.length}</div>
          </div>
        </div>
      </div>

      {/* Members Section */}
      <div className="members-section">
        <div className="section-header">
          <h3>👥 Membri del Gruppo ({members.length})</h3>
          {!showAddMember && (
            <button
              onClick={() => setShowAddMember(true)}
              className="btn-primary"
              disabled={availableUsers.length === 0}
            >
              ➕ Aggiungi Membro
            </button>
          )}
        </div>

        {/* Add Member Form */}
        {showAddMember && (
          <div className="add-member-form">
            <h4>Aggiungi Nuovo Membro</h4>
            <div className="form-row">
              <div className="form-group">
                <label>Seleziona Utente</label>
                <select
                  value={selectedUserId}
                  onChange={(e) => setSelectedUserId(e.target.value)}
                >
                  <option value="">-- Seleziona --</option>
                  {availableUsers.map(user => (
                    <option key={user.id} value={user.id}>
                      {user.fullName || user.username} - {user.role}
                    </option>
                  ))}
                </select>
              </div>
              <div className="form-group">
                <label>Ruolo nel Gruppo</label>
                <input
                  type="text"
                  value={selectedRole}
                  onChange={(e) => setSelectedRole(e.target.value)}
                  placeholder="es: Member, Coordinator, etc."
                />
              </div>
            </div>
            <div className="form-actions">
              <button
                onClick={() => {
                  setShowAddMember(false);
                  setSelectedUserId('');
                  setSelectedRole('Member');
                }}
                className="btn-secondary"
                disabled={addingMember}
              >
                Annulla
              </button>
              <button
                onClick={handleAddMember}
                className="btn-primary"
                disabled={addingMember || !selectedUserId}
              >
                {addingMember ? 'Aggiunta...' : '➕ Aggiungi'}
              </button>
            </div>
          </div>
        )}

        {/* Members Table */}
        {members.length === 0 ? (
          <div className="no-data">
            <p>Nessun membro nel gruppo</p>
            <button
              onClick={() => setShowAddMember(true)}
              className="btn-primary"
              disabled={availableUsers.length === 0}
            >
              ➕ Aggiungi Primo Membro
            </button>
          </div>
        ) : (
          <div className="members-table">
            <table>
              <thead>
                <tr>
                  <th>Nome</th>
                  <th>Username</th>
                  <th>Ruolo Sistema</th>
                  <th>Ruolo Gruppo</th>
                  <th>Email</th>
                  <th>Azioni</th>
                </tr>
              </thead>
              <tbody>
                {members.map(member => (
                  <tr key={member.userId}>
                    <td>
                      <strong>{member.userFullName || '-'}</strong>
                    </td>
                    <td>{member.userName}</td>
                    <td>
                      <span className={`role-badge ${member.userRole?.toLowerCase()}`}>
                        {member.userRole}
                      </span>
                    </td>
                    <td>
                      <span className="group-role" title="Click per modificare">
                        {member.role || 'Member'}
                      </span>
                    </td>
                    <td>{member.userEmail || '-'}</td>
                    <td>
                      <div className="action-buttons">
                        <button
                          onClick={() => handleUpdateMemberRole(member.userId, member.role)}
                          className="btn-icon"
                          title="Modifica Ruolo"
                        >
                          ✏️
                        </button>
                        <button
                          onClick={() => handleRemoveMember(member.userId, member.userFullName || member.userName)}
                          className="btn-icon btn-danger"
                          title="Rimuovi"
                        >
                          🗑️
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Group Info */}
      <div className="info-section">
        <h3>ℹ️ Informazioni Gruppo</h3>
        <div className="info-grid">
          <div className="info-item">
            <span className="info-label">ID Gruppo:</span>
            <span className="info-value">{group.id}</span>
          </div>
          <div className="info-item">
            <span className="info-label">Nome:</span>
            <span className="info-value">{group.name}</span>
          </div>
          {group.createdAt && (
            <div className="info-item">
              <span className="info-label">Creato il:</span>
              <span className="info-value">
                {new Date(group.createdAt).toLocaleDateString('it-IT')}
              </span>
            </div>
          )}
          {group.updatedAt && (
            <div className="info-item">
              <span className="info-label">Ultima modifica:</span>
              <span className="info-value">
                {new Date(group.updatedAt).toLocaleDateString('it-IT')}
              </span>
            </div>
          )}
        </div>
      </div>

      {/* Actions Footer */}
      <div className="detail-footer">
        <button onClick={() => navigate('/hr/groups')} className="btn-secondary">
          ← Torna alla Lista
        </button>
        <div className="footer-actions">
          <Link to={`/hr/groups/${id}/edit`} className="btn-primary">
            ✏️ Modifica Gruppo
          </Link>
          <button onClick={handleDelete} className="btn-danger">
            🗑️ Elimina Gruppo
          </button>
        </div>
      </div>
    </div>
  );
}

export default GroupDetail;
