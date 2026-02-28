import React, { useState, useEffect } from 'react';
import { usersService } from '../../services/users';
import { departmentsService } from '../../services/departments';
import './Admin.css';

const UserManagement = () => {
  const [users, setUsers] = useState([]);
  const [departments, setDepartments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingUser, setEditingUser] = useState(null);
  const [message, setMessage] = useState(null);

  const [formData, setFormData] = useState({
    username: '',
    password: '',
    email: '',
    firstName: '',
    lastName: '',
    role: 'Employee',
    departmentId: '',
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [usersData, deptsData] = await Promise.all([
        usersService.getAllUsers(),
        departmentsService.getAllDepartments(),
      ]);
      setUsers(usersData);
      setDepartments(deptsData);
    } catch (error) {
      setMessage({ type: 'error', text: 'Errore nel caricamento dei dati' });
    } finally {
      setLoading(false);
    }
  };

  const handleOpenModal = (user = null) => {
    if (user) {
      setEditingUser(user);
      setFormData({
        username: user.username,
        password: '',
        email: user.email,
        firstName: user.firstName,
        lastName: user.lastName,
        role: user.role,
        departmentId: user.departmentId || '',
      });
    } else {
      setEditingUser(null);
      setFormData({
        username: '',
        password: '',
        email: '',
        firstName: '',
        lastName: '',
        role: 'Employee',
        departmentId: '',
      });
    }
    setShowModal(true);
  };

  const handleCloseModal = () => {
    setShowModal(false);
    setEditingUser(null);
    setFormData({
      username: '',
      password: '',
      email: '',
      firstName: '',
      lastName: '',
      role: 'Employee',
      departmentId: '',
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      if (editingUser) {
        // Update user
        const updateData = { ...formData };
        if (!updateData.password) delete updateData.password;
        if (!updateData.departmentId) updateData.departmentId = null;

        await usersService.updateUser(editingUser.id, updateData);
        setMessage({ type: 'success', text: 'Utente aggiornato con successo!' });
      } else {
        // Create user
        const createData = { ...formData };
        if (!createData.departmentId) createData.departmentId = null;
        else createData.departmentId = parseInt(createData.departmentId);

        await usersService.createUser(createData);
        setMessage({ type: 'success', text: 'Utente creato con successo!' });
      }

      handleCloseModal();
      loadData();
    } catch (error) {
      setMessage({
        type: 'error',
        text: error.response?.data?.message || 'Errore nell\'operazione',
      });
    }
  };

  const handleDelete = async (userId) => {
    if (!window.confirm('Sei sicuro di voler disattivare questo utente?'))
      return;

    try {
      await usersService.deleteUser(userId);
      setMessage({ type: 'success', text: 'Utente disattivato con successo!' });
      loadData();
    } catch (error) {
      setMessage({ type: 'error', text: 'Errore nella disattivazione' });
    }
  };

  const handleDownloadQR = async (userId) => {
    try {
      const qrUrl = await usersService.getUserQRCode(userId);
      const link = document.createElement('a');
      link.href = qrUrl;
      link.download = `badge-qr-${userId}.png`;
      link.click();
    } catch (error) {
      setMessage({ type: 'error', text: 'Errore nel download del QR code' });
    }
  };

  if (loading) {
    return <div className="loading">Caricamento...</div>;
  }

  return (
    <div className="user-management">
      <div className="page-header">
        <h1>👥 Gestione Utenti</h1>
        <button className="btn btn-primary" onClick={() => handleOpenModal()}>
          + Nuovo Utente
        </button>
      </div>

      {message && (
        <div className={`alert alert-${message.type}`}>
          {message.text}
          <button className="alert-close" onClick={() => setMessage(null)}>
            ×
          </button>
        </div>
      )}

      <div className="table-container">
        <table className="data-table">
          <thead>
            <tr>
              <th>Username</th>
              <th>Nome Completo</th>
              <th>Email</th>
              <th>Ruolo</th>
              <th>Reparto</th>
              <th>Badge Code</th>
              <th>Azioni</th>
            </tr>
          </thead>
          <tbody>
            {users.map((user) => (
              <tr key={user.id}>
                <td>{user.username}</td>
                <td>{user.fullName}</td>
                <td>{user.email}</td>
                <td>
                  <span className={`badge badge-${user.role.toLowerCase()}`}>
                    {user.role}
                  </span>
                </td>
                <td>{user.departmentName || '-'}</td>
                <td>
                  <code className="badge-code">{user.badgeCode}</code>
                </td>
                <td>
                  <div className="action-buttons">
                    <button
                      className="btn-icon btn-edit"
                      onClick={() => handleOpenModal(user)}
                      title="Modifica"
                    >
                      ✏️
                    </button>
                    <button
                      className="btn-icon btn-qr"
                      onClick={() => handleDownloadQR(user.id)}
                      title="Scarica QR"
                    >
                      📥
                    </button>
                    <button
                      className="btn-icon btn-delete"
                      onClick={() => handleDelete(user.id)}
                      title="Disattiva"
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

      {showModal && (
        <div className="modal-overlay" onClick={handleCloseModal}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>{editingUser ? 'Modifica Utente' : 'Nuovo Utente'}</h2>
              <button className="modal-close" onClick={handleCloseModal}>
                ×
              </button>
            </div>

            <form onSubmit={handleSubmit} className="modal-form">
              <div className="form-row">
                <div className="form-group">
                  <label>Username *</label>
                  <input
                    type="text"
                    value={formData.username}
                    onChange={(e) =>
                      setFormData({ ...formData, username: e.target.value })
                    }
                    disabled={editingUser}
                    required
                  />
                </div>

                <div className="form-group">
                  <label>
                    Password {!editingUser && '*'}{' '}
                    {editingUser && '(lascia vuoto per non modificare)'}
                  </label>
                  <input
                    type="password"
                    value={formData.password}
                    onChange={(e) =>
                      setFormData({ ...formData, password: e.target.value })
                    }
                    required={!editingUser}
                    minLength={6}
                  />
                </div>
              </div>

              <div className="form-row">
                <div className="form-group">
                  <label>Nome *</label>
                  <input
                    type="text"
                    value={formData.firstName}
                    onChange={(e) =>
                      setFormData({ ...formData, firstName: e.target.value })
                    }
                    required
                  />
                </div>

                <div className="form-group">
                  <label>Cognome *</label>
                  <input
                    type="text"
                    value={formData.lastName}
                    onChange={(e) =>
                      setFormData({ ...formData, lastName: e.target.value })
                    }
                    required
                  />
                </div>
              </div>

              <div className="form-group">
                <label>Email *</label>
                <input
                  type="email"
                  value={formData.email}
                  onChange={(e) =>
                    setFormData({ ...formData, email: e.target.value })
                  }
                  required
                />
              </div>

              <div className="form-row">
                <div className="form-group">
                  <label>Ruolo *</label>
                  <select
                    value={formData.role}
                    onChange={(e) =>
                      setFormData({ ...formData, role: e.target.value })
                    }
                    required
                  >
                    <option value="Employee">Employee</option>
                    <option value="Manager">Manager</option>
                    <option value="Admin">Admin</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>Reparto</label>
                  <select
                    value={formData.departmentId}
                    onChange={(e) =>
                      setFormData({ ...formData, departmentId: e.target.value })
                    }
                  >
                    <option value="">Nessuno</option>
                    {departments.map((dept) => (
                      <option key={dept.id} value={dept.id}>
                        {dept.name}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className="modal-footer">
                <button
                  type="button"
                  className="btn btn-secondary"
                  onClick={handleCloseModal}
                >
                  Annulla
                </button>
                <button type="submit" className="btn btn-primary">
                  {editingUser ? 'Aggiorna' : 'Crea'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default UserManagement;
