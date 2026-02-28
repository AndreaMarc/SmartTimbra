import React, { useState, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { hrApi } from '../../../services/hrApi';
import { useApiData, useNotification } from '../../../hooks';
import { OVERTIME_STATUS } from '../../../constants';
import { formatDate } from '../../../utils';
import './OvertimeApproval.css';

function OvertimeApproval() {
  const navigate = useNavigate();

  // ✅ Refactored: useApiData hook for data loading
  const { data: overtimes, loading, error, refetch } = useApiData(
    () => hrApi.overtime.getAll(),
    [],
    { errorMessage: 'Errore nel caricamento degli straordinari in attesa' }
  );

  // ✅ Refactored: useNotification hook for messages
  const { successMessage, errorMessage, showSuccess, showError } = useNotification();

  // ✅ Refactored: useMemo to filter pending overtimes
  const pendingOvertimes = useMemo(() => {
    if (!overtimes) return [];

    const pending = overtimes.filter(o => o.status === OVERTIME_STATUS.PENDING);

    // Sort by date (oldest first for approval queue)
    pending.sort((a, b) => new Date(a.overtimeDate) - new Date(b.overtimeDate));

    return pending;
  }, [overtimes]);

  const [selectedItems, setSelectedItems] = useState(new Set());
  const [approvalNotes, setApprovalNotes] = useState({});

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

  // ✅ Refactored: Using showSuccess/showError from useNotification
  const handleApprove = async (overtimeId) => {
    try {
      const currentUser = JSON.parse(localStorage.getItem('user'));
      const approvalData = {
        approvedById: currentUser?.id || 1,
        notes: approvalNotes[overtimeId] || ''
      };

      await hrApi.overtime.approve(overtimeId, approvalData);

      showSuccess('Straordinario approvato con successo');

      await refetch();
      setSelectedItems(new Set());
      setApprovalNotes(prev => {
        const updated = { ...prev };
        delete updated[overtimeId];
        return updated;
      });
    } catch (err) {
      console.error('Error approving overtime:', err);
      showError('Errore nell\'approvazione dello straordinario');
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

      showSuccess('Straordinario rifiutato');

      await refetch();
      setSelectedItems(new Set());
      setApprovalNotes(prev => {
        const updated = { ...prev };
        delete updated[overtimeId];
        return updated;
      });
    } catch (err) {
      console.error('Error rejecting overtime:', err);
      showError('Errore nel rifiuto dello straordinario');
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

      showSuccess(`${selectedItems.size} straordinari approvati con successo`);

      await refetch();
      setSelectedItems(new Set());
      setApprovalNotes({});
    } catch (err) {
      console.error('Error bulk approving overtimes:', err);
      showError('Errore nell\'approvazione multipla');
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

      showSuccess(`${selectedItems.size} straordinari rifiutati`);

      await refetch();
      setSelectedItems(new Set());
      setApprovalNotes({});
    } catch (err) {
      console.error('Error bulk rejecting overtimes:', err);
      showError('Errore nel rifiuto multiplo');
    }
  };

  // ✅ Refactored: Removed formatDate - using utility function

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
      {errorMessage && <div className="error-message">{errorMessage}</div>}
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
