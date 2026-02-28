import { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { leaveService } from '../../services/leaveService';
import styles from './LeaveDashboard.module.css';

const LeaveRequestsList = () => {
  const [searchParams] = useSearchParams();
  const [requests, setRequests] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [filters, setFilters] = useState({
    status: searchParams.get('status') || '',
    userId: searchParams.get('userId') || '',
    startDate: searchParams.get('startDate') || '',
    endDate: searchParams.get('endDate') || ''
  });

  useEffect(() => {
    loadRequests();
  }, [filters]);

  const loadRequests = async () => {
    try {
      setLoading(true);
      const filterParams = {};
      if (filters.userId) filterParams.userId = filters.userId;
      if (filters.status) filterParams.status = filters.status;
      if (filters.startDate) filterParams.startDate = filters.startDate;
      if (filters.endDate) filterParams.endDate = filters.endDate;

      const data = await leaveService.getAllRequests(filterParams);
      setRequests(data);
    } catch (err) {
      setError('Errore nel caricamento delle richieste');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleApprove = async (requestId) => {
    try {
      await leaveService.approveRequest(requestId, { managerNotes: '' });
      loadRequests();
    } catch (err) {
      alert('Errore nell\'approvazione');
    }
  };

  const handleReject = async (requestId) => {
    const reason = prompt('Motivo rifiuto:');
    if (!reason) return;

    try {
      await leaveService.rejectRequest(requestId, { rejectionReason: reason });
      loadRequests();
    } catch (err) {
      alert('Errore nel rifiuto');
    }
  };

  const getStatusLabel = (status) => {
    const statusMap = {
      'Pending': 'In Attesa',
      'Approved': 'Approvata',
      'Rejected': 'Rifiutata',
      'Cancelled': 'Annullata'
    };
    return statusMap[status] || status;
  };

  if (loading) return <div className={styles.loading}>Caricamento...</div>;
  if (error) return <div className={styles.error}>{error}</div>;

  return (
    <div className={styles.dashboard}>
      <div className={styles.header}>
        <h1>📋 Richieste Ferie e Permessi</h1>
        <button className={styles.btnPrimary} onClick={() => window.location.href = '/leave/request'}>
          ➕ Nuova Richiesta
        </button>
      </div>

      {/* Filters */}
      <div className={styles.section}>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '1rem' }}>
          <div>
            <label>Stato</label>
            <select
              value={filters.status}
              onChange={(e) => setFilters({ ...filters, status: e.target.value })}
              style={{ width: '100%', padding: '8px', marginTop: '4px' }}
            >
              <option value="">Tutti</option>
              <option value="Pending">In Attesa</option>
              <option value="Approved">Approvate</option>
              <option value="Rejected">Rifiutate</option>
              <option value="Cancelled">Annullate</option>
            </select>
          </div>
          <div>
            <label>Data Inizio</label>
            <input
              type="date"
              value={filters.startDate}
              onChange={(e) => setFilters({ ...filters, startDate: e.target.value })}
              style={{ width: '100%', padding: '8px', marginTop: '4px' }}
            />
          </div>
          <div>
            <label>Data Fine</label>
            <input
              type="date"
              value={filters.endDate}
              onChange={(e) => setFilters({ ...filters, endDate: e.target.value })}
              style={{ width: '100%', padding: '8px', marginTop: '4px' }}
            />
          </div>
        </div>
      </div>

      {/* Requests Table */}
      <div className={styles.section}>
        <h2>Richieste ({requests.length})</h2>
        <div className={styles.tableContainer}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Dipendente</th>
                <th>Tipo</th>
                <th>Dal</th>
                <th>Al</th>
                <th>Giorni</th>
                <th>Stato</th>
                <th>Richiesta il</th>
                <th>Azioni</th>
              </tr>
            </thead>
            <tbody>
              {requests.map(req => (
                <tr key={req.id}>
                  <td>
                    <strong>{req.userFullName}</strong>
                    <br />
                    <small style={{ color: '#666' }}>{req.userBadgeCode}</small>
                  </td>
                  <td>
                    <span className={styles.badge} style={{backgroundColor: req.leaveTypeColor}}>
                      {req.leaveTypeName}
                    </span>
                  </td>
                  <td>{new Date(req.startDate).toLocaleDateString('it-IT')}</td>
                  <td>{new Date(req.endDate).toLocaleDateString('it-IT')}</td>
                  <td>{req.totalDays}</td>
                  <td>
                    <span className={`${styles.status} ${styles['status' + req.status]}`}>
                      {getStatusLabel(req.status)}
                    </span>
                  </td>
                  <td>{new Date(req.requestDate).toLocaleDateString('it-IT')}</td>
                  <td>
                    {req.status === 'Pending' && (
                      <div style={{ display: 'flex', gap: '4px' }}>
                        <button
                          className={styles.btnApprove}
                          onClick={() => handleApprove(req.id)}
                          style={{ fontSize: '12px', padding: '4px 8px' }}
                        >
                          ✓
                        </button>
                        <button
                          className={styles.btnReject}
                          onClick={() => handleReject(req.id)}
                          style={{ fontSize: '12px', padding: '4px 8px' }}
                        >
                          ✗
                        </button>
                      </div>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {requests.length === 0 && (
          <div style={{ padding: '40px', textAlign: 'center', color: '#666' }}>
            Nessuna richiesta trovata con i filtri selezionati
          </div>
        )}
      </div>
    </div>
  );
};

export default LeaveRequestsList;
