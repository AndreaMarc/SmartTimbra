import { useState, useEffect } from 'react';
import ppeSizesApi from '../../services/api/ppeSizes';
import axios from 'axios';
import './Modal.css';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

const SizeFormModal = ({ isOpen, onClose, onComplete }) => {
  const [ppeTypes, setPpeTypes] = useState([]);
  const [sizes, setSizes] = useState({});
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (isOpen) {
      loadPPETypes();
    }
  }, [isOpen]);

  const loadPPETypes = async () => {
    try {
      setLoading(true);
      // Load PPE types (only mandatory ones for first-time form)
      const typesResponse = await axios.get(`${API_BASE_URL}/ppe/types`);
      setPpeTypes(typesResponse.data.filter(t => t.isMandatory));
      setError(null);
    } catch (err) {
      setError('Errore nel caricamento dei tipi DPI: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleSizeChange = (ppeTypeId, size) => {
    setSizes({ ...sizes, [ppeTypeId]: size });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    // Validate all mandatory sizes are filled
    const missingSizes = ppeTypes.filter(t => !sizes[t.id] || !sizes[t.id].trim());

    if (missingSizes.length > 0) {
      alert(`Compila tutte le taglie obbligatorie: ${missingSizes.map(t => t.name).join(', ')}`);
      return;
    }

    try {
      setSubmitting(true);
      const formData = {
        sizes: Object.entries(sizes).map(([ppeTypeId, size]) => ({
          ppeTypeId: parseInt(ppeTypeId),
          size: size.trim()
        }))
      };

      await ppeSizesApi.submitSizeForm(formData);

      // Notify parent component
      if (onComplete) {
        onComplete();
      }

      alert('Taglie salvate con successo!');
      onClose();
    } catch (err) {
      alert('Errore nel salvataggio: ' + err.message);
    } finally {
      setSubmitting(false);
    }
  };

  if (!isOpen) return null;

  return (
    <div className="modal-overlay">
      <div className="modal-content size-form-modal">
        <div className="modal-header">
          <h2>Inserimento Taglie DPI Obbligatorie</h2>
          <p className="modal-subtitle">
            Per favore inserisci le tue taglie per i dispositivi di protezione individuale.
            Questi dati saranno utilizzati per le future assegnazioni DPI.
          </p>
        </div>

        {loading ? (
          <div className="modal-loading">
            <div className="spinner"></div>
            <p>Caricamento...</p>
          </div>
        ) : error ? (
          <div className="modal-error">
            <p>{error}</p>
          </div>
        ) : (
          <form onSubmit={handleSubmit} className="modal-body">
            <div className="size-form-grid">
              {ppeTypes.map(type => (
                <div key={type.id} className="size-form-item">
                  <label className="size-label">
                    {type.name}
                    <span className="required">*</span>
                  </label>
                  {type.description && (
                    <p className="size-description">{type.description}</p>
                  )}
                  <input
                    type="text"
                    value={sizes[type.id] || ''}
                    onChange={(e) => handleSizeChange(type.id, e.target.value)}
                    placeholder={getSizePlaceholder(type.category)}
                    className="form-control"
                    required
                  />
                </div>
              ))}
            </div>

            <div className="modal-footer">
              <button
                type="submit"
                disabled={submitting}
                className="btn btn-primary"
              >
                {submitting ? 'Salvataggio...' : 'Salva Taglie'}
              </button>
            </div>

            <p className="modal-note">
              <strong>Nota:</strong> Questa operazione deve essere completata prima di poter accedere al sistema.
              Le taglie possono essere modificate successivamente dal tuo profilo.
            </p>
          </form>
        )}
      </div>
    </div>
  );
};

// Helper function to provide context-specific placeholders
const getSizePlaceholder = (category) => {
  const placeholders = {
    'Calzature': 'Es: 42, 43, 44',
    'Abbigliamento': 'Es: S, M, L, XL',
    'Guanti': 'Es: S, M, L',
    'Caschi': 'Es: 52, 54, 56',
    'Protezioni': 'Es: M, L'
  };

  return placeholders[category] || 'Es: M, 42, L';
};

export default SizeFormModal;
