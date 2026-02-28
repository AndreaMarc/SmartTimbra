import React, { useState, useEffect } from 'react';
import { certificationService } from '../../services/certificationService';
import api from '../../services/api';
import './PPEDashboard.css';

function EmployeeCertificationsList() {
  const [certifications, setCertifications] = useState([]);
  const [types, setTypes] = useState([]);
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showModal, setShowModal] = useState(false);
  const [editingCert, setEditingCert] = useState(null);
  const [uploadingDoc, setUploadingDoc] = useState(null);

  // Filters
  const [filterUser, setFilterUser] = useState('');
  const [filterType, setFilterType] = useState('');
  const [filterStatus, setFilterStatus] = useState('');

  const [formData, setFormData] = useState({
    userId: '',
    certificationTypeId: '',
    certificateNumber: '',
    issueDate: new Date().toISOString().split('T')[0],
    expiryDate: '',
    status: 'Valid',
    notes: ''
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      const [typesData, usersData] = await Promise.all([
        certificationService.getAllTypes(false),
        api.get('/users')
      ]);
      setTypes(typesData);
      setUsers(usersData.data);
      await loadCertifications();
      setError(null);
    } catch (err) {
      console.error('Error loading data:', err);
      setError('Errore nel caricamento dei dati');
    } finally {
      setLoading(false);
    }
  };

  const loadCertifications = async () => {
    try {
      // Load expiring certifications (covers most use cases)
      const data = await certificationService.getExpiringCertifications(9999, null);
      setCertifications(data);
    } catch (err) {
      console.error('Error loading certifications:', err);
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
    try {
      const dataToSend = {
        ...formData,
        userId: parseInt(formData.userId),
        certificationTypeId: parseInt(formData.certificationTypeId),
        expiryDate: formData.expiryDate || null
      };

      if (editingCert) {
        await certificationService.updateCertification(editingCert.id, dataToSend);
      } else {
        await certificationService.createCertification(dataToSend);
      }

      setShowModal(false);
      resetForm();
      loadCertifications();
    } catch (err) {
      console.error('Error saving certification:', err);
      alert('Errore nel salvataggio della certificazione');
    }
  };

  const handleEdit = (cert) => {
    setEditingCert(cert);
    setFormData({
      userId: cert.userId.toString(),
      certificationTypeId: cert.certificationTypeId.toString(),
      certificateNumber: cert.certificateNumber || '',
      issueDate: cert.issueDate.split('T')[0],
      expiryDate: cert.expiryDate ? cert.expiryDate.split('T')[0] : '',
      status: cert.status,
      notes: cert.notes || ''
    });
    setShowModal(true);
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Sei sicuro di voler eliminare questa certificazione?')) {
      return;
    }

    try {
      await certificationService.deleteCertification(id);
      loadCertifications();
    } catch (err) {
      console.error('Error deleting certification:', err);
      alert('Errore nell\'eliminazione della certificazione');
    }
  };

  const handleFileUpload = async (certId, file) => {
    if (!file) return;

    try {
      setUploadingDoc(certId);
      await certificationService.uploadDocument(certId, file);
      loadCertifications();
      alert('Documento caricato con successo!');
    } catch (err) {
      console.error('Error uploading document:', err);
      alert('Errore nel caricamento del documento');
    } finally {
      setUploadingDoc(null);
    }
  };

  const handleDownload = async (certId, fileName) => {
    try {
      const response = await certificationService.downloadDocument(certId);
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', fileName || 'certificate.pdf');
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
    } catch (err) {
      console.error('Error downloading document:', err);
      alert('Errore nel download del documento');
    }
  };

  const resetForm = () => {
    setFormData({
      userId: '',
      certificationTypeId: '',
      certificateNumber: '',
      issueDate: new Date().toISOString().split('T')[0],
      expiryDate: '',
      status: 'Valid',
      notes: ''
    });
    setEditingCert(null);
  };

  const handleCloseModal = () => {
    setShowModal(false);
    resetForm();
  };

  const formatDate = (date) => {
    return new Date(date).toLocaleDateString('it-IT');
  };

  const getStatusBadge = (status) => {
    const statusMap = {
      'Valid': { label: 'Valida', className: 'success' },
      'Expired': { label: 'Scaduta', className: 'danger' },
      'Suspended': { label: 'Sospesa', className: 'warning' },
      'Revoked': { label: 'Revocata', className: 'danger' },
      'PendingRenewal': { label: 'In Rinnovo', className: 'info' }
    };
    const info = statusMap[status] || { label: status, className: 'secondary' };
    return <span className={`status-badge ${info.className}`}>{info.label}</span>;
  };

  const getExpiryBadge = (expiryDate) => {
    if (!expiryDate) return null;

    const daysUntilExpiry = Math.ceil((new Date(expiryDate) - new Date()) / (1000 * 60 * 60 * 24));

    if (daysUntilExpiry < 0) {
      return <span className="days-badge critical">Scaduta</span>;
    } else if (daysUntilExpiry <= 7) {
      return <span className="days-badge critical">{daysUntilExpiry}g</span>;
    } else if (daysUntilExpiry <= 30) {
      return <span className="days-badge warning">{daysUntilExpiry}g</span>;
    }
    return null;
  };

  const filteredCertifications = certifications.filter(cert => {
    if (filterUser && cert.userId !== parseInt(filterUser)) return false;
    if (filterType && cert.certificationTypeId !== parseInt(filterType)) return false;
    if (filterStatus && cert.status !== filterStatus) return false;
    return true;
  });

  if (loading) {
    return (
      <div className="ppe-dashboard">
        <div className="loading-state">
          <div className="spinner"></div>
          <p>Caricamento certificazioni...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="ppe-dashboard">
        <div className="error-message">
          <span>⚠️</span>
          <p>{error}</p>
          <button onClick={loadData}>Riprova</button>
        </div>
      </div>
    );
  }

  return (
    <div className="ppe-dashboard">
      {/* Header */}
      <div className="dashboard-header">
        <h1>📜 Certificazioni Dipendenti</h1>
        <div className="header-actions">
          <button className="btn-primary" onClick={() => setShowModal(true)}>
            + Nuova Certificazione
          </button>
        </div>
      </div>

      {/* Filters */}
      <div className="section-card">
        <div style={{ padding: '20px 24px' }}>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(250px, 1fr))', gap: '16px' }}>
            <div className="form-group" style={{ margin: 0 }}>
              <label>Filtra per Dipendente</label>
              <select value={filterUser} onChange={(e) => setFilterUser(e.target.value)}>
                <option value="">Tutti i dipendenti</option>
                {users.map(user => (
                  <option key={user.id} value={user.id}>
                    {user.firstName} {user.lastName}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group" style={{ margin: 0 }}>
              <label>Filtra per Tipologia</label>
              <select value={filterType} onChange={(e) => setFilterType(e.target.value)}>
                <option value="">Tutte le tipologie</option>
                {types.map(type => (
                  <option key={type.id} value={type.id}>{type.name}</option>
                ))}
              </select>
            </div>

            <div className="form-group" style={{ margin: 0 }}>
              <label>Filtra per Stato</label>
              <select value={filterStatus} onChange={(e) => setFilterStatus(e.target.value)}>
                <option value="">Tutti gli stati</option>
                <option value="Valid">Valida</option>
                <option value="Expired">Scaduta</option>
                <option value="Suspended">Sospesa</option>
                <option value="Revoked">Revocata</option>
                <option value="PendingRenewal">In Rinnovo</option>
              </select>
            </div>
          </div>
        </div>
      </div>

      {/* Certifications Table */}
      <div className="section-card">
        <div className="section-header">
          <h2>Certificazioni ({filteredCertifications.length})</h2>
        </div>
        <div className="table-container">
          <table className="data-table">
            <thead>
              <tr>
                <th>Dipendente</th>
                <th>Certificazione</th>
                <th>Categoria</th>
                <th>N. Certificato</th>
                <th>Data Rilascio</th>
                <th>Data Scadenza</th>
                <th>Stato</th>
                <th>Documento</th>
                <th>Azioni</th>
              </tr>
            </thead>
            <tbody>
              {filteredCertifications.map(cert => (
                <tr key={cert.id}>
                  <td><strong>{cert.userFullName}</strong></td>
                  <td>{cert.certificationTypeName}</td>
                  <td>
                    <span className="category-badge">{cert.certificationTypeCategory}</span>
                  </td>
                  <td>{cert.certificateNumber || '-'}</td>
                  <td>{formatDate(cert.issueDate)}</td>
                  <td>
                    {cert.expiryDate ? (
                      <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                        {formatDate(cert.expiryDate)}
                        {getExpiryBadge(cert.expiryDate)}
                      </div>
                    ) : 'Nessuna'}
                  </td>
                  <td>{getStatusBadge(cert.status)}</td>
                  <td>
                    {cert.hasDocument ? (
                      <button
                        className="btn-small"
                        onClick={() => handleDownload(cert.id, cert.documentFileName)}
                        style={{ background: '#dbeafe', color: '#1e40af', borderColor: '#bfdbfe' }}
                      >
                        📥 Scarica
                      </button>
                    ) : (
                      <label style={{ position: 'relative', display: 'inline-block' }}>
                        <input
                          type="file"
                          accept=".pdf,.jpg,.jpeg,.png"
                          onChange={(e) => handleFileUpload(cert.id, e.target.files[0])}
                          style={{ display: 'none' }}
                          disabled={uploadingDoc === cert.id}
                        />
                        <button
                          className="btn-small"
                          onClick={(e) => e.currentTarget.previousSibling.click()}
                          disabled={uploadingDoc === cert.id}
                        >
                          {uploadingDoc === cert.id ? '⏳' : '📤 Carica'}
                        </button>
                      </label>
                    )}
                  </td>
                  <td>
                    <div style={{ display: 'flex', gap: '8px' }}>
                      <button className="btn-small" onClick={() => handleEdit(cert)}>
                        Modifica
                      </button>
                      <button
                        className="btn-small"
                        onClick={() => handleDelete(cert.id)}
                        style={{ background: '#fee2e2', color: '#991b1b', borderColor: '#fecaca' }}
                      >
                        Elimina
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {filteredCertifications.length === 0 && (
          <div style={{ padding: '60px 20px', textAlign: 'center', color: '#6b7280' }}>
            <div style={{ fontSize: '48px', marginBottom: '16px' }}>📜</div>
            <p>Nessuna certificazione trovata</p>
            <button className="btn-primary" onClick={() => setShowModal(true)} style={{ marginTop: '16px' }}>
              + Crea la prima certificazione
            </button>
          </div>
        )}
      </div>

      {/* Modal */}
      {showModal && (
        <div className="modal-overlay" onClick={handleCloseModal}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>{editingCert ? 'Modifica Certificazione' : 'Nuova Certificazione'}</h2>
              <button className="modal-close" onClick={handleCloseModal}>&times;</button>
            </div>

            <form onSubmit={handleSubmit}>
              <div className="form-grid">
                <div className="form-group">
                  <label>Dipendente *</label>
                  <select
                    name="userId"
                    value={formData.userId}
                    onChange={handleInputChange}
                    required
                  >
                    <option value="">Seleziona dipendente...</option>
                    {users.map(user => (
                      <option key={user.id} value={user.id}>
                        {user.firstName} {user.lastName} - {user.badgeCode}
                      </option>
                    ))}
                  </select>
                </div>

                <div className="form-group">
                  <label>Tipologia Certificazione *</label>
                  <select
                    name="certificationTypeId"
                    value={formData.certificationTypeId}
                    onChange={handleInputChange}
                    required
                  >
                    <option value="">Seleziona tipologia...</option>
                    {types.map(type => (
                      <option key={type.id} value={type.id}>{type.name}</option>
                    ))}
                  </select>
                </div>

                <div className="form-group">
                  <label>Numero Certificato</label>
                  <input
                    type="text"
                    name="certificateNumber"
                    value={formData.certificateNumber}
                    onChange={handleInputChange}
                    placeholder="es. CERT-2024-001"
                  />
                </div>

                <div className="form-group">
                  <label>Data Rilascio *</label>
                  <input
                    type="date"
                    name="issueDate"
                    value={formData.issueDate}
                    onChange={handleInputChange}
                    required
                  />
                </div>

                <div className="form-group">
                  <label>Data Scadenza</label>
                  <input
                    type="date"
                    name="expiryDate"
                    value={formData.expiryDate}
                    onChange={handleInputChange}
                  />
                  <small>Opzionale - se la certificazione scade</small>
                </div>

                <div className="form-group">
                  <label>Stato *</label>
                  <select
                    name="status"
                    value={formData.status}
                    onChange={handleInputChange}
                    required
                  >
                    <option value="Valid">Valida</option>
                    <option value="Expired">Scaduta</option>
                    <option value="Suspended">Sospesa</option>
                    <option value="Revoked">Revocata</option>
                    <option value="PendingRenewal">In Rinnovo</option>
                  </select>
                </div>
              </div>

              <div className="form-group">
                <label>Note</label>
                <textarea
                  name="notes"
                  value={formData.notes}
                  onChange={handleInputChange}
                  rows="3"
                  placeholder="Note aggiuntive sulla certificazione..."
                />
              </div>

              <div className="modal-actions">
                <button type="button" className="btn-secondary" onClick={handleCloseModal}>
                  Annulla
                </button>
                <button type="submit" className="btn-primary">
                  {editingCert ? 'Salva Modifiche' : 'Crea Certificazione'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}

export default EmployeeCertificationsList;
