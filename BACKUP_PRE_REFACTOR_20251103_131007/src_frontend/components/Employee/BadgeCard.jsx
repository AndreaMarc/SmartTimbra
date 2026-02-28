import React, { useState, useEffect } from 'react';
import { QRCodeSVG } from 'qrcode.react';
import { useAuth } from '../../context/AuthContext';
import { usersService } from '../../services/users';
import './BadgeCard.css';

const BadgeCard = () => {
  const { user } = useAuth();
  const [qrCodeUrl, setQrCodeUrl] = useState(null);

  useEffect(() => {
    loadQRCode();
  }, []);

  const loadQRCode = async () => {
    try {
      const url = await usersService.getUserQRCode(user.id);
      setQrCodeUrl(url);
    } catch (error) {
      console.error('Errore nel caricamento del QR code:', error);
    }
  };

  return (
    <div className="badge-container">
      <div className="badge-card">
        <div className="badge-header">
          <h2>Il Mio Badge Virtuale</h2>
          <p>Mostra questo QR code al lettore per timbrare</p>
        </div>

        <div className="badge-content">
          <div className="qr-code-container">
            <QRCodeSVG value={user.badgeCode} size={250} level="H" />
          </div>

          <div className="badge-info">
            <div className="info-row">
              <span className="info-label">Nome:</span>
              <span className="info-value">{user.fullName}</span>
            </div>
            <div className="info-row">
              <span className="info-label">Codice Badge:</span>
              <span className="info-value">{user.badgeCode}</span>
            </div>
            <div className="info-row">
              <span className="info-label">Reparto:</span>
              <span className="info-value">{user.departmentName || 'N/A'}</span>
            </div>
          </div>
        </div>

        <div className="badge-footer">
          <p>Questo badge è personale e non trasferibile</p>
        </div>
      </div>
    </div>
  );
};

export default BadgeCard;
