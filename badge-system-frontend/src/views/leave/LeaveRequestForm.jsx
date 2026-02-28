import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { leaveService } from '../../services/leaveService';
import styles from './LeaveRequestForm.module.css';

const LeaveRequestForm = () => {
  const navigate = useNavigate();
  const [types, setTypes] = useState([]);
  const [loading, setLoading] = useState(false);
  const [formData, setFormData] = useState({
    leaveTypeId: '',
    startDate: '',
    endDate: '',
    reason: '',
    attachmentPath: ''
  });

  useEffect(() => {
    loadLeaveTypes();
  }, []);

  const loadLeaveTypes = async () => {
    try {
      const data = await leaveService.getAllTypes();
      setTypes(data.filter(t => t.isActive));
    } catch (err) {
      console.error('Error loading leave types:', err);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!formData.leaveTypeId || !formData.startDate || !formData.endDate) {
      alert('Compila tutti i campi obbligatori');
      return;
    }

    try {
      setLoading(true);
      await leaveService.createRequest({
        ...formData,
        leaveTypeId: parseInt(formData.leaveTypeId)
      });
      alert('Richiesta inviata con successo!');
      navigate('/leave');
    } catch (err) {
      alert('Errore nell\'invio della richiesta: ' + (err.response?.data || err.message));
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  return (
    <div className={styles.container}>
      <div className={styles.header}>
        <h1>📝 Nuova Richiesta Ferie/Permessi</h1>
        <button className={styles.btnBack} onClick={() => navigate('/leave')}>
          ← Indietro
        </button>
      </div>

      <form onSubmit={handleSubmit} className={styles.form}>
        <div className={styles.formGroup}>
          <label htmlFor="leaveTypeId">
            Tipo di Assenza <span className={styles.required}>*</span>
          </label>
          <select
            id="leaveTypeId"
            name="leaveTypeId"
            value={formData.leaveTypeId}
            onChange={handleChange}
            required
          >
            <option value="">Seleziona...</option>
            {types.map(type => (
              <option key={type.id} value={type.id}>
                {type.name}
                {type.requiresApproval && ' (richiede approvazione)'}
              </option>
            ))}
          </select>
        </div>

        <div className={styles.formRow}>
          <div className={styles.formGroup}>
            <label htmlFor="startDate">
              Data Inizio <span className={styles.required}>*</span>
            </label>
            <input
              type="date"
              id="startDate"
              name="startDate"
              value={formData.startDate}
              onChange={handleChange}
              required
            />
          </div>

          <div className={styles.formGroup}>
            <label htmlFor="endDate">
              Data Fine <span className={styles.required}>*</span>
            </label>
            <input
              type="date"
              id="endDate"
              name="endDate"
              value={formData.endDate}
              onChange={handleChange}
              min={formData.startDate}
              required
            />
          </div>
        </div>

        <div className={styles.formGroup}>
          <label htmlFor="reason">
            Motivo/Note
          </label>
          <textarea
            id="reason"
            name="reason"
            value={formData.reason}
            onChange={handleChange}
            rows="4"
            placeholder="Inserisci eventuali note o motivi della richiesta..."
          />
        </div>

        <div className={styles.formActions}>
          <button
            type="button"
            className={styles.btnCancel}
            onClick={() => navigate('/leave')}
            disabled={loading}
          >
            Annulla
          </button>
          <button
            type="submit"
            className={styles.btnSubmit}
            disabled={loading}
          >
            {loading ? 'Invio in corso...' : '✓ Invia Richiesta'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default LeaveRequestForm;
