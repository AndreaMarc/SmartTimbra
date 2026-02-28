import React, { useState, useEffect } from 'react';
import { badgesService } from '../../services/badges';
import { formatDateTime } from '../../utils/dateHelpers';
import './Scanner.css';

const NFCScanner = () => {
  const [nfcSupported, setNfcSupported] = useState(false);
  const [scanning, setScanning] = useState(false);
  const [lastScan, setLastScan] = useState(null);
  const [message, setMessage] = useState(null);

  useEffect(() => {
    // Verifica supporto Web NFC API
    if ('NDEFReader' in window) {
      setNfcSupported(true);
    } else {
      setNfcSupported(false);
      setMessage({
        type: 'warning',
        text: 'NFC non supportato su questo dispositivo. Web NFC funziona solo su Chrome per Android.',
      });
    }
  }, []);

  const startScanning = async () => {
    if (!nfcSupported) {
      setMessage({
        type: 'error',
        text: 'NFC non disponibile su questo browser/dispositivo',
      });
      return;
    }

    try {
      const ndef = new NDEFReader();
      await ndef.scan();

      setScanning(true);
      setMessage({
        type: 'info',
        text: '📱 Avvicina un badge NFC...',
      });

      ndef.addEventListener('reading', async ({ message, serialNumber }) => {
        // serialNumber è l'UID unico del tag NFC
        const badgeCode = `NFC-${serialNumber}`;

        // Leggi il contenuto del tag (se presente)
        let storedBadgeCode = null;
        if (message.records.length > 0) {
          const textDecoder = new TextDecoder();
          for (const record of message.records) {
            if (record.recordType === 'text') {
              storedBadgeCode = textDecoder.decode(record.data);
              break;
            }
          }
        }

        // Usa il codice memorizzato nel tag, altrimenti usa l'UID
        const finalBadgeCode = storedBadgeCode || badgeCode;

        await handleScan(finalBadgeCode);
      });

      ndef.addEventListener('readingerror', () => {
        setMessage({
          type: 'error',
          text: 'Errore nella lettura del tag NFC',
        });
      });
    } catch (error) {
      console.error('Errore NFC:', error);
      setMessage({
        type: 'error',
        text: `Errore: ${error.message}. Controlla i permessi NFC.`,
      });
      setScanning(false);
    }
  };

  const stopScanning = () => {
    setScanning(false);
    setMessage(null);
  };

  const handleScan = async (badgeCode) => {
    setMessage({ type: 'info', text: 'Elaborazione...' });

    try {
      const result = await badgesService.scanBadge(
        badgeCode,
        'NFC',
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

      // Resetta il messaggio dopo 3 secondi
      setTimeout(() => {
        setMessage({
          type: 'info',
          text: '📱 Avvicina un badge NFC...',
        });
      }, 3000);
    } catch (error) {
      setMessage({
        type: 'error',
        text:
          error.response?.data?.message ||
          'Badge non valido o timbratura duplicata',
      });

      // Resetta il messaggio dopo 3 secondi
      setTimeout(() => {
        setMessage({
          type: 'info',
          text: '📱 Avvicina un badge NFC...',
        });
      }, 3000);
    }
  };

  if (!nfcSupported) {
    return (
      <div className="scanner-container">
        <div className="scanner-card">
          <div className="scanner-header">
            <h2>📱 Lettore NFC</h2>
            <p>Badge fisici con chip NFC</p>
          </div>

          <div className="nfc-not-supported">
            <div className="icon">❌</div>
            <h3>NFC Non Supportato</h3>
            <p>
              La Web NFC API è disponibile solo su <strong>Chrome per Android</strong>.
            </p>
            <ul>
              <li>Apri questa pagina con Chrome su Android</li>
              <li>Assicurati che NFC sia attivo nelle impostazioni</li>
              <li>Concedi i permessi NFC quando richiesto</li>
            </ul>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="scanner-container">
      <div className="scanner-card">
        <div className="scanner-header">
          <h2>📱 Lettore NFC</h2>
          <p>Avvicina il badge fisico al dispositivo</p>
        </div>

        <div className="nfc-view">
          {!scanning ? (
            <div className="nfc-placeholder">
              <div className="placeholder-icon">📱</div>
              <p>Premi "Avvia Lettore NFC" per iniziare</p>
            </div>
          ) : (
            <div className="nfc-active">
              <div className="nfc-animation">
                <div className="wave"></div>
                <div className="wave"></div>
                <div className="wave"></div>
                <div className="nfc-icon">📱</div>
              </div>
              <p className="nfc-instruction">
                Avvicina il badge NFC al dispositivo
              </p>
            </div>
          )}
        </div>

        {message && (
          <div className={`alert alert-${message.type}`}>{message.text}</div>
        )}

        <div className="scanner-controls">
          {!scanning ? (
            <button className="btn btn-primary btn-lg" onClick={startScanning}>
              Avvia Lettore NFC
            </button>
          ) : (
            <button className="btn btn-danger btn-lg" onClick={stopScanning}>
              Ferma Lettore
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

        <div className="nfc-info">
          <h4>ℹ️ Informazioni NFC</h4>
          <ul>
            <li>Assicurati che NFC sia attivo sul dispositivo</li>
            <li>Il badge deve contenere un tag NFC compatibile</li>
            <li>Avvicina il badge al retro del telefono/tablet</li>
            <li>Attendi la vibrazione/suono di conferma</li>
          </ul>
        </div>
      </div>
    </div>
  );
};

export default NFCScanner;
