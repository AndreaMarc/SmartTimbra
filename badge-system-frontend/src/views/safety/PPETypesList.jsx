import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { ppeService } from '../../services/ppeService';
import './PPEDashboard.css';

function PPETypesList() {
  const navigate = useNavigate();
  const [types, setTypes] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showModal, setShowModal] = useState(false);
  const [editingType, setEditingType] = useState(null);
  const [includeInactive, setIncludeInactive] = useState(false);

  const [formData, setFormData] = useState({
    name: '',
    category: '',
    averageLifespanMonths: '',
    isMandatory: false,
    certificationStandard: '',
    isActive: true
  });

  useEffect(() => {
    loadTypes();
  }, [includeInactive]);

  const loadTypes = async () => {
    try {
      setLoading(true);
      const data = await ppeService.getAllTypes(includeInactive);
      setTypes(data);
      setError(null);
    } catch (err) {
      console.error('Error loading PPE types:', err);
      setError('Errore nel caricamento delle tipologie DPI');
    } finally {
      setLoading(false);
    }
  };

  const handleInputChange = (e) => {
    const { name, value, type, checked } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : value
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const dataToSend = {
        ...formData,
        averageLifespanMonths: formData.averageLifespanMonths ? parseInt(formData.averageLifespanMonths) : null
      };

      if (editingType) {
        await ppeService.updateType(editingType.id, dataToSend);
      } else {
        await ppeService.createType(dataToSend);
      }

      setShowModal(false);
      resetForm();
      loadTypes();
    } catch (err) {
      console.error('Error saving PPE type:', err);
      alert('Errore nel salvataggio della tipologia DPI');
    }
  };

  const handleEdit = (type) => {
    setEditingType(type);
    setFormData({
      name: type.name,
      category: type.category,
      averageLifespanMonths: type.averageLifespanMonths || '',
      isMandatory: type.isMandatory,
      certificationStandard: type.certificationStandard || '',
      isActive: type.isActive
    });
    setShowModal(true);
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Sei sicuro di voler eliminare questa tipologia? Questa azione non può essere annullata.')) {
      return;
    }

    try {
      await ppeService.deleteType(id);
      loadTypes();
    } catch (err) {
      console.error('Error deleting PPE type:', err);
      alert('Errore nell\'eliminazione della tipologia. Potrebbero esserci articoli associati.');
    }
  };

  const resetForm = () => {
    setFormData({
      name: '',
      category: '',
      averageLifespanMonths: '',
      isMandatory: false,
      certificationStandard: '',
      isActive: true
    });
    setEditingType(null);
  };

  const handleCloseModal = () => {
    setShowModal(false);
    resetForm();
  };

  const getCategoryIcon = (category) => {
    const icons = {
      'Head': '🪖',
      'Eyes': '🥽',
      'Ears': '🎧',
      'Hands': '🧤',
      'Feet': '👢',
      'Body': '🦺',
      'Respiratory': '😷',
      'Fall Protection': '🪂'
    };
    return icons[category] || '📦';
  };

  if (loading) {
    return (
      <div className="ppe-dashboard">
        <div className="loading-state">
          <div className="spinner"></div>
          <p>Caricamento tipologie DPI...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="ppe-dashboard">
        <div className="error-message">
          <span>⚠️</span>
          <p>{error}</p>
          <button onClick={loadTypes}>Riprova</button>
        </div>
      </div>
    );
  }

  return (
    <div className="ppe-dashboard">
      {/* Header */}
      <div className="dashboard-header">
        <div className="header-content">
          <h1>📋 Tipologie DPI</h1>
        </div>
        <div className="header-actions">
          <button className="btn-back" onClick={() => navigate('/safety/ppe')}>
            ← Torna a DPI Dashboard
          </button>
          <label style={{ display: 'flex', alignItems: 'center', gap: '8px', fontSize: '14px' }}>
            <input
              type="checkbox"
              checked={includeInactive}
              onChange={(e) => setIncludeInactive(e.target.checked)}
            />
            Mostra inattive
          </label>
          <button className="btn-primary" onClick={() => setShowModal(true)}>
            + Nuova Tipologia
          </button>
        </div>
      </div>

      {/* Types Grid */}
      <div className="stats-grid">
        {types.map(type => (
          <div key={type.id} className={`stat-card ${type.isActive ? 'primary' : 'secondary'}`}>
            <div className="stat-icon">{getCategoryIcon(type.category)}</div>
            <div className="stat-content">
              <div className="stat-value">{type.itemCount || 0}</div>
              <div className="stat-label">{type.name}</div>
              <div style={{ fontSize: '12px', color: '#6b7280', marginTop: '4px' }}>
                {type.category}
                {type.isMandatory && <span style={{ marginLeft: '8px' }}>⚠️ Obbligatorio</span>}
              </div>
              {!type.isActive && (
                <span className="status-badge secondary" style={{ marginTop: '8px' }}>Inattivo</span>
              )}
              <div style={{ marginTop: '12px', display: 'flex', gap: '8px' }}>
                <button className="btn-small" onClick={() => handleEdit(type)}>
                  Modifica
                </button>
                <button
                  className="btn-small"
                  onClick={() => handleDelete(type.id)}
                  style={{ background: '#fee2e2', color: '#991b1b', borderColor: '#fecaca' }}
                >
                  Elimina
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>

      {types.length === 0 && (
        <div className="section-card">
          <div style={{ padding: '60px 20px', textAlign: 'center', color: '#6b7280' }}>
            <div style={{ fontSize: '48px', marginBottom: '16px' }}>📋</div>
            <p>Nessuna tipologia DPI trovata</p>
            <button className="btn-primary" onClick={() => setShowModal(true)} style={{ marginTop: '16px' }}>
              + Crea la prima tipologia
            </button>
          </div>
        </div>
      )}

      {/* Modal */}
      {showModal && (
        <div className="modal-overlay" onClick={handleCloseModal}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>{editingType ? 'Modifica Tipologia DPI' : 'Nuova Tipologia DPI'}</h2>
              <button className="modal-close" onClick={handleCloseModal}>&times;</button>
            </div>

            <form onSubmit={handleSubmit}>
              <div className="form-grid">
                <div className="form-group">
                  <label>Nome *</label>
                  <input
                    type="text"
                    name="name"
                    value={formData.name}
                    onChange={handleInputChange}
                    required
                    placeholder="es. Casco di Sicurezza"
                  />
                </div>

                <div className="form-group">
                  <label>Categoria *</label>
                  <select
                    name="category"
                    value={formData.category}
                    onChange={handleInputChange}
                    required
                  >
                    <option value="">Seleziona categoria...</option>
                    <option value="Head">Testa (Head)</option>
                    <option value="Eyes">Occhi (Eyes)</option>
                    <option value="Ears">Udito (Ears)</option>
                    <option value="Hands">Mani (Hands)</option>
                    <option value="Feet">Piedi (Feet)</option>
                    <option value="Body">Corpo (Body)</option>
                    <option value="Respiratory">Respiratorio (Respiratory)</option>
                    <option value="Fall Protection">Protezione Cadute (Fall Protection)</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>Durata Media (mesi)</label>
                  <input
                    type="number"
                    name="averageLifespanMonths"
                    value={formData.averageLifespanMonths}
                    onChange={handleInputChange}
                    min="1"
                    placeholder="es. 12"
                  />
                  <small>Durata media prevista del DPI</small>
                </div>

                <div className="form-group">
                  <label>Standard/Certificazione</label>
                  <input
                    type="text"
                    name="certificationStandard"
                    value={formData.certificationStandard}
                    onChange={handleInputChange}
                    placeholder="es. EN 397, CE"
                  />
                </div>
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    name="isMandatory"
                    checked={formData.isMandatory}
                    onChange={handleInputChange}
                  />
                  <span>DPI Obbligatorio</span>
                </label>
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    name="isActive"
                    checked={formData.isActive}
                    onChange={handleInputChange}
                  />
                  <span>Tipologia Attiva</span>
                </label>
              </div>

              <div className="modal-actions">
                <button type="button" className="btn-secondary" onClick={handleCloseModal}>
                  Annulla
                </button>
                <button type="submit" className="btn-primary">
                  {editingType ? 'Salva Modifiche' : 'Crea Tipologia'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}

export default PPETypesList;
