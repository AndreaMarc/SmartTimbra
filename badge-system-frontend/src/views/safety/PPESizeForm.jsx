import { useState, useEffect } from 'react';
import ppeSizesApi from '../../services/api/ppeSizes';
import axios from 'axios';
import { LoadingSpinner } from '../../components/ui/LoadingSpinner';
import { ErrorMessage } from '../../components/ui/ErrorMessage';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

const PPESizeForm = () => {
  const [ppeTypes, setPpeTypes] = useState([]);
  const [sizes, setSizes] = useState({});
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [formStatus, setFormStatus] = useState(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      // Load PPE types
      const typesResponse = await axios.get(`${API_BASE_URL}/ppe/types`);
      setPpeTypes(typesResponse.data);

      // Load existing sizes
      const sizesResponse = await ppeSizesApi.getMySizes();
      const sizesMap = {};
      sizesResponse.forEach(s => {
        sizesMap[s.ppeTypeId] = s.size;
      });
      setSizes(sizesMap);

      // Load form status
      const statusResponse = await ppeSizesApi.getFormStatus();
      setFormStatus(statusResponse);

      setError(null);
    } catch (err) {
      setError('Errore nel caricamento dei dati: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleSizeChange = (ppeTypeId, size) => {
    setSizes({ ...sizes, [ppeTypeId]: size });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    // Validate mandatory sizes
    const mandatoryTypes = ppeTypes.filter(t => t.isMandatory);
    const missingSizes = mandatoryTypes.filter(t => !sizes[t.id]);

    if (missingSizes.length > 0) {
      alert(`Compila tutte le taglie obbligatorie: ${missingSizes.map(t => t.name).join(', ')}`);
      return;
    }

    try {
      setSubmitting(true);
      const formData = {
        sizes: Object.entries(sizes).map(([ppeTypeId, size]) => ({
          ppeTypeId: parseInt(ppeTypeId),
          size
        }))
      };

      await ppeSizesApi.submitSizeForm(formData);
      alert('Taglie salvate con successo!');
      loadData();
    } catch (err) {
      alert('Errore nel salvataggio: ' + err.message);
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) return <LoadingSpinner />;
  if (error) return <ErrorMessage message={error} />;

  return (
    <div className="max-w-4xl mx-auto p-6">
      <h1 className="text-2xl font-bold mb-6">Inserimento Taglie DPI</h1>

      {formStatus?.hasCompletedForm && (
        <div className="bg-green-50 border border-green-200 rounded p-4 mb-6">
          <p className="text-green-800">
            Taglie già inserite il {new Date(formStatus.completedAt).toLocaleDateString()}.
            Puoi modificarle qui sotto.
          </p>
        </div>
      )}

      <form onSubmit={handleSubmit} className="bg-white rounded shadow p-6">
        <div className="space-y-6">
          {ppeTypes.map(type => (
            <div key={type.id} className="flex items-center space-x-4">
              <div className="w-1/3">
                <label className="font-medium">
                  {type.name}
                  {type.isMandatory && <span className="text-red-500">*</span>}
                </label>
                <p className="text-sm text-gray-500">{type.description}</p>
              </div>
              <div className="w-2/3">
                <input
                  type="text"
                  value={sizes[type.id] || ''}
                  onChange={(e) => handleSizeChange(type.id, e.target.value)}
                  placeholder="Es: M, 42, L"
                  className="w-full border rounded px-3 py-2"
                  required={type.isMandatory}
                />
              </div>
            </div>
          ))}
        </div>

        <div className="mt-6 flex justify-end">
          <button
            type="submit"
            disabled={submitting}
            className="bg-blue-600 text-white px-6 py-2 rounded hover:bg-blue-700 disabled:bg-gray-400"
          >
            {submitting ? 'Salvataggio...' : 'Salva Taglie'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default PPESizeForm;
