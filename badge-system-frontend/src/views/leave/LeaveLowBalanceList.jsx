import { useState, useEffect } from 'react';
import { leaveService } from '../../services/leaveService';
import styles from './LeaveDashboard.module.css';

const LeaveLowBalanceList = () => {
  const [balances, setBalances] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [threshold, setThreshold] = useState(5); // Default threshold: 5 giorni

  useEffect(() => {
    loadLowBalances();
  }, [threshold]);

  const loadLowBalances = async () => {
    try {
      setLoading(true);
      // Get all balances and filter on client-side
      const allBalances = await leaveService.getAllBalances();
      const lowBalances = allBalances.filter(
        b => b.vacationDaysRemaining <= threshold
      );
      setBalances(lowBalances);
    } catch (err) {
      setError('Errore nel caricamento dei saldi');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div className={styles.loading}>Caricamento...</div>;
  if (error) return <div className={styles.error}>{error}</div>;

  return (
    <div className={styles.dashboard}>
      <div className={styles.header}>
        <h1>⚠️ Dipendenti con Saldo Ferie Basso</h1>
        <button className={styles.btnPrimary} onClick={() => window.location.href = '/leave'}>
          ← Torna alla Dashboard
        </button>
      </div>

      {/* Filtro Threshold */}
      <div className={styles.section}>
        <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
          <label>Soglia giorni:</label>
          <select
            value={threshold}
            onChange={(e) => setThreshold(Number(e.target.value))}
            style={{ padding: '8px', marginLeft: '8px' }}
          >
            <option value="3">3 giorni</option>
            <option value="5">5 giorni</option>
            <option value="7">7 giorni</option>
            <option value="10">10 giorni</option>
          </select>
          <span style={{ color: '#666', marginLeft: '1rem' }}>
            Mostra dipendenti con {threshold} o meno giorni di ferie rimanenti
          </span>
        </div>
      </div>

      {/* Balances Table */}
      <div className={styles.section}>
        <h2>Dipendenti ({balances.length})</h2>
        <div className={styles.tableContainer}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Dipendente</th>
                <th>Badge</th>
                <th>Ferie Totali</th>
                <th>Ferie Usate</th>
                <th>Ferie Rimanenti</th>
                <th>ROL Ore Rimanenti</th>
                <th>Permessi Ore Rimanenti</th>
                <th>Anno</th>
              </tr>
            </thead>
            <tbody>
              {balances.map(balance => (
                <tr key={balance.id}>
                  <td>
                    <strong>{balance.userFullName}</strong>
                  </td>
                  <td>
                    <span style={{ color: '#666' }}>{balance.userBadgeCode}</span>
                  </td>
                  <td>{balance.vacationDaysTotal}</td>
                  <td>{balance.vacationDaysUsed}</td>
                  <td>
                    <span
                      className={styles.badge}
                      style={{
                        backgroundColor: balance.vacationDaysRemaining <= 3 ? '#dc3545' : '#ffc107',
                        color: '#fff'
                      }}
                    >
                      {balance.vacationDaysRemaining} giorni
                    </span>
                  </td>
                  <td>{balance.rolHoursRemaining} ore</td>
                  <td>{balance.permitHoursRemaining} ore</td>
                  <td>{balance.year}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {balances.length === 0 && (
          <div style={{ padding: '40px', textAlign: 'center', color: '#666' }}>
            Nessun dipendente con saldo ferie sotto la soglia di {threshold} giorni
          </div>
        )}
      </div>

      {/* Info Box */}
      <div className={styles.section} style={{ backgroundColor: '#f8f9fa', padding: '20px', borderRadius: '8px' }}>
        <h3>ℹ️ Informazioni</h3>
        <p>
          Questa pagina mostra tutti i dipendenti il cui saldo di ferie rimanenti è uguale o inferiore
          alla soglia selezionata. Puoi modificare la soglia utilizzando il filtro sopra.
        </p>
        <ul style={{ marginTop: '10px', paddingLeft: '20px' }}>
          <li>🔴 Rosso: 3 o meno giorni rimanenti (critico)</li>
          <li>🟡 Giallo: Tra 4 e {threshold} giorni rimanenti (attenzione)</li>
        </ul>
      </div>
    </div>
  );
};

export default LeaveLowBalanceList;
