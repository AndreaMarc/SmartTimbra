import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import './OvertimeApproval.css';

function OvertimeApproval() {
  const navigate = useNavigate();
  const [pendingOvertimes, setPendingOvertimes] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');
  const [selectedItems, setSelectedItems] = useState(new Set());
  const [approvalNotes, setApprovalNotes] = useState({});

  useEffect(() => {
    loadPendingOvertimes();
  }, []);

  const loadPendingOvertimes = async () => {
    try {
      setLoading(true);
      setError('');

      const overtimes = await hrApi.overtime.getAll();
      const pending = overtimes.filter(o => o.status === 'Pending');

      // Sort by date (oldest first for approval queue)
      pending.sort((a, b) => new Date(a.overtimeDate) - new Date(b.overtimeDate));

      setPendingOvertimes(pending);
    } catch (err) {
      console.error('Error loading pending overtimes:', err);
      setError('Errore nel caricamento degli straordinari in attesa');
    } finally {
      setLoading(false);
    }
  };

  const handleSelectAll = (e) => {
    if (e.target.checked) {
      setSelectedItems(new Set(pendingOvertimes.map(o => o.id)));
    } else {
      setSelectedItems(new Set());
    }
  };

  const handleSelectItem = (id) => {
    const newSelected = new Set(selectedItems);
    if (newSelected.has(id)) {
      newSelected.delete(id);
    } else {
      newSelected.add(id);
    }
    setSelectedItems(newSelected);
  };

  const handleNotesChange = (id, notes) => {
    setApprovalNotes(prev => ({ ...prev, [id]: notes }));
  };

  const handleApprove = async (overtimeId) => {
    try {
      const currentUser = JSON.parse(localStorage.getItem('user'));
      const approvalData = {
        approvedById: currentUser?.id || 1,
        notes: approvalNotes[overtimeId] || ''
      };

      await hrApi.overtime.approve(overtimeId, approvalData);

      setSuccessMessage('Straordinario approvato con successo');
      setTimeout(() => setSuccessMessage(''), 3000);

      await loadPendingOvertimes();
      setSelectedItems(new Set());
      setApprovalNotes(prev => {
        const updated = { ...prev };
        delete updated[overtimeId];
        return updated;
      });
    } catch (err) {
      console.error('Error approving overtime:', err);
      setError('Errore nell\'approvazione dello straordinario');
      setTimeout(() => setError(''), 3000);
    }
  };

  const handleReject = async (overtimeId) => {
    try {
      const currentUser = JSON.parse(localStorage.getItem('user'));
      const rejectionData = {
        approvedById: currentUser?.id || 1,
        notes: approvalNotes[overtimeId] || 'Rifiutato'
      };

      await hrApi.overtime.reject(overtimeId, rejectionData);

      setSuccessMessage('Straordinario rifiutato');
      setTimeout(() => setSuccessMessage(''), 3000);

      await loadPendingOvertimes();
      setSelectedItems(new Set());
      setApprovalNotes(prev => {
        const updated = { ...prev };
        delete updated[overtimeId];
        return updated;
      });
    } catch (err) {
      console.error('Error rejecting overtime:', err);
      setError('Errore nel rifiuto dello straordinario');
      setTimeout(() => setError(''), 3000);
    }
  };

  const handleBulkApprove = async () => {
    if (selectedItems.size === 0) return;

    try {
      const currentUser = JSON.parse(localStorage.getItem('user'));

      for (const id of selectedItems) {
        const approvalData = {
          approvedById: currentUser?.id || 1,
          notes: approvalNotes[id] || 'Approvazione multipla'
        };
        await hrApi.overtime.approve(id, approvalData);
      }

      setSuccessMessage(`${selectedItems.size} straordinari approvati con successo`);
      setTimeout(() => setSuccessMessage(''), 3000);

      await loadPendingOvertimes();
      setSelectedItems(new Set());
      setApprovalNotes({});
    } catch (err) {
      console.error('Error bulk approving overtimes:', err);
      setError('Errore nell\'approvazione multipla');
      setTimeout(() => setError(''), 3000);
    }
  };

  const handleBulkReject = async () => {
    if (selectedItems.size === 0) return;

    if (!window.confirm(`Sei sicuro di voler rifiutare ${selectedItems.size} straordinari?`)) {
      return;
    }

    try {
      const currentUser = JSON.parse(localStorage.getItem('user'));

      for (const id of selectedItems) {
        const rejectionData = {
          approvedById: currentUser?.id || 1,
          notes: approvalNotes[id] || 'Rifiuto multiplo'
        };
        await hrApi.overtime.reject(id, rejectionData);
      }

      setSuccessMessage(`${selectedItems.size} straordinari rifiutati`);
      setTimeout(() => setSuccessMessage(''), 3000);

      await loadPendingOvertimes();
      setSelectedItems(new Set());
      setApprovalNotes({});
    } catch (err) {
      console.error('Error bulk rejecting overtimes:', err);
      setError('Errore nel rifiuto multiplo');
      setTimeout(() => setError(''), 3000);
    }
  };

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString('it-IT', {
      day: '2-digit',
      month: 'long',
      year: 'numeric'
    });
  };

  const calculateTotalHours = () => {
    return pendingOvertimes
      .filter(o => selectedItems.has(o.id))
      .reduce((sum, o) => sum + o.hours, 0)
      .toFixed(1);
  };

  if (loading) {
    return (
      <div className="overtime-approval">
        <div className="loading">Caricamento straordinari in attesa...</div>
      </div>
    );
  }

  return (
    <div className="overtime-approval">
      <div className="approval-header">
        <div className="header-content">
          <h1>Approva Straordinari</h1>
          <p>Gestisci le richieste di straordinari in attesa di approvazione</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr/overtime')}>
          ← Torna alla Dashboard
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}
      {successMessage && <div className="success-message">{successMessage}</div>}

      {/* Bulk Actions */}
      {selectedItems.size > 0 && (
        <div className="bulk-actions">
          <div className="selected-info">
            {selectedItems.size} elementi selezionati ({calculateTotalHours()}h totali)
          </div>
          <div className="bulk-buttons">
            <button className="btn-bulk-approve" onClick={handleBulkApprove}>
              ✓ Approva Selezionati
            </button>
            <button className="btn-bulk-reject" onClick={handleBulkReject}>
              ✗ Rifiuta Selezionati
            </button>
          </div>
        </div>
      )}

      {/* Pending Overtimes */}
      {pendingOvertimes.length === 0 ? (
        <div className="no-pending">
          <div className="no-pending-icon">✅</div>
          <h2>Nessuno straordinario in attesa</h2>
          <p>Tutte le richieste sono state processate</p>
          <button className="btn-view-all" onClick={() => navigate('/hr/overtime/list')}>
            Visualizza Tutti gli Straordinari
          </button>
        </div>
      ) : (
        <div className="pending-list">
          <div className="list-controls">
            <label className="checkbox-container">
              <input
                type="checkbox"
                checked={selectedItems.size === pendingOvertimes.length}
                onChange={handleSelectAll}
              />
              <span>Seleziona Tutti ({pendingOvertimes.length})</span>
            </label>
          </div>

          <div className="approval-cards">
            {pendingOvertimes.map(overtime => (
              <div key={overtime.id} className="approval-card">
                <div className="card-header">
                  <label className="checkbox-container">
                    <input
                      type="checkbox"
                      checked={selectedItems.has(overtime.id)}
                      onChange={() => handleSelectItem(overtime.id)}
                    />
                    <span className="card-id">#{overtime.id}</span>
                  </label>
                  <span className={`type-badge type-${overtime.overtimeType?.toLowerCase()}`}>
                    {overtime.overtimeType}
                  </span>
                </div>

                <div className="card-body">
                  <div className="employee-info">
                    <div className="employee-name">
                      {overtime.employeeName || `Dipendente ID: ${overtime.employeeId}`}
                    </div>
                    <div className="overtime-date">{formatDate(overtime.overtimeDate)}</div>
                  </div>

                  <div className="overtime-details">
                    <div className="detail-item">
                      <span className="detail-label">Ore:</span>
                      <span className="detail-value hours">{overtime.hours}h</span>
                    </div>
                    <div className="detail-item">
                      <span className="detail-label">Moltiplicatore:</span>
                      <span className="detail-value multiplier">×{overtime.multiplier}</span>
                    </div>
                    <div className="detail-item">
                      <span className="detail-label">Ore Pagate:</span>
                      <span className="detail-value paid-hours">
                        {(overtime.hours * overtime.multiplier).toFixed(1)}h
                      </span>
                    </div>
                  </div>

                  {overtime.notes && (
                    <div className="overtime-notes">
                      <strong>Note:</strong> {overtime.notes}
                    </div>
                  )}

                  <div className="approval-notes">
                    <label>Note Approvazione (opzionale):</label>
                    <textarea
                      placeholder="Aggiungi note per l'approvazione o rifiuto..."
                      value={approvalNotes[overtime.id] || ''}
                      onChange={(e) => handleNotesChange(overtime.id, e.target.value)}
                      rows="2"
                    />
                  </div>
                </div>

                <div className="card-actions">
                  <button
                    className="btn-approve"
                    onClick={() => handleApprove(overtime.id)}
                  >
                    ✓ Approva
                  </button>
                  <button
                    className="btn-reject"
                    onClick={() => handleReject(overtime.id)}
                  >
                    ✗ Rifiuta
                  </button>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

export default OvertimeApproval;
