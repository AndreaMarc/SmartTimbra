import { useState, useEffect } from 'react';
import { documentService } from '../../services/documentService';
import styles from './DocumentManager.module.css';

const DocumentManager = () => {
  const [documents, setDocuments] = useState([]);
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [searchParams, setSearchParams] = useState({
    searchTerm: '',
    categoryId: null,
    status: '',
    isExpiring: false
  });
  const [uploadModalOpen, setUploadModalOpen] = useState(false);
  const [uploadData, setUploadData] = useState({
    categoryId: '',
    title: '',
    description: '',
    isPersonalData: false,
    requiresConsent: false,
    expiryDate: '',
    file: null
  });
  const [uploading, setUploading] = useState(false);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      const [docsData, catsData] = await Promise.all([
        documentService.getMyDocuments(),
        documentService.getAllCategories()
      ]);
      setDocuments(docsData);
      setCategories(catsData.filter(c => c.isActive));
    } catch (err) {
      setError('Errore nel caricamento dei documenti');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleSearch = async () => {
    try {
      setLoading(true);
      const data = await documentService.searchDocuments(searchParams);
      setDocuments(data);
    } catch (err) {
      console.error('Errore nella ricerca:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleUpload = async (e) => {
    e.preventDefault();

    if (!uploadData.categoryId || !uploadData.title || !uploadData.file) {
      alert('Compila tutti i campi obbligatori e seleziona un file');
      return;
    }

    try {
      setUploading(true);

      const formData = new FormData();
      formData.append('file', uploadData.file);
      formData.append('documentCategoryId', uploadData.categoryId);
      formData.append('title', uploadData.title);
      formData.append('description', uploadData.description || '');
      formData.append('isPersonalData', uploadData.isPersonalData);
      formData.append('requiresConsent', uploadData.requiresConsent);
      if (uploadData.expiryDate) {
        formData.append('expiryDate', uploadData.expiryDate);
      }

      await documentService.uploadDocument(formData);

      alert('Documento caricato con successo!');
      setUploadModalOpen(false);
      setUploadData({
        categoryId: '',
        title: '',
        description: '',
        isPersonalData: false,
        requiresConsent: false,
        expiryDate: '',
        file: null
      });
      loadData();
    } catch (err) {
      alert('Errore nel caricamento: ' + (err.response?.data || err.message));
    } finally {
      setUploading(false);
    }
  };

  const handleDownload = async (documentId, fileName) => {
    try {
      const blob = await documentService.downloadDocument(documentId);
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = fileName;
      link.click();
      window.URL.revokeObjectURL(url);
    } catch (err) {
      alert('Errore nel download: ' + (err.response?.data || err.message));
    }
  };

  const handleApprove = async (documentId) => {
    try {
      await documentService.approveDocument(documentId);
      alert('Documento approvato!');
      loadData();
    } catch (err) {
      alert('Errore nell\'approvazione: ' + (err.response?.data || err.message));
    }
  };

  const handleReject = async (documentId) => {
    const reason = prompt('Motivo del rifiuto:');
    if (!reason) return;

    try {
      await documentService.rejectDocument(documentId, reason);
      alert('Documento rifiutato');
      loadData();
    } catch (err) {
      alert('Errore nel rifiuto: ' + (err.response?.data || err.message));
    }
  };

  if (loading && documents.length === 0) {
    return <div className={styles.loading}>Caricamento...</div>;
  }
  if (error) return <div className={styles.error}>{error}</div>;

  return (
    <div className={styles.container}>
      <div className={styles.header}>
        <h1>📁 Gestione Documenti Dipendenti</h1>
        <button className={styles.btnPrimary} onClick={() => setUploadModalOpen(true)}>
          ⬆️ Carica Documento
        </button>
      </div>

      {/* Search Filters */}
      <div className={styles.searchSection}>
        <div className={styles.searchRow}>
          <input
            type="text"
            placeholder="Cerca per titolo o descrizione..."
            value={searchParams.searchTerm}
            onChange={(e) => setSearchParams(prev => ({ ...prev, searchTerm: e.target.value }))}
            className={styles.searchInput}
          />

          <select
            value={searchParams.categoryId || ''}
            onChange={(e) => setSearchParams(prev => ({ ...prev, categoryId: e.target.value ? parseInt(e.target.value) : null }))}
            className={styles.searchSelect}
          >
            <option value="">Tutte le categorie</option>
            {categories.map(cat => (
              <option key={cat.id} value={cat.id}>{cat.name}</option>
            ))}
          </select>

          <select
            value={searchParams.status}
            onChange={(e) => setSearchParams(prev => ({ ...prev, status: e.target.value }))}
            className={styles.searchSelect}
          >
            <option value="">Tutti gli stati</option>
            <option value="Pending">In Attesa</option>
            <option value="Approved">Approvato</option>
            <option value="Rejected">Rifiutato</option>
          </select>

          <label className={styles.checkboxLabel}>
            <input
              type="checkbox"
              checked={searchParams.isExpiring}
              onChange={(e) => setSearchParams(prev => ({ ...prev, isExpiring: e.target.checked }))}
            />
            Solo in scadenza
          </label>

          <button className={styles.btnSearch} onClick={handleSearch}>
            🔍 Cerca
          </button>
        </div>
      </div>

      {/* Documents Table */}
      <div className={styles.section}>
        <h2>I Miei Documenti ({documents.length})</h2>
        <div className={styles.tableContainer}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Titolo</th>
                <th>Categoria</th>
                <th>Data Caricamento</th>
                <th>Scadenza</th>
                <th>Stato</th>
                <th>Versione</th>
                <th>Azioni</th>
              </tr>
            </thead>
            <tbody>
              {documents.map(doc => (
                <tr key={doc.id} className={doc.isExpired ? styles.rowExpired : doc.isExpiringSoon ? styles.rowExpiring : ''}>
                  <td>
                    <strong>{doc.title}</strong>
                    {doc.isPersonalData && <span className={styles.gdprBadge}>GDPR</span>}
                  </td>
                  <td>{doc.categoryName}</td>
                  <td>{new Date(doc.uploadedAt).toLocaleDateString('it-IT')}</td>
                  <td>
                    {doc.expiryDate ? (
                      <span className={doc.isExpired ? styles.expired : doc.isExpiringSoon ? styles.expiring : ''}>
                        {new Date(doc.expiryDate).toLocaleDateString('it-IT')}
                      </span>
                    ) : '-'}
                  </td>
                  <td>
                    <span className={`${styles.status} ${styles['status' + doc.approvalStatus]}`}>
                      {doc.approvalStatus}
                    </span>
                  </td>
                  <td>v{doc.version}</td>
                  <td>
                    <div className={styles.actions}>
                      <button
                        className={styles.btnDownload}
                        onClick={() => handleDownload(doc.id, doc.fileName)}
                        title="Download"
                      >
                        ⬇️
                      </button>
                      {doc.approvalStatus === 'Pending' && (
                        <>
                          <button
                            className={styles.btnApprove}
                            onClick={() => handleApprove(doc.id)}
                            title="Approva"
                          >
                            ✓
                          </button>
                          <button
                            className={styles.btnReject}
                            onClick={() => handleReject(doc.id)}
                            title="Rifiuta"
                          >
                            ✗
                          </button>
                        </>
                      )}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      {/* Upload Modal */}
      {uploadModalOpen && (
        <div className={styles.modal}>
          <div className={styles.modalContent}>
            <div className={styles.modalHeader}>
              <h2>⬆️ Carica Nuovo Documento</h2>
              <button className={styles.btnClose} onClick={() => setUploadModalOpen(false)}>✕</button>
            </div>

            <form onSubmit={handleUpload} className={styles.uploadForm}>
              <div className={styles.formGroup}>
                <label>Categoria <span className={styles.required}>*</span></label>
                <select
                  value={uploadData.categoryId}
                  onChange={(e) => setUploadData(prev => ({ ...prev, categoryId: e.target.value }))}
                  required
                >
                  <option value="">Seleziona categoria...</option>
                  {categories.map(cat => (
                    <option key={cat.id} value={cat.id}>{cat.name}</option>
                  ))}
                </select>
              </div>

              <div className={styles.formGroup}>
                <label>Titolo <span className={styles.required}>*</span></label>
                <input
                  type="text"
                  value={uploadData.title}
                  onChange={(e) => setUploadData(prev => ({ ...prev, title: e.target.value }))}
                  required
                  placeholder="Titolo del documento"
                />
              </div>

              <div className={styles.formGroup}>
                <label>Descrizione</label>
                <textarea
                  value={uploadData.description}
                  onChange={(e) => setUploadData(prev => ({ ...prev, description: e.target.value }))}
                  rows="3"
                  placeholder="Descrizione opzionale..."
                />
              </div>

              <div className={styles.formGroup}>
                <label>File <span className={styles.required}>*</span></label>
                <input
                  type="file"
                  onChange={(e) => setUploadData(prev => ({ ...prev, file: e.target.files[0] }))}
                  required
                />
              </div>

              <div className={styles.formGroup}>
                <label>Data Scadenza</label>
                <input
                  type="date"
                  value={uploadData.expiryDate}
                  onChange={(e) => setUploadData(prev => ({ ...prev, expiryDate: e.target.value }))}
                />
              </div>

              <div className={styles.checkboxGroup}>
                <label>
                  <input
                    type="checkbox"
                    checked={uploadData.isPersonalData}
                    onChange={(e) => setUploadData(prev => ({ ...prev, isPersonalData: e.target.checked }))}
                  />
                  Dati Personali (GDPR)
                </label>

                <label>
                  <input
                    type="checkbox"
                    checked={uploadData.requiresConsent}
                    onChange={(e) => setUploadData(prev => ({ ...prev, requiresConsent: e.target.checked }))}
                  />
                  Richiede Consenso
                </label>
              </div>

              <div className={styles.modalActions}>
                <button type="button" className={styles.btnCancel} onClick={() => setUploadModalOpen(false)} disabled={uploading}>
                  Annulla
                </button>
                <button type="submit" className={styles.btnSubmit} disabled={uploading}>
                  {uploading ? 'Caricamento...' : '✓ Carica'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default DocumentManager;
