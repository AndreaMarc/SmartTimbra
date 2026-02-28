import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import ppeImportApi from '../../services/api/ppeImport';
import api from '../../services/api';
import './PPEDashboard.css';

const PPEImportSizes = () => {
  const navigate = useNavigate();
  const [file, setFile] = useState(null);
  const [previewData, setPreviewData] = useState(null);
  const [importResult, setImportResult] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [step, setStep] = useState(1); // 1: Upload, 2: Preview, 3: Result

  const handleFileChange = (e) => {
    const selectedFile = e.target.files[0];
    if (selectedFile) {
      // Validate file type
      const extension = selectedFile.name.split('.').pop().toLowerCase();
      if (!['xlsx', 'xls'].includes(extension)) {
        alert('Per favore seleziona un file Excel (.xlsx o .xls)');
        return;
      }
      setFile(selectedFile);
      setPreviewData(null);
      setImportResult(null);
      setError(null);
    }
  };

  const handleDownloadTemplate = async () => {
    try {
      setLoading(true);
      const response = await api.get('/ppe/import/sizes/template', {
        responseType: 'blob'
      });

      // Create download link
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `Template_Taglie_DPI_${new Date().toISOString().split('T')[0]}.xlsx`);
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
    } catch (err) {
      console.error('Error downloading template:', err);
      alert('Errore nel download del template');
    } finally {
      setLoading(false);
    }
  };

  const handlePreview = async () => {
    if (!file) {
      alert('Seleziona un file prima di visualizzare l\'anteprima');
      return;
    }

    try {
      setLoading(true);
      setError(null);
      const result = await ppeImportApi.previewSizes(file);
      setPreviewData(result);
      setStep(2);
    } catch (err) {
      console.error('Error previewing file:', err);
      setError(err.response?.data?.message || 'Errore nella lettura del file');
    } finally {
      setLoading(false);
    }
  };

  const handleImport = async () => {
    if (!file) {
      alert('Seleziona un file prima di importare');
      return;
    }

    if (!window.confirm('Confermi l\'importazione delle taglie? Le taglie esistenti verranno aggiornate.')) {
      return;
    }

    try {
      setLoading(true);
      setError(null);
      const result = await ppeImportApi.importSizes(file);
      setImportResult(result);
      setStep(3);
    } catch (err) {
      console.error('Error importing sizes:', err);
      setError(err.response?.data?.message || 'Errore durante l\'importazione');
    } finally {
      setLoading(false);
    }
  };

  const handleReset = () => {
    setFile(null);
    setPreviewData(null);
    setImportResult(null);
    setError(null);
    setStep(1);
  };

  return (
    <div className="ppe-container">
      <div className="page-header">
        <h1>Import Taglie DPI da Excel</h1>
        <div className="header-actions">
          <button onClick={handleDownloadTemplate} className="btn btn-secondary" disabled={loading}>
            📥 Scarica Template
          </button>
          <button onClick={() => navigate('/safety/ppe')} className="btn btn-secondary">
            Indietro
          </button>
        </div>
      </div>

      {/* Step 1: File Upload */}
      {step === 1 && (
        <div className="ppe-card">
          <h3>Carica File Excel</h3>
          <p className="card-description">
            Seleziona un file Excel contenente le taglie dei dipendenti per i vari tipi di DPI.
            Il file deve seguire il formato del template scaricabile.
          </p>

          <div className="file-upload-area">
            <input
              type="file"
              id="file-input"
              accept=".xlsx,.xls"
              onChange={handleFileChange}
              className="file-input"
            />
            <label htmlFor="file-input" className="file-upload-label">
              <span className="upload-icon">📁</span>
              <span className="upload-text">
                {file ? file.name : 'Clicca per selezionare un file Excel'}
              </span>
              <span className="upload-hint">
                Formati supportati: .xlsx, .xls (max 10MB)
              </span>
            </label>
          </div>

          {file && (
            <div className="file-info">
              <p><strong>File selezionato:</strong> {file.name}</p>
              <p><strong>Dimensione:</strong> {(file.size / 1024).toFixed(2)} KB</p>
            </div>
          )}

          <div className="form-actions">
            <button
              onClick={handlePreview}
              className="btn btn-primary"
              disabled={!file || loading}
            >
              {loading ? 'Caricamento...' : 'Visualizza Anteprima'}
            </button>
          </div>

          {error && (
            <div className="alert alert-error" style={{ marginTop: '1rem' }}>
              ❌ {error}
            </div>
          )}
        </div>
      )}

      {/* Step 2: Preview */}
      {step === 2 && previewData && (
        <div className="ppe-card">
          <h3>Anteprima Dati Import</h3>
          <p className="card-description">
            Verifica i dati prima di procedere con l'importazione.
            Vengono visualizzate le prime {previewData.previewRows?.length || 0} righe.
          </p>

          <div className="preview-stats">
            <div className="stat-item">
              <span className="stat-label">Righe totali:</span>
              <span className="stat-value">{previewData.totalRows || 0}</span>
            </div>
            <div className="stat-item">
              <span className="stat-label">Righe in anteprima:</span>
              <span className="stat-value">{previewData.previewRows?.length || 0}</span>
            </div>
          </div>

          {previewData.previewRows && previewData.previewRows.length > 0 ? (
            <div className="table-container">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Badge Code</th>
                    <th>Tipo DPI</th>
                    <th>Taglia</th>
                  </tr>
                </thead>
                <tbody>
                  {previewData.previewRows.map((row, index) => (
                    <tr key={index}>
                      <td>{row.badgeCode}</td>
                      <td>{row.ppeTypeName}</td>
                      <td><strong>{row.size}</strong></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ) : (
            <div className="alert alert-warning">
              ⚠️ Nessun dato da visualizzare in anteprima
            </div>
          )}

          <div className="form-actions">
            <button onClick={handleReset} className="btn btn-secondary" disabled={loading}>
              Annulla
            </button>
            <button onClick={handleImport} className="btn btn-primary" disabled={loading}>
              {loading ? 'Importazione in corso...' : 'Conferma Import'}
            </button>
          </div>

          {error && (
            <div className="alert alert-error" style={{ marginTop: '1rem' }}>
              ❌ {error}
            </div>
          )}
        </div>
      )}

      {/* Step 3: Result */}
      {step === 3 && importResult && (
        <div className="ppe-card">
          <h3>Risultato Importazione</h3>

          <div className="import-result-summary">
            <div className={`result-stat ${importResult.successfulImports > 0 ? 'success' : ''}`}>
              <span className="result-icon">✅</span>
              <div>
                <div className="result-number">{importResult.successfulImports}</div>
                <div className="result-label">Importati con successo</div>
              </div>
            </div>
            <div className={`result-stat ${importResult.failedImports > 0 ? 'error' : ''}`}>
              <span className="result-icon">❌</span>
              <div>
                <div className="result-number">{importResult.failedImports}</div>
                <div className="result-label">Errori</div>
              </div>
            </div>
            <div className="result-stat">
              <span className="result-icon">📊</span>
              <div>
                <div className="result-number">{importResult.totalRows}</div>
                <div className="result-label">Totale righe</div>
              </div>
            </div>
          </div>

          {importResult.errors && importResult.errors.length > 0 && (
            <div className="errors-section">
              <h4>Errori riscontrati:</h4>
              <ul className="error-list">
                {importResult.errors.map((error, index) => (
                  <li key={index}>{error}</li>
                ))}
              </ul>
            </div>
          )}

          {importResult.success && importResult.successfulImports > 0 && (
            <div className="alert alert-success">
              ✅ Import completato con successo! {importResult.successfulImports} taglie importate/aggiornate.
            </div>
          )}

          <div className="form-actions">
            <button onClick={handleReset} className="btn btn-secondary">
              Nuovo Import
            </button>
            <button onClick={() => navigate('/safety/ppe/sizes')} className="btn btn-primary">
              Vai a Gestione Taglie
            </button>
          </div>
        </div>
      )}

      {/* Instructions */}
      <div className="ppe-card info-card">
        <h3>📋 Istruzioni</h3>
        <ol className="instructions-list">
          <li>Scarica il template Excel cliccando sul pulsante "Scarica Template"</li>
          <li>Compila il template con le taglie dei dipendenti:
            <ul>
              <li><strong>BadgeCode:</strong> Codice badge del dipendente (deve esistere nel sistema)</li>
              <li><strong>PPETypeName:</strong> Nome del tipo di DPI (deve corrispondere esattamente)</li>
              <li><strong>Size:</strong> Taglia del DPI per quel dipendente</li>
            </ul>
          </li>
          <li>Esempi di taglie:
            <ul>
              <li>Abbigliamento: XS, S, M, L, XL, XXL, XXXL</li>
              <li>Scarpe: 38, 39, 40, 41, 42, 43, 44, 45, 46</li>
              <li>Guanti: XS, S, M, L, XL</li>
              <li>Caschi: 52, 54, 56, 58, 60, 62</li>
            </ul>
          </li>
          <li>NON modificare le intestazioni della prima riga</li>
          <li>Carica il file compilato e visualizza l'anteprima</li>
          <li>Conferma l'importazione dopo aver verificato i dati</li>
        </ol>

        <div className="alert alert-info" style={{ marginTop: '1rem' }}>
          <strong>Note:</strong>
          <ul style={{ marginTop: '0.5rem', marginBottom: 0 }}>
            <li>Un dipendente può avere più righe (una per ogni tipo di DPI)</li>
            <li>Il nome del tipo DPI deve corrispondere esattamente a quello nel sistema</li>
            <li>Le taglie esistenti verranno aggiornate, quelle nuove verranno create</li>
            <li>I dipendenti inesistenti verranno ignorati con un messaggio di errore</li>
          </ul>
        </div>
      </div>
    </div>
  );
};

export default PPEImportSizes;
