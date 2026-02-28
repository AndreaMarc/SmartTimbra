import { useState, useEffect } from 'react';
import axios from 'axios';
import ppeSizesApi from '../../services/api/ppeSizes';
import ppeRequestsApi from '../../services/api/ppeRequests';
import { LoadingSpinner } from '../ui/LoadingSpinner';
import { ErrorMessage } from '../ui/ErrorMessage';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

const PPERequestForm = ({ onSuccess, onCancel }) => {
  const [ppeTypes, setPpeTypes] = useState([]);
  const [mySizes, setMySizes] = useState({});
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState(null);

  const [formData, setFormData] = useState({
    ppeTypeId: '',
    quantity: 1,
    requestedSize: '',
    reason: '',
    urgency: 'Low'
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      // Load PPE types
      const typesResponse = await axios.get(`${API_BASE_URL}/ppe/types`);
      setPpeTypes(typesResponse.data);

      // Load my saved sizes
      const sizesResponse = await ppeSizesApi.getMySizes();
      const sizesMap = {};
      sizesResponse.forEach(s => {
        sizesMap[s.ppeTypeId] = s.size;
      });
      setMySizes(sizesMap);

      setError(null);
    } catch (err) {
      setError('Errore nel caricamento dei dati: ' + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handlePPETypeChange = (ppeTypeId) => {
    setFormData({
      ...formData,
      ppeTypeId: ppeTypeId,
      requestedSize: mySizes[ppeTypeId] || ''
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!formData.ppeTypeId) {
      alert('Seleziona un tipo di DPI');
      return;
    }

    if (formData.quantity < 1 || formData.quantity > 10) {
      alert('La quantità deve essere tra 1 e 10');
      return;
    }

    if (!formData.reason || formData.reason.trim().length < 10) {
      alert('Inserisci una motivazione di almeno 10 caratteri');
      return;
    }

    try {
      setSubmitting(true);
      await ppeRequestsApi.createRequest({
        ppeTypeId: parseInt(formData.ppeTypeId),
        quantity: formData.quantity,
        requestedSize: formData.requestedSize || null,
        reason: formData.reason,
        urgency: formData.urgency
      });

      alert('Richiesta inviata con successo!');
      if (onSuccess) onSuccess();
    } catch (err) {
      alert('Errore nell\'invio della richiesta: ' + err.message);
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) return <LoadingSpinner />;
  if (error) return <ErrorMessage message={error} />;

  return (
    <form onSubmit={handleSubmit} className="space-y-6">
      {/* PPE Type Selection */}
      <div>
        <label className="block text-sm font-medium mb-2">
          Tipo DPI <span className="text-red-500">*</span>
        </label>
        <select
          value={formData.ppeTypeId}
          onChange={(e) => handlePPETypeChange(e.target.value)}
          className="w-full border rounded px-3 py-2"
          required
        >
          <option value="">-- Seleziona tipo DPI --</option>
          {ppeTypes.map(type => (
            <option key={type.id} value={type.id}>
              {type.name}
              {mySizes[type.id] && ` (Taglia tua: ${mySizes[type.id]})`}
            </option>
          ))}
        </select>
      </div>

      {/* Size */}
      <div>
        <label className="block text-sm font-medium mb-2">
          Taglia
        </label>
        <input
          type="text"
          value={formData.requestedSize}
          onChange={(e) => setFormData({ ...formData, requestedSize: e.target.value })}
          placeholder="Es: M, 42, L (lascia vuoto per usare la tua taglia salvata)"
          className="w-full border rounded px-3 py-2"
        />
        {formData.ppeTypeId && mySizes[formData.ppeTypeId] && (
          <p className="text-sm text-gray-600 mt-1">
            La tua taglia salvata: <strong>{mySizes[formData.ppeTypeId]}</strong>
          </p>
        )}
      </div>

      {/* Quantity */}
      <div>
        <label className="block text-sm font-medium mb-2">
          Quantità <span className="text-red-500">*</span>
        </label>
        <input
          type="number"
          min="1"
          max="10"
          value={formData.quantity}
          onChange={(e) => setFormData({ ...formData, quantity: parseInt(e.target.value) })}
          className="w-full border rounded px-3 py-2"
          required
        />
      </div>

      {/* Urgency */}
      <div>
        <label className="block text-sm font-medium mb-2">
          Urgenza <span className="text-red-500">*</span>
        </label>
        <div className="space-y-2">
          <label className="flex items-center">
            <input
              type="radio"
              value="Low"
              checked={formData.urgency === 'Low'}
              onChange={(e) => setFormData({ ...formData, urgency: e.target.value })}
              className="mr-2"
            />
            <span className="text-green-700">🟢 Bassa - Posso aspettare</span>
          </label>
          <label className="flex items-center">
            <input
              type="radio"
              value="Medium"
              checked={formData.urgency === 'Medium'}
              onChange={(e) => setFormData({ ...formData, urgency: e.target.value })}
              className="mr-2"
            />
            <span className="text-yellow-700">🟡 Media - Serve entro qualche giorno</span>
          </label>
          <label className="flex items-center">
            <input
              type="radio"
              value="High"
              checked={formData.urgency === 'High'}
              onChange={(e) => setFormData({ ...formData, urgency: e.target.value })}
              className="mr-2"
            />
            <span className="text-red-700">🔴 Alta - Serve urgentemente</span>
          </label>
        </div>
      </div>

      {/* Reason */}
      <div>
        <label className="block text-sm font-medium mb-2">
          Motivazione <span className="text-red-500">*</span>
        </label>
        <textarea
          value={formData.reason}
          onChange={(e) => setFormData({ ...formData, reason: e.target.value })}
          placeholder="Spiega perché hai bisogno di questo DPI (minimo 10 caratteri)"
          className="w-full border rounded px-3 py-2 h-24"
          required
          minLength="10"
        />
        <p className="text-sm text-gray-500 mt-1">
          {formData.reason.length}/10 caratteri (minimo)
        </p>
      </div>

      {/* Action Buttons */}
      <div className="flex justify-end space-x-3 pt-4 border-t">
        <button
          type="button"
          onClick={onCancel}
          className="px-4 py-2 border rounded hover:bg-gray-50"
          disabled={submitting}
        >
          Annulla
        </button>
        <button
          type="submit"
          disabled={submitting}
          className="bg-blue-600 text-white px-6 py-2 rounded hover:bg-blue-700 disabled:bg-gray-400"
        >
          {submitting ? 'Invio in corso...' : 'Invia Richiesta'}
        </button>
      </div>
    </form>
  );
};

export default PPERequestForm;
