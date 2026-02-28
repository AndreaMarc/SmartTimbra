import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import hrApi from '../../services/hrApi';
import './HRSettings.css';

function HRSettings() {
  const navigate = useNavigate();
  const [settings, setSettings] = useState({
    isEnabled: false,
    overtimeThresholdMinutes: 15,
    weeklyWorkHours: 40,
    dailyWorkHours: 8,
    breakMinutes: 60,
    overtimeCalculationMode: 'daily'
  });
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState(null);
  const [success, setSuccess] = useState(false);

  useEffect(() => {
    fetchSettings();
  }, []);

  const fetchSettings = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await hrApi.getHRSettings();
      setSettings(data);
    } catch (err) {
      console.error('Error fetching HR settings:', err);
      setError(err.response?.data?.message || 'Errore nel caricamento impostazioni');
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    setSettings(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? checked :
              type === 'number' ? Number(value) : value
    }));
    setSuccess(false);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      setSaving(true);
      setError(null);
      setSuccess(false);

      await hrApi.updateHRSettings(settings);
      setSuccess(true);

      // Redirect to dashboard after successful save
      setTimeout(() => {
        navigate('/hr');
      }, 1500);
    } catch (err) {
      console.error('Error saving HR settings:', err);
      setError(err.response?.data?.message || 'Errore nel salvataggio impostazioni');
    } finally {
      setSaving(false);
    }
  };

  const handleToggleModule = async () => {
    if (!confirm(`Sei sicuro di voler ${settings.isEnabled ? 'disabilitare' : 'abilitare'} il Modulo HR?`)) {
      return;
    }

    try {
      setSaving(true);
      setError(null);
      const updatedSettings = await hrApi.toggleHRModule();
      setSettings(updatedSettings);
      setSuccess(true);
    } catch (err) {
      console.error('Error toggling HR module:', err);
      setError(err.response?.data?.message || 'Errore nel cambio stato modulo');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <div className="hr-settings">
        <div className="loading">Caricamento...</div>
      </div>
    );
  }

  return (
    <div className="hr-settings">
      <div className="settings-header">
        <h1>⚙️ Impostazioni HR Module</h1>
        <p>Configurazione del modulo gestione risorse umane</p>
      </div>

      {error && (
        <div className="alert alert-error">
          <strong>Errore:</strong> {error}
        </div>
      )}

      {success && (
        <div className="alert alert-success">
          <strong>Successo!</strong> Impostazioni salvate correttamente.
        </div>
      )}

      {/* Module Status */}
      <div className="settings-section module-status">
        <div className="status-info">
          <h2>Stato Modulo</h2>
          <div className={`status-badge ${settings.isEnabled ? 'enabled' : 'disabled'}`}>
            {settings.isEnabled ? '✓ Abilitato' : '✗ Disabilitato'}
          </div>
        </div>
        <button
          type="button"
          onClick={handleToggleModule}
          className={`btn-toggle ${settings.isEnabled ? 'btn-danger' : 'btn-success'}`}
          disabled={saving}
        >
          {settings.isEnabled ? '🔴 Disabilita Modulo' : '🟢 Abilita Modulo'}
        </button>
      </div>

      {/* Settings Form */}
      <form onSubmit={handleSubmit} className="settings-form">
        <div className="settings-section">
          <h2>Configurazione Orari di Lavoro</h2>

          <div className="form-group">
            <label htmlFor="weeklyWorkHours">
              <strong>Ore Lavoro Settimanali Standard</strong>
              <span className="help-text">Ore di lavoro settimanali previste per contratto</span>
            </label>
            <input
              type="number"
              id="weeklyWorkHours"
              name="weeklyWorkHours"
              value={settings.weeklyWorkHours}
              onChange={handleChange}
              min="1"
              max="80"
              required
              disabled={!settings.isEnabled}
            />
          </div>

          <div className="form-group">
            <label htmlFor="dailyWorkHours">
              <strong>Ore Lavoro Giornaliere Standard</strong>
              <span className="help-text">Ore di lavoro giornaliere previste</span>
            </label>
            <input
              type="number"
              id="dailyWorkHours"
              name="dailyWorkHours"
              value={settings.dailyWorkHours}
              onChange={handleChange}
              min="1"
              max="24"
              required
              disabled={!settings.isEnabled}
            />
          </div>

          <div className="form-group">
            <label htmlFor="breakMinutes">
              <strong>Pausa Standard (minuti)</strong>
              <span className="help-text">Durata pausa pranzo standard</span>
            </label>
            <input
              type="number"
              id="breakMinutes"
              name="breakMinutes"
              value={settings.breakMinutes}
              onChange={handleChange}
              min="0"
              max="240"
              required
              disabled={!settings.isEnabled}
            />
          </div>
        </div>

        <div className="settings-section">
          <h2>Configurazione Straordinari</h2>

          <div className="form-group">
            <label htmlFor="overtimeCalculationMode">
              <strong>Modalità Calcolo Straordinari</strong>
              <span className="help-text">Come vengono calcolati gli straordinari</span>
            </label>
            <select
              id="overtimeCalculationMode"
              name="overtimeCalculationMode"
              value={settings.overtimeCalculationMode}
              onChange={handleChange}
              required
              disabled={!settings.isEnabled}
            >
              <option value="daily">Giornaliero - Calcolo su base giornaliera</option>
              <option value="weekly">Settimanale - Calcolo su base settimanale</option>
            </select>
          </div>

          <div className="form-group">
            <label htmlFor="overtimeThresholdMinutes">
              <strong>Threshold Straordinari (minuti)</strong>
              <span className="help-text">
                Tolleranza per considerare straordinario (es: 15 min = ignora differenze ≤15min)
              </span>
            </label>
            <input
              type="number"
              id="overtimeThresholdMinutes"
              name="overtimeThresholdMinutes"
              value={settings.overtimeThresholdMinutes}
              onChange={handleChange}
              min="0"
              max="120"
              required
              disabled={!settings.isEnabled}
            />
          </div>

          <div className="info-box">
            <h4>ℹ️ Come funziona il threshold</h4>
            <p>
              Se imposti <strong>{settings.overtimeThresholdMinutes} minuti</strong>,
              differenze tra orario previsto e lavorato inferiori o uguali a questo valore
              vengono ignorate. Ad esempio:
            </p>
            <ul>
              <li>Orario previsto: 8 ore (480 min)</li>
              <li>Lavorato: 8 ore e 10 min (490 min)</li>
              <li>Differenza: 10 min ≤ {settings.overtimeThresholdMinutes} min → <strong>NO straordinario</strong></li>
            </ul>
            <ul>
              <li>Lavorato: 8 ore e 30 min (510 min)</li>
              <li>Differenza: 30 min &gt; {settings.overtimeThresholdMinutes} min → <strong>Straordinario di 30 min</strong></li>
            </ul>
          </div>
        </div>

        <div className="form-actions">
          <button
            type="button"
            onClick={() => navigate('/hr')}
            className="btn-secondary"
            disabled={saving}
          >
            Annulla
          </button>
          <button
            type="submit"
            className="btn-primary"
            disabled={saving || !settings.isEnabled}
          >
            {saving ? 'Salvataggio...' : '💾 Salva Impostazioni'}
          </button>
        </div>
      </form>

      {/* Explanation Section */}
      <div className="settings-section explanation">
        <h2>📚 Spiegazione Funzionalità HR</h2>
        <div className="features-grid">
          <div className="feature-card">
            <h3>📅 Orari di Lavoro</h3>
            <p>Definisci orari personalizzati per ogni dipendente con regole per giorno della settimana.</p>
          </div>
          <div className="feature-card">
            <h3>🏢 Sedi Aziendali</h3>
            <p>Gestisci sedi con coordinate GPS e assegna dipendenti alle sedi.</p>
          </div>
          <div className="feature-card">
            <h3>👥 Gruppi Dipendenti</h3>
            <p>Organizza dipendenti in gruppi con ruoli (member, leader, assistant).</p>
          </div>
          <div className="feature-card">
            <h3>🚗 Parco Mezzi</h3>
            <p>Gestisci veicoli aziendali, assegnazioni e manutenzioni programmate.</p>
          </div>
          <div className="feature-card">
            <h3>⏱️ Straordinari</h3>
            <p>Calcolo automatico straordinari confrontando orario vs timbrature effettive.</p>
          </div>
          <div className="feature-card">
            <h3>📊 Analisi Carichi</h3>
            <p>4 algoritmi di analisi automatica: overtime, giorni consecutivi, weekend, undertime.</p>
          </div>
        </div>
      </div>
    </div>
  );
}

export default HRSettings;
