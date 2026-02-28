import React, { useState, useEffect } from 'react';
import { departmentsService } from '../../services/departments';
import { usersService } from '../../services/users';
import './Admin.css';

const DepartmentManagement = () => {
  const [departments, setDepartments] = useState([]);
  const [managers, setManagers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingDept, setEditingDept] = useState(null);
  const [message, setMessage] = useState(null);

  const [formData, setFormData] = useState({
    name: '',
    description: '',
    managerId: '',
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [deptsData, usersData] = await Promise.all([
        departmentsService.getAllDepartments(),
        usersService.getAllUsers(),
      ]);

      setDepartments(deptsData);
      // Filtra solo manager e admin per la selezione
      setManagers(usersData.filter((u) => u.role === 'Manager' || u.role === 'Admin'));
    } catch (error) {
      setMessage({ type: 'error', text: 'Errore nel caricamento dei dati' });
    } finally {
      setLoading(false);
    }
  };

  const handleOpenModal = (dept = null) => {
    if (dept) {
      setEditingDept(dept);
      setFormData({
        name: dept.name,
        description: dept.description || '',
        managerId: dept.managerId || '',
      });
    } else {
      setEditingDept(null);
      setFormData({
        name: '',
        description: '',
        managerId: '',
      });
    }
    setShowModal(true);
  };

  const handleCloseModal = () => {
    setShowModal(false);
    setEditingDept(null);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      const data = {
        ...formData,
        managerId: formData.managerId ? parseInt(formData.managerId) : null,
      };

      if (editingDept) {
        await departmentsService.updateDepartment(editingDept.id, data);
        setMessage({ type: 'success', text: 'Reparto aggiornato con successo!' });
      } else {
        await departmentsService.createDepartment(data);
        setMessage({ type: 'success', text: 'Reparto creato con successo!' });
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

  const handleDelete = async (deptId) => {
    if (!window.confirm('Sei sicuro di voler eliminare questo reparto?'))
      return;

    try {
      await departmentsService.deleteDepartment(deptId);
      setMessage({ type: 'success', text: 'Reparto eliminato con successo!' });
      loadData();
    } catch (error) {
      setMessage({ type: 'error', text: 'Errore nell\'eliminazione' });
    }
  };

  if (loading) {
    return <div className="loading">Caricamento...</div>;
  }

  return (
    <div className="department-management">
      <div className="page-header">
        <h1>🏢 Gestione Reparti</h1>
        <button className="btn btn-primary" onClick={() => handleOpenModal()}>
          + Nuovo Reparto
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

      <div className="departments-grid">
        {departments.map((dept) => (
          <div key={dept.id} className="department-card">
            <div className="card-header">
              <h3>{dept.name}</h3>
              <div className="card-actions">
                <button
                  className="btn-icon btn-edit"
                  onClick={() => handleOpenModal(dept)}
                  title="Modifica"
                >
                  ✏️
                </button>
                <button
                  className="btn-icon btn-delete"
                  onClick={() => handleDelete(dept.id)}
                  title="Elimina"
                >
                  🗑️
                </button>
              </div>
            </div>

            <div className="card-body">
              {dept.description && (
                <p className="dept-description">{dept.description}</p>
              )}

              <div className="dept-info">
                <div className="info-item">
                  <span className="label">👔 Manager:</span>
                  <span className="value">{dept.managerName || 'Non assegnato'}</span>
                </div>
                <div className="info-item">
                  <span className="label">👥 Dipendenti:</span>
                  <span className="value">{dept.employeeCount}</span>
                </div>
              </div>
            </div>
          </div>
        ))}

        {departments.length === 0 && (
          <div className="empty-state">
            <p>Nessun reparto presente</p>
            <button className="btn btn-primary" onClick={() => handleOpenModal()}>
              Crea il primo reparto
            </button>
          </div>
        )}
      </div>

      {showModal && (
        <div className="modal-overlay" onClick={handleCloseModal}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>{editingDept ? 'Modifica Reparto' : 'Nuovo Reparto'}</h2>
              <button className="modal-close" onClick={handleCloseModal}>
                ×
              </button>
            </div>

            <form onSubmit={handleSubmit} className="modal-form">
              <div className="form-group">
                <label>Nome Reparto *</label>
                <input
                  type="text"
                  value={formData.name}
                  onChange={(e) =>
                    setFormData({ ...formData, name: e.target.value })
                  }
                  required
                  placeholder="es. IT Department"
                />
              </div>

              <div className="form-group">
                <label>Descrizione</label>
                <textarea
                  value={formData.description}
                  onChange={(e) =>
                    setFormData({ ...formData, description: e.target.value })
                  }
                  rows={3}
                  placeholder="Breve descrizione del reparto..."
                />
              </div>

              <div className="form-group">
                <label>Manager Responsabile</label>
                <select
                  value={formData.managerId}
                  onChange={(e) =>
                    setFormData({ ...formData, managerId: e.target.value })
                  }
                >
                  <option value="">Nessuno</option>
                  {managers.map((manager) => (
                    <option key={manager.id} value={manager.id}>
                      {manager.fullName} ({manager.role})
                    </option>
                  ))}
                </select>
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
                  {editingDept ? 'Aggiorna' : 'Crea'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default DepartmentManagement;
