import React, { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { ppeService } from '../../services/ppeService';
import api from '../../services/api';
import './PPEDashboard.css';

function PPEAssignmentForm() {
  const navigate = useNavigate();
  const { itemId } = useParams();

  const [item, setItem] = useState(null);
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [submitting, setSubmitting] = useState(false);

  const [formData, setFormData] = useState({
    userId: '',
    expectedReturnDate: '',
    conditionAtIssue: 'New',
    notes: ''
  });

  useEffect(() => {
    loadData();
  }, [itemId]);

  const loadData = async () => {
    try {
      setLoading(true);
      const [itemData, usersData] = await Promise.all([
        ppeService.getItemById(itemId),
        api.get('/users').then(res => res.data)
      ]);

      setItem(itemData);
      setUsers(usersData.filter(u => u.role !== 'Admin')); // Escludi admin
      setError(null);
    } catch (err) {
      console.error('Error loading data:', err);
      setError('Errore nel caricamento dei dati');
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

    if (!formData.userId) {
      alert('Seleziona un dipendente');
      return;
    }

    try {
      setSubmitting(true);

      const assignmentData = {
        ppeItemId: parseInt(itemId),
        userId: parseInt(formData.userId),
        expectedReturnDate: formData.expectedReturnDate || null,
        conditionAtIssue: formData.conditionAtIssue,
        notes: formData.notes
      };

      await ppeService.assignPPE(assignmentData);

      alert('DPI assegnato con successo!');
      navigate('/safety/ppe/items');
    } catch (err) {
      console.error('Error assigning PPE:', err);
      const errorMessage = err.response?.data?.message || 'Errore nell\'assegnazione del DPI';
      alert(errorMessage);
    } finally {
      setSubmitting(false);
    }
  };

  const handleCancel = () => {
    navigate('/safety/ppe/items');
  };

  if (loading) {
    return (
      <div className="ppe-container">
        <div className="loading-spinner">
          <div className="spinner"></div>
          <p>Caricamento...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="ppe-container">
        <div className="error-message">
          <p>{error}</p>
          <button onClick={() => navigate('/safety/ppe/items')} className="btn btn-secondary">
            Torna Indietro
          </button>
        </div>
      </div>
    );
  }

  if (!item) {
    return (
      <div className="ppe-container">
        <div className="error-message">
          <p>Articolo DPI non trovato</p>
          <button onClick={() => navigate('/safety/ppe/items')} className="btn btn-secondary">
            Torna Indietro
          </button>
        </div>
      </div>
    );
  }

  // Verifica se l'item è assegnabile
  const isAssignable = item.status === 'InStock' || item.status === 'Available';

  return (
    <div className="ppe-container">
      <div className="page-header">
        <h1>Assegna DPI</h1>
        <button onClick={handleCancel} className="btn btn-secondary">
          Annulla
        </button>
      </div>

      {/* Item Details Card */}
      <div className="ppe-card">
        <h3>Dettagli Articolo DPI</h3>
        <div className="item-details-grid">
          <div className="detail-item">
            <span className="detail-label">Tipo:</span>
            <span className="detail-value">{item.ppeTypeName}</span>
          </div>
          <div className="detail-item">
            <span className="detail-label">Categoria:</span>
            <span className="detail-value">{item.category}</span>
          </div>
          <div className="detail-item">
            <span className="detail-label">Codice Seriale:</span>
            <span className="detail-value">{item.serialNumber}</span>
          </div>
          {item.size && (
            <div className="detail-item">
              <span className="detail-label">Taglia:</span>
              <span className="detail-value">{item.size}</span>
            </div>
          )}
          {item.brand && (
            <div className="detail-item">
              <span className="detail-label">Marca:</span>
              <span className="detail-value">{item.brand}</span>
            </div>
          )}
          {item.model && (
            <div className="detail-item">
              <span className="detail-label">Modello:</span>
              <span className="detail-value">{item.model}</span>
            </div>
          )}
          <div className="detail-item">
            <span className="detail-label">Stato:</span>
            <span className={`status-badge status-${item.status.toLowerCase()}`}>
              {item.statusDisplay || item.status}
            </span>
          </div>
          {item.expiryDate && (
            <div className="detail-item">
              <span className="detail-label">Data Scadenza:</span>
              <span className={`detail-value ${item.isExpiringSoon ? 'text-warning' : ''}`}>
                {new Date(item.expiryDate).toLocaleDateString('it-IT')}
                {item.isExpiringSoon && ' ⚠️'}
              </span>
            </div>
          )}
        </div>

        {!isAssignable && (
          <div className="alert alert-warning" style={{ marginTop: '1rem' }}>
            ⚠️ Questo articolo DPI non è disponibile per l'assegnazione. Stato attuale: {item.statusDisplay}
          </div>
        )}
      </div>

      {/* Assignment Form */}
      {isAssignable && (
        <div className="ppe-card">
          <h3>Dati Assegnazione</h3>
          <form onSubmit={handleSubmit}>
            <div className="form-grid">
              <div className="form-group">
                <label htmlFor="userId">
                  Dipendente <span className="required">*</span>
                </label>
                <select
                  id="userId"
                  name="userId"
                  value={formData.userId}
                  onChange={handleInputChange}
                  required
                  className="form-control"
                >
                  <option value="">-- Seleziona Dipendente --</option>
                  {users.map(user => (
                    <option key={user.id} value={user.id}>
                      {user.fullName} ({user.badgeCode}) - {user.department || 'Nessun Reparto'}
                    </option>
                  ))}
                </select>
                <small className="form-text">
                  Seleziona il dipendente a cui assegnare questo DPI
                </small>
              </div>

              <div className="form-group">
                <label htmlFor="conditionAtIssue">
                  Condizioni alla Consegna
                </label>
                <select
                  id="conditionAtIssue"
                  name="conditionAtIssue"
                  value={formData.conditionAtIssue}
                  onChange={handleInputChange}
                  className="form-control"
                >
                  <option value="New">Nuovo</option>
                  <option value="Good">Buono</option>
                  <option value="Fair">Discreto</option>
                  <option value="Worn">Usurato</option>
                </select>
                <small className="form-text">
                  Condizione dell'articolo al momento della consegna
                </small>
              </div>

              <div className="form-group">
                <label htmlFor="expectedReturnDate">
                  Data Restituzione Prevista
                </label>
                <input
                  type="date"
                  id="expectedReturnDate"
                  name="expectedReturnDate"
                  value={formData.expectedReturnDate}
                  onChange={handleInputChange}
                  min={new Date().toISOString().split('T')[0]}
                  className="form-control"
                />
                <small className="form-text">
                  Opzionale - Quando si prevede la restituzione
                </small>
              </div>

              <div className="form-group full-width">
                <label htmlFor="notes">
                  Note
                </label>
                <textarea
                  id="notes"
                  name="notes"
                  value={formData.notes}
                  onChange={handleInputChange}
                  rows="3"
                  className="form-control"
                  placeholder="Note aggiuntive sull'assegnazione (opzionale)"
                />
              </div>
            </div>

            <div className="form-actions">
              <button
                type="button"
                onClick={handleCancel}
                className="btn btn-secondary"
                disabled={submitting}
              >
                Annulla
              </button>
              <button
                type="submit"
                className="btn btn-primary"
                disabled={submitting}
              >
                {submitting ? 'Assegnazione in corso...' : 'Assegna DPI'}
              </button>
            </div>
          </form>
        </div>
      )}
    </div>
  );
}

export default PPEAssignmentForm;
