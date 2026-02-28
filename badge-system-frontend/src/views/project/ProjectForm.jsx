import { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { projectService } from '../../services/projectService';
import styles from './ProjectForm.module.css';

const ProjectForm = () => {
  const navigate = useNavigate();
  const { id } = useParams();
  const isEdit = Boolean(id);

  const [loading, setLoading] = useState(false);
  const [formData, setFormData] = useState({
    code: '',
    name: '',
    description: '',
    clientName: '',
    clientContactEmail: '',
    status: 'Active',
    startDate: '',
    endDate: '',
    budgetHours: '',
    budgetAmount: '',
    hourlyRate: ''
  });

  useEffect(() => {
    if (isEdit) {
      loadProject();
    }
  }, [id]);

  const loadProject = async () => {
    try {
      const data = await projectService.getProjectById(id);
      setFormData({
        code: data.code,
        name: data.name,
        description: data.description || '',
        clientName: data.clientName || '',
        clientContactEmail: data.clientContactEmail || '',
        status: data.status,
        startDate: data.startDate ? data.startDate.split('T')[0] : '',
        endDate: data.endDate ? data.endDate.split('T')[0] : '',
        budgetHours: data.budgetHours || '',
        budgetAmount: data.budgetAmount || '',
        hourlyRate: data.hourlyRate || ''
      });
    } catch (err) {
      console.error('Error loading project:', err);
      alert('Errore nel caricamento del progetto');
      navigate('/projects');
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!formData.code || !formData.name || !formData.startDate) {
      alert('Compila tutti i campi obbligatori');
      return;
    }

    try {
      setLoading(true);
      const payload = {
        ...formData,
        budgetHours: formData.budgetHours ? parseFloat(formData.budgetHours) : null,
        budgetAmount: formData.budgetAmount ? parseFloat(formData.budgetAmount) : null,
        hourlyRate: formData.hourlyRate ? parseFloat(formData.hourlyRate) : null
      };

      if (isEdit) {
        await projectService.updateProject(id, payload);
        alert('Progetto aggiornato con successo!');
      } else {
        await projectService.createProject(payload);
        alert('Progetto creato con successo!');
      }
      navigate('/projects');
    } catch (err) {
      alert('Errore nel salvataggio: ' + (err.response?.data || err.message));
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
        <h1>{isEdit ? '✏️ Modifica Progetto' : '➕ Nuovo Progetto'}</h1>
        <button className={styles.btnBack} onClick={() => navigate('/projects')}>
          ← Indietro
        </button>
      </div>

      <form onSubmit={handleSubmit} className={styles.form}>
        <div className={styles.formRow}>
          <div className={styles.formGroup}>
            <label htmlFor="code">
              Codice Progetto <span className={styles.required}>*</span>
            </label>
            <input
              type="text"
              id="code"
              name="code"
              value={formData.code}
              onChange={handleChange}
              required
              disabled={isEdit}
              placeholder="PRJ-2024-001"
            />
          </div>

          <div className={styles.formGroup}>
            <label htmlFor="status">
              Stato <span className={styles.required}>*</span>
            </label>
            <select
              id="status"
              name="status"
              value={formData.status}
              onChange={handleChange}
              required
            >
              <option value="Active">Attivo</option>
              <option value="Completed">Completato</option>
              <option value="OnHold">In Pausa</option>
              <option value="Cancelled">Annullato</option>
            </select>
          </div>
        </div>

        <div className={styles.formGroup}>
          <label htmlFor="name">
            Nome Progetto <span className={styles.required}>*</span>
          </label>
          <input
            type="text"
            id="name"
            name="name"
            value={formData.name}
            onChange={handleChange}
            required
            placeholder="Sviluppo Sistema HR"
          />
        </div>

        <div className={styles.formGroup}>
          <label htmlFor="description">
            Descrizione
          </label>
          <textarea
            id="description"
            name="description"
            value={formData.description}
            onChange={handleChange}
            rows="4"
            placeholder="Descrizione dettagliata del progetto..."
          />
        </div>

        <div className={styles.formRow}>
          <div className={styles.formGroup}>
            <label htmlFor="clientName">
              Cliente
            </label>
            <input
              type="text"
              id="clientName"
              name="clientName"
              value={formData.clientName}
              onChange={handleChange}
              placeholder="Nome Cliente"
            />
          </div>

          <div className={styles.formGroup}>
            <label htmlFor="clientContactEmail">
              Email Contatto Cliente
            </label>
            <input
              type="email"
              id="clientContactEmail"
              name="clientContactEmail"
              value={formData.clientContactEmail}
              onChange={handleChange}
              placeholder="cliente@esempio.it"
            />
          </div>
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
              Data Fine Prevista
            </label>
            <input
              type="date"
              id="endDate"
              name="endDate"
              value={formData.endDate}
              onChange={handleChange}
              min={formData.startDate}
            />
          </div>
        </div>

        <div className={styles.formRow}>
          <div className={styles.formGroup}>
            <label htmlFor="budgetHours">
              Budget Ore
            </label>
            <input
              type="number"
              id="budgetHours"
              name="budgetHours"
              value={formData.budgetHours}
              onChange={handleChange}
              min="0"
              step="0.5"
              placeholder="160"
            />
          </div>

          <div className={styles.formGroup}>
            <label htmlFor="budgetAmount">
              Budget Importo (€)
            </label>
            <input
              type="number"
              id="budgetAmount"
              name="budgetAmount"
              value={formData.budgetAmount}
              onChange={handleChange}
              min="0"
              step="0.01"
              placeholder="10000.00"
            />
          </div>

          <div className={styles.formGroup}>
            <label htmlFor="hourlyRate">
              Tariffa Oraria (€/h)
            </label>
            <input
              type="number"
              id="hourlyRate"
              name="hourlyRate"
              value={formData.hourlyRate}
              onChange={handleChange}
              min="0"
              step="0.01"
              placeholder="50.00"
            />
          </div>
        </div>

        <div className={styles.formActions}>
          <button
            type="button"
            className={styles.btnCancel}
            onClick={() => navigate('/projects')}
            disabled={loading}
          >
            Annulla
          </button>
          <button
            type="submit"
            className={styles.btnSubmit}
            disabled={loading}
          >
            {loading ? 'Salvataggio...' : isEdit ? '✓ Aggiorna Progetto' : '✓ Crea Progetto'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default ProjectForm;
