import React, { useState, useEffect } from 'react';
import { useAuth } from '../../context/AuthContext';
import { timeEntriesService } from '../../services/timeentries';
import { formatDateTime, formatTime } from '../../utils/dateHelpers';
import './TimeEntry.css';

const TimeEntry = () => {
  const { user } = useAuth();
  const [lastEntry, setLastEntry] = useState(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState(null);
  const [currentTime, setCurrentTime] = useState(new Date());

  // Aggiorna l'ora ogni secondo
  useEffect(() => {
    const timer = setInterval(() => {
      setCurrentTime(new Date());
    }, 1000);

    return () => clearInterval(timer);
  }, []);

  // Carica ultima timbratura
  useEffect(() => {
    loadLastEntry();
  }, []);

  const loadLastEntry = async () => {
    try {
      const entry = await timeEntriesService.getMyLastTimeEntry();
      setLastEntry(entry);
    } catch (error) {
      // Nessuna timbratura trovata
      setLastEntry(null);
    }
  };

  const handleTimeEntry = async (entryType) => {
    setLoading(true);
    setMessage(null);

    try {
      await timeEntriesService.createTimeEntry({
        entryType,
        badgeType: 'Virtual',
        badgeCode: user.badgeCode,
        deviceInfo: navigator.userAgent,
      });

      setMessage({
        type: 'success',
        text: `Timbratura ${entryType === 'Entry' ? 'entrata' : 'uscita'} registrata con successo!`,
      });

      // Ricarica ultima timbratura
      await loadLastEntry();
    } catch (error) {
      setMessage({
        type: 'error',
        text:
          error.response?.data?.message ||
          'Errore durante la timbratura. Riprova.',
      });
    }

    setLoading(false);
  };

  const isLastEntry = lastEntry?.entryType === 'Entry';
  const canEntry = !lastEntry || lastEntry.entryType === 'Exit';
  const canExit = lastEntry && lastEntry.entryType === 'Entry';

  return (
    <div className="timeentry-container">
      <div className="timeentry-card">
        <div className="timeentry-header">
          <h1>Timbratura</h1>
          <div className="current-time">
            <div className="time-display">{formatTime(currentTime)}</div>
            <div className="date-display">
              {currentTime.toLocaleDateString('it-IT', {
                weekday: 'long',
                day: 'numeric',
                month: 'long',
                year: 'numeric',
              })}
            </div>
          </div>
        </div>

        {message && (
          <div className={`alert alert-${message.type}`}>{message.text}</div>
        )}

        <div className="status-badge">
          {isLastEntry ? (
            <div className="status status-in">
              <span className="status-dot"></span>
              SEI IN SEDE
            </div>
          ) : (
            <div className="status status-out">
              <span className="status-dot"></span>
              SEI FUORI SEDE
            </div>
          )}
        </div>

        <div className="button-group">
          <button
            className="btn btn-entry"
            onClick={() => handleTimeEntry('Entry')}
            disabled={loading || !canEntry}
          >
            {loading ? 'Timbratura in corso...' : 'Timbra Entrata'}
          </button>

          <button
            className="btn btn-exit"
            onClick={() => handleTimeEntry('Exit')}
            disabled={loading || !canExit}
          >
            {loading ? 'Timbratura in corso...' : 'Timbra Uscita'}
          </button>
        </div>

        {lastEntry && (
          <div className="last-entry">
            <h3>Ultima timbratura</h3>
            <div className="last-entry-info">
              <span className="entry-type">
                {lastEntry.entryType === 'Entry' ? 'ENTRATA' : 'USCITA'}
              </span>
              <span className="entry-time">{formatDateTime(lastEntry.timestamp)}</span>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default TimeEntry;
