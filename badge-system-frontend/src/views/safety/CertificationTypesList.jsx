import React, { useState, useEffect } from 'react';
import { certificationService } from '../../services/certificationService';
import './PPEDashboard.css';

function CertificationTypesList() {
  const [types, setTypes] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showModal, setShowModal] = useState(false);
  const [editingType, setEditingType] = useState(null);
  const [includeInactive, setIncludeInactive] = useState(false);

  const [formData, setFormData] = useState({
    name: '',
    category: '',
    requiresRenewal: true,
    validityMonths: '',
    alertDaysBeforeExpiry: '30',
    isMandatory: false,
    requiresDocument: true,
    description: '',
    isActive: true
  });

  useEffect(() => {
    loadTypes();
  }, [includeInactive]);

  const loadTypes = async () => {
    try {
      setLoading(true);
      const data = await certificationService.getAllTypes(includeInactive);
      setTypes(data);
      setError(null);
    } catch (err) {
      console.error('Error loading certification types:', err);
      setError('Errore nel caricamento delle tipologie di certificazioni');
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
        validityMonths: formData.validityMonths ? parseInt(formData.validityMonths) : null,
        alertDaysBeforeExpiry: parseInt(formData.alertDaysBeforeExpiry)
      };

      if (editingType) {
        await certificationService.updateType(editingType.id, dataToSend);
      } else {
        await certificationService.createType(dataToSend);
      }

      setShowModal(false);
      resetForm();
      loadTypes();
    } catch (err) {
      console.error('Error saving certification type:', err);
      alert('Errore nel salvataggio della tipologia di certificazione');
    }
  };

  const handleEdit = (type) => {
    setEditingType(type);
    setFormData({
      name: type.name,
      category: type.category,
      requiresRenewal: type.requiresRenewal,
      validityMonths: type.validityMonths || '',
      alertDaysBeforeExpiry: type.alertDaysBeforeExpiry.toString(),
      isMandatory: type.isMandatory,
      requiresDocument: type.requiresDocument,
      description: type.description || '',
      isActive: type.isActive
    });
    setShowModal(true);
  };

  const resetForm = () => {
    setFormData({
      name: '',
      category: '',
      requiresRenewal: true,
      validityMonths: '',
      alertDaysBeforeExpiry: '30',
      isMandatory: false,
      requiresDocument: true,
      description: '',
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
      'Safety': '🦺',
      'Professional': '🎓',
      'Medical': '⚕️',
      'Legal': '⚖️',
      'Technical': '🔧',
      'Driving': '🚗',
      'Other': '📋'
    };
    return icons[category] || '📋';
  };

  const getCategoryLabel = (category) => {
    const labels = {
      'Safety': 'Sicurezza',
      'Professional': 'Professionale',
      'Medical': 'Medica',
      'Legal': 'Legale',
      'Technical': 'Tecnica',
      'Driving': 'Guida',
      'Other': 'Altro'
    };
    return labels[category] || category;
  };

  if (loading) {
    return (
      <div className="ppe-dashboard">
        <div className="loading-state">
          <div className="spinner"></div>
          <p>Caricamento tipologie certificazioni...</p>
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
        <h1>🎓 Tipologie Certificazioni</h1>
        <div className="header-actions">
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
          <div key={type.id} className={`stat-card ${type.isActive ? 'info' : 'secondary'}`}>
            <div className="stat-icon">{getCategoryIcon(type.category)}</div>
            <div className="stat-content">
              <div className="stat-value">{type.certificationCount || 0}</div>
              <div className="stat-label">{type.name}</div>
              <div style={{ fontSize: '12px', color: '#6b7280', marginTop: '4px' }}>
                {getCategoryLabel(type.category)}
                {type.isMandatory && <span style={{ marginLeft: '8px' }}>⚠️ Obbligatorio</span>}
              </div>
              {type.validityMonths && (
                <div style={{ fontSize: '12px', color: '#6b7280', marginTop: '4px' }}>
                  Validità: {type.validityMonths} mesi
                </div>
              )}
              {!type.isActive && (
                <span className="status-badge secondary" style={{ marginTop: '8px' }}>Inattivo</span>
              )}
              <div style={{ marginTop: '12px', display: 'flex', gap: '8px' }}>
                <button className="btn-small" onClick={() => handleEdit(type)}>
                  Modifica
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>

      {types.length === 0 && (
        <div className="section-card">
          <div style={{ padding: '60px 20px', textAlign: 'center', color: '#6b7280' }}>
            <div style={{ fontSize: '48px', marginBottom: '16px' }}>🎓</div>
            <p>Nessuna tipologia di certificazione trovata</p>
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
              <h2>{editingType ? 'Modifica Tipologia Certificazione' : 'Nuova Tipologia Certificazione'}</h2>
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
                    placeholder="es. Patentino Carrello Elevatore"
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
                    <option value="Safety">Sicurezza</option>
                    <option value="Professional">Professionale</option>
                    <option value="Medical">Medica</option>
                    <option value="Legal">Legale</option>
                    <option value="Technical">Tecnica</option>
                    <option value="Driving">Guida</option>
                    <option value="Other">Altro</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>Validità (mesi)</label>
                  <input
                    type="number"
                    name="validityMonths"
                    value={formData.validityMonths}
                    onChange={handleInputChange}
                    min="1"
                    placeholder="es. 60"
                  />
                  <small>Lasciare vuoto se non ha scadenza</small>
                </div>

                <div className="form-group">
                  <label>Preavviso Scadenza (giorni) *</label>
                  <input
                    type="number"
                    name="alertDaysBeforeExpiry"
                    value={formData.alertDaysBeforeExpiry}
                    onChange={handleInputChange}
                    required
                    min="1"
                  />
                  <small>Giorni prima della scadenza per l'alert</small>
                </div>
              </div>

              <div className="form-group">
                <label>Descrizione</label>
                <textarea
                  name="description"
                  value={formData.description}
                  onChange={handleInputChange}
                  rows="3"
                  placeholder="Descrizione della certificazione..."
                />
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    name="requiresRenewal"
                    checked={formData.requiresRenewal}
                    onChange={handleInputChange}
                  />
                  <span>Richiede Rinnovo</span>
                </label>
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    name="isMandatory"
                    checked={formData.isMandatory}
                    onChange={handleInputChange}
                  />
                  <span>Certificazione Obbligatoria</span>
                </label>
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    name="requiresDocument"
                    checked={formData.requiresDocument}
                    onChange={handleInputChange}
                  />
                  <span>Richiede Documento</span>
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

export default CertificationTypesList;
