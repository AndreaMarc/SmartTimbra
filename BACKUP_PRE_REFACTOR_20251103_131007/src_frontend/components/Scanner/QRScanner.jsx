import React, { useState, useEffect } from 'react';
import { Html5Qrcode } from 'html5-qrcode';
import { badgesService } from '../../services/badges';
import { formatDateTime } from '../../utils/dateHelpers';
import './Scanner.css';

const QRScanner = () => {
  const [scanning, setScanning] = useState(false);
  const [scanner, setScanner] = useState(null);
  const [lastScan, setLastScan] = useState(null);
  const [message, setMessage] = useState(null);
  const [cameras, setCameras] = useState([]);
  const [selectedCamera, setSelectedCamera] = useState(null);

  useEffect(() => {
    // Carica lista fotocamere disponibili
    Html5Qrcode.getCameras()
      .then((devices) => {
        if (devices && devices.length) {
          setCameras(devices);
          // Seleziona la prima camera (di solito quella posteriore su mobile)
          setSelectedCamera(devices[0].id);
        }
      })
      .catch((err) => {
        console.error('Errore nel caricamento delle fotocamere:', err);
      });

    return () => {
      stopScanning();
    };
  }, []);

  const startScanning = async () => {
    try {
      const html5QrCode = new Html5Qrcode('qr-reader');
      setScanner(html5QrCode);

      await html5QrCode.start(
        selectedCamera || { facingMode: 'environment' },
        {
          fps: 10,
          qrbox: { width: 250, height: 250 },
        },
        async (decodedText) => {
          // QR code scansionato
          await handleScan(decodedText);
        },
        (errorMessage) => {
          // Errori di scansione (normali, ignorali)
        }
      );

      setScanning(true);
      setMessage(null);
    } catch (error) {
      console.error('Errore nell\'avvio dello scanner:', error);
      setMessage({
        type: 'error',
        text: 'Impossibile avviare la fotocamera. Controlla i permessi.',
      });
    }
  };

  const stopScanning = async () => {
    if (scanner) {
      try {
        await scanner.stop();
        scanner.clear();
      } catch (error) {
        console.error('Errore nella chiusura dello scanner:', error);
      }
    }
    setScanning(false);
    setScanner(null);
  };

  const handleScan = async (badgeCode) => {
    // Ferma temporaneamente lo scanner per evitare scan multipli
    await stopScanning();

    setMessage({ type: 'info', text: 'Elaborazione...' });

    try {
      const result = await badgesService.scanBadge(
        badgeCode,
        'QRCode',
        navigator.userAgent
      );

      setLastScan({
        userName: result.userFullName,
        entryType: result.entryType,
        timestamp: result.timestamp,
        badgeCode: badgeCode,
      });

      setMessage({
        type: 'success',
        text: `✓ ${result.userFullName} - ${result.entryType === 'Entry' ? 'ENTRATA' : 'USCITA'} registrata!`,
      });

      // Riavvia lo scanner dopo 3 secondi
      setTimeout(() => {
        setMessage(null);
        startScanning();
      }, 3000);
    } catch (error) {
      setMessage({
        type: 'error',
        text:
          error.response?.data?.message ||
          'Badge non valido o timbratura duplicata',
      });

      // Riavvia lo scanner dopo 3 secondi
      setTimeout(() => {
        setMessage(null);
        startScanning();
      }, 3000);
    }
  };

  return (
    <div className="scanner-container">
      <div className="scanner-card">
        <div className="scanner-header">
          <h2>📷 Scanner QR Code</h2>
          <p>Inquadra il badge QR per registrare la timbratura</p>
        </div>

        {cameras.length > 1 && !scanning && (
          <div className="camera-selector">
            <label>Seleziona fotocamera:</label>
            <select
              value={selectedCamera}
              onChange={(e) => setSelectedCamera(e.target.value)}
            >
              {cameras.map((camera) => (
                <option key={camera.id} value={camera.id}>
                  {camera.label || `Camera ${camera.id}`}
                </option>
              ))}
            </select>
          </div>
        )}

        <div className="scanner-view">
          <div id="qr-reader" className={scanning ? 'scanning' : 'idle'}></div>

          {!scanning && (
            <div className="scanner-placeholder">
              <div className="placeholder-icon">📷</div>
              <p>Premi "Avvia Scanner" per iniziare</p>
            </div>
          )}
        </div>

        {message && (
          <div className={`alert alert-${message.type}`}>{message.text}</div>
        )}

        <div className="scanner-controls">
          {!scanning ? (
            <button className="btn btn-primary btn-lg" onClick={startScanning}>
              Avvia Scanner
            </button>
          ) : (
            <button className="btn btn-danger btn-lg" onClick={stopScanning}>
              Ferma Scanner
            </button>
          )}
        </div>

        {lastScan && (
          <div className="last-scan">
            <h3>Ultima scansione</h3>
            <div className="scan-info">
              <div className="scan-row">
                <span className="label">Dipendente:</span>
                <span className="value">{lastScan.userName}</span>
              </div>
              <div className="scan-row">
                <span className="label">Tipo:</span>
                <span
                  className={`badge ${lastScan.entryType === 'Entry' ? 'badge-success' : 'badge-danger'}`}
                >
                  {lastScan.entryType === 'Entry' ? 'ENTRATA' : 'USCITA'}
                </span>
              </div>
              <div className="scan-row">
                <span className="label">Orario:</span>
                <span className="value">{formatDateTime(lastScan.timestamp)}</span>
              </div>
              <div className="scan-row">
                <span className="label">Badge:</span>
                <span className="value code">{lastScan.badgeCode}</span>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default QRScanner;
