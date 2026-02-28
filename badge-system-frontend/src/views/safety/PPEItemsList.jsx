import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { ppeService } from '../../services/ppeService';
import './PPEDashboard.css';

function PPEItemsList() {
  const navigate = useNavigate();
  const [items, setItems] = useState([]);
  const [types, setTypes] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showModal, setShowModal] = useState(false);
  const [editingItem, setEditingItem] = useState(null);

  // Filters
  const [filterType, setFilterType] = useState('');
  const [filterStatus, setFilterStatus] = useState('');

  const [formData, setFormData] = useState({
    ppeTypeId: '',
    serialNumber: '',
    size: '',
    purchaseDate: new Date().toISOString().split('T')[0],
    expiryDate: '',
    status: 'InStock',
    condition: 'New',
    location: '',
    notes: ''
  });

  useEffect(() => {
    loadData();
  }, [filterType, filterStatus]);

  const loadData = async () => {
    try {
      setLoading(true);
      const [itemsData, typesData] = await Promise.all([
        ppeService.getAllItems(filterType || null, filterStatus || null),
        ppeService.getAllTypes(false)
      ]);
      setItems(itemsData);
      setTypes(typesData);
      setError(null);
    } catch (err) {
      console.error('Error loading PPE items:', err);
      setError('Errore nel caricamento degli articoli DPI');
    } finally {
      setLoading(false);
    }
  };

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const dataToSend = {
        ...formData,
        ppeTypeId: parseInt(formData.ppeTypeId),
        expiryDate: formData.expiryDate || null
      };

      if (editingItem) {
        await ppeService.updateItem(editingItem.id, dataToSend);
      } else {
        await ppeService.createItem(dataToSend);
      }

      setShowModal(false);
      resetForm();
      loadData();
    } catch (err) {
      console.error('Error saving PPE item:', err);
      alert('Errore nel salvataggio dell\'articolo DPI');
    }
  };

  const handleEdit = (item) => {
    setEditingItem(item);
    setFormData({
      ppeTypeId: item.ppeTypeId.toString(),
      serialNumber: item.serialNumber,
      size: item.size || '',
      purchaseDate: item.purchaseDate.split('T')[0],
      expiryDate: item.expiryDate ? item.expiryDate.split('T')[0] : '',
      status: item.status,
      condition: item.condition || 'New',
      location: item.location || '',
      notes: item.notes || ''
    });
    setShowModal(true);
  };

  const resetForm = () => {
    setFormData({
      ppeTypeId: '',
      serialNumber: '',
      size: '',
      purchaseDate: new Date().toISOString().split('T')[0],
      expiryDate: '',
      status: 'InStock',
      condition: 'New',
      location: '',
      notes: ''
    });
    setEditingItem(null);
  };

  const handleCloseModal = () => {
    setShowModal(false);
    resetForm();
  };

  const formatDate = (date) => {
    return new Date(date).toLocaleDateString('it-IT');
  };

  const getStatusBadge = (status) => {
    const statusMap = {
      'InStock': { label: 'Disponibile', className: 'success' },
      'Assigned': { label: 'Assegnato', className: 'warning' },
      'InUse': { label: 'In Uso', className: 'info' },
      'Damaged': { label: 'Danneggiato', className: 'danger' },
      'Retired': { label: 'Dismesso', className: 'secondary' }
    };
    const info = statusMap[status] || { label: status, className: 'secondary' };
    return <span className={`status-badge ${info.className}`}>{info.label}</span>;
  };

  const getExpiryBadge = (expiryDate) => {
    if (!expiryDate) return null;

    const daysUntilExpiry = Math.ceil((new Date(expiryDate) - new Date()) / (1000 * 60 * 60 * 24));

    if (daysUntilExpiry < 0) {
      return <span className="days-badge critical">Scaduto</span>;
    } else if (daysUntilExpiry <= 7) {
      return <span className="days-badge critical">{daysUntilExpiry}g</span>;
    } else if (daysUntilExpiry <= 30) {
      return <span className="days-badge warning">{daysUntilExpiry}g</span>;
    }
    return null;
  };

  if (loading) {
    return (
      <div className="ppe-dashboard">
        <div className="loading-state">
          <div className="spinner"></div>
          <p>Caricamento articoli DPI...</p>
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
          <button onClick={loadData}>Riprova</button>
        </div>
      </div>
    );
  }

  return (
    <div className="ppe-dashboard">
      {/* Header */}
      <div className="dashboard-header">
        <div className="header-content">
          <h1>📦 Articoli DPI</h1>
        </div>
        <div className="header-actions">
          <button className="btn-back" onClick={() => navigate('/safety/ppe')}>
            ← Torna a DPI Dashboard
          </button>
          <button className="btn-primary" onClick={() => setShowModal(true)}>
            + Nuovo Articolo
          </button>
        </div>
      </div>

      {/* Filters */}
      <div className="section-card">
        <div style={{ padding: '20px 24px' }}>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(250px, 1fr))', gap: '16px' }}>
            <div className="form-group" style={{ margin: 0 }}>
              <label>Filtra per Tipologia</label>
              <select value={filterType} onChange={(e) => setFilterType(e.target.value)}>
                <option value="">Tutte le tipologie</option>
                {types.map(type => (
                  <option key={type.id} value={type.id}>{type.name}</option>
                ))}
              </select>
            </div>

            <div className="form-group" style={{ margin: 0 }}>
              <label>Filtra per Stato</label>
              <select value={filterStatus} onChange={(e) => setFilterStatus(e.target.value)}>
                <option value="">Tutti gli stati</option>
                <option value="InStock">Disponibile</option>
                <option value="Assigned">Assegnato</option>
                <option value="InUse">In Uso</option>
                <option value="Damaged">Danneggiato</option>
                <option value="Retired">Dismesso</option>
              </select>
            </div>
          </div>
        </div>
      </div>

      {/* Items Table */}
      <div className="section-card">
        <div className="section-header">
          <h2>Articoli ({items.length})</h2>
        </div>
        <div className="table-container">
          <table className="data-table">
            <thead>
              <tr>
                <th>Seriale</th>
                <th>Tipologia</th>
                <th>Categoria</th>
                <th>Taglia</th>
                <th>Data Acquisto</th>
                <th>Data Scadenza</th>
                <th>Stato</th>
                <th>Condizione</th>
                <th>Azioni</th>
              </tr>
            </thead>
            <tbody>
              {items.map(item => (
                <tr key={item.id}>
                  <td><strong>{item.serialNumber}</strong></td>
                  <td>{item.ppeTypeName}</td>
                  <td>
                    <span className="category-badge">{item.ppeTypeCategory}</span>
                  </td>
                  <td>{item.size || '-'}</td>
                  <td>{formatDate(item.purchaseDate)}</td>
                  <td>
                    {item.expiryDate ? (
                      <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                        {formatDate(item.expiryDate)}
                        {getExpiryBadge(item.expiryDate)}
                      </div>
                    ) : '-'}
                  </td>
                  <td>{getStatusBadge(item.status)}</td>
                  <td>{item.condition || '-'}</td>
                  <td>
                    <div style={{ display: 'flex', gap: '8px' }}>
                      <button className="btn-small" onClick={() => handleEdit(item)}>
                        Modifica
                      </button>
                      {item.status === 'InStock' && (
                        <button
                          className="btn-small"
                          onClick={() => navigate(`/safety/ppe/items/${item.id}/assign`)}
                          style={{ background: '#dbeafe', color: '#1e40af', borderColor: '#bfdbfe' }}
                        >
                          Assegna
                        </button>
                      )}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {items.length === 0 && (
          <div style={{ padding: '60px 20px', textAlign: 'center', color: '#6b7280' }}>
            <div style={{ fontSize: '48px', marginBottom: '16px' }}>📦</div>
            <p>Nessun articolo DPI trovato</p>
            <button className="btn-primary" onClick={() => setShowModal(true)} style={{ marginTop: '16px' }}>
              + Crea il primo articolo
            </button>
          </div>
        )}
      </div>

      {/* Modal */}
      {showModal && (
        <div className="modal-overlay" onClick={handleCloseModal}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>{editingItem ? 'Modifica Articolo DPI' : 'Nuovo Articolo DPI'}</h2>
              <button className="modal-close" onClick={handleCloseModal}>&times;</button>
            </div>

            <form onSubmit={handleSubmit}>
              <div className="form-grid">
                <div className="form-group">
                  <label>Tipologia DPI *</label>
                  <select
                    name="ppeTypeId"
                    value={formData.ppeTypeId}
                    onChange={handleInputChange}
                    required
                  >
                    <option value="">Seleziona tipologia...</option>
                    {types.map(type => (
                      <option key={type.id} value={type.id}>{type.name}</option>
                    ))}
                  </select>
                </div>

                <div className="form-group">
                  <label>Numero Seriale *</label>
                  <input
                    type="text"
                    name="serialNumber"
                    value={formData.serialNumber}
                    onChange={handleInputChange}
                    required
                    placeholder="es. PPE-2024-001"
                  />
                </div>

                <div className="form-group">
                  <label>Taglia</label>
                  <input
                    type="text"
                    name="size"
                    value={formData.size}
                    onChange={handleInputChange}
                    placeholder="es. L, 42, Universal"
                  />
                </div>

                <div className="form-group">
                  <label>Data Acquisto *</label>
                  <input
                    type="date"
                    name="purchaseDate"
                    value={formData.purchaseDate}
                    onChange={handleInputChange}
                    required
                  />
                </div>

                <div className="form-group">
                  <label>Data Scadenza</label>
                  <input
                    type="date"
                    name="expiryDate"
                    value={formData.expiryDate}
                    onChange={handleInputChange}
                  />
                  <small>Opzionale - se il DPI ha una scadenza</small>
                </div>

                <div className="form-group">
                  <label>Stato *</label>
                  <select
                    name="status"
                    value={formData.status}
                    onChange={handleInputChange}
                    required
                  >
                    <option value="InStock">Disponibile</option>
                    <option value="Assigned">Assegnato</option>
                    <option value="InUse">In Uso</option>
                    <option value="Damaged">Danneggiato</option>
                    <option value="Retired">Dismesso</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>Condizione</label>
                  <select
                    name="condition"
                    value={formData.condition}
                    onChange={handleInputChange}
                  >
                    <option value="New">Nuovo</option>
                    <option value="Good">Buono</option>
                    <option value="Fair">Discreto</option>
                    <option value="Poor">Scarso</option>
                    <option value="Damaged">Danneggiato</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>Ubicazione</label>
                  <input
                    type="text"
                    name="location"
                    value={formData.location}
                    onChange={handleInputChange}
                    placeholder="es. Magazzino A - Scaffale 3"
                  />
                </div>
              </div>

              <div className="form-group">
                <label>Note</label>
                <textarea
                  name="notes"
                  value={formData.notes}
                  onChange={handleInputChange}
                  rows="3"
                  placeholder="Note aggiuntive sull'articolo..."
                />
              </div>

              <div className="modal-actions">
                <button type="button" className="btn-secondary" onClick={handleCloseModal}>
                  Annulla
                </button>
                <button type="submit" className="btn-primary">
                  {editingItem ? 'Salva Modifiche' : 'Crea Articolo'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}

export default PPEItemsList;
