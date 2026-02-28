import React, { useState } from 'react';
import QRScanner from './QRScanner';
import NFCScanner from './NFCScanner';
import './Scanner.css';

const ReaderMode = () => {
  const [mode, setMode] = useState('qr'); // 'qr' o 'nfc'

  return (
    <div className="reader-mode">
      <div className="mode-selector">
        <button
          className={`mode-btn ${mode === 'qr' ? 'active' : ''}`}
          onClick={() => setMode('qr')}
        >
          📷 QR Code
        </button>
        <button
          className={`mode-btn ${mode === 'nfc' ? 'active' : ''}`}
          onClick={() => setMode('nfc')}
        >
          📱 NFC
        </button>
      </div>

      {mode === 'qr' ? <QRScanner /> : <NFCScanner />}
    </div>
  );
};

export default ReaderMode;
