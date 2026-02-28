import './ScheduleCalendar.css';

const DAYS = ['Lunedì', 'Martedì', 'Mercoledì', 'Giovedì', 'Venerdì', 'Sabato', 'Domenica'];

function ScheduleCalendar({ rules = [] }) {
  const getRuleForDay = (dayIndex) => {
    return rules.find(r => r.dayOfWeek === dayIndex + 1);
  };

  const formatTime = (timeString) => {
    if (!timeString) return '';
    return timeString.substring(0, 5); // HH:MM
  };

  const calculateDuration = (startTime, endTime, breakStart, breakEnd) => {
    if (!startTime || !endTime) return 0;

    const [sh, sm] = startTime.split(':').map(Number);
    const [eh, em] = endTime.split(':').map(Number);

    let totalMinutes = (eh * 60 + em) - (sh * 60 + sm);

    if (breakStart && breakEnd) {
      const [bsh, bsm] = breakStart.split(':').map(Number);
      const [beh, bem] = breakEnd.split(':').map(Number);
      const breakMinutes = (beh * 60 + bem) - (bsh * 60 + bsm);
      totalMinutes -= breakMinutes;
    }

    return (totalMinutes / 60).toFixed(1);
  };

  return (
    <div className="schedule-calendar">
      <div className="calendar-grid">
        {DAYS.map((dayName, index) => {
          const rule = getRuleForDay(index);

          return (
            <div
              key={index}
              className={`calendar-day ${rule ? 'has-rule' : 'no-rule'}`}
            >
              <div className="day-header">
                <span className="day-name">{dayName}</span>
                {rule && (
                  <span className="day-hours">{rule.expectedHours}h</span>
                )}
              </div>

              {rule ? (
                <div className="day-content">
                  <div className="time-block work-block">
                    <div className="time-label">Lavoro</div>
                    <div className="time-range">
                      {formatTime(rule.startTime)} - {formatTime(rule.endTime)}
                    </div>
                  </div>

                  {rule.breakStart && rule.breakEnd && (
                    <div className="time-block break-block">
                      <div className="time-label">Pausa</div>
                      <div className="time-range">
                        {formatTime(rule.breakStart)} - {formatTime(rule.breakEnd)}
                      </div>
                    </div>
                  )}

                  <div className="day-summary">
                    <div className="summary-item">
                      <span className="summary-label">Totale:</span>
                      <span className="summary-value">
                        {calculateDuration(
                          rule.startTime,
                          rule.endTime,
                          rule.breakStart,
                          rule.breakEnd
                        )}h
                      </span>
                    </div>
                  </div>
                </div>
              ) : (
                <div className="day-content-empty">
                  <div className="empty-icon">🚫</div>
                  <div className="empty-text">Riposo</div>
                </div>
              )}
            </div>
          );
        })}
      </div>

      {/* Weekly Summary */}
      <div className="weekly-summary">
        <h3>📊 Riepilogo Settimanale</h3>
        <div className="summary-grid">
          <div className="summary-card">
            <div className="summary-card-value">
              {rules.filter(r => r.isWorkingDay).length}
            </div>
            <div className="summary-card-label">Giorni Lavorativi</div>
          </div>

          <div className="summary-card">
            <div className="summary-card-value">
              {rules.reduce((sum, r) => sum + parseFloat(r.expectedHours || 0), 0).toFixed(1)}h
            </div>
            <div className="summary-card-label">Ore Totali</div>
          </div>

          <div className="summary-card">
            <div className="summary-card-value">
              {rules.length > 0
                ? (rules.reduce((sum, r) => sum + parseFloat(r.expectedHours || 0), 0) / rules.length).toFixed(1)
                : 0}h
            </div>
            <div className="summary-card-label">Media Giornaliera</div>
          </div>

          <div className="summary-card">
            <div className="summary-card-value">
              {7 - rules.filter(r => r.isWorkingDay).length}
            </div>
            <div className="summary-card-label">Giorni Riposo</div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default ScheduleCalendar;
