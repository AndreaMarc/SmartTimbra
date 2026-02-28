import { useState, useEffect } from 'react';
import { leaveService } from '../../services/leaveService';
import { departmentsService } from '../../services/departments';
import { getAllGroups } from '../../services/hrApi';
import {
  startOfMonth,
  endOfMonth,
  eachDayOfInterval,
  format,
  addMonths,
  subMonths,
  isSameDay,
  startOfWeek,
  endOfWeek,
  isSameMonth,
  isWeekend,
  parseISO
} from 'date-fns';
import { it } from 'date-fns/locale';
import styles from './LeaveCalendar.module.css';

const LeaveCalendar = () => {
  const [currentMonth, setCurrentMonth] = useState(new Date());
  const [events, setEvents] = useState([]);
  const [departments, setDepartments] = useState([]);
  const [groups, setGroups] = useState([]);
  const [filters, setFilters] = useState({
    departmentId: '',
    employeeGroupId: ''
  });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Load initial data (departments and groups)
  useEffect(() => {
    loadInitialData();
  }, []);

  // Load calendar events when month or filters change
  useEffect(() => {
    loadCalendarEvents();
  }, [currentMonth, filters]);

  const loadInitialData = async () => {
    try {
      const [deptData, groupData] = await Promise.all([
        departmentsService.getAllDepartments(),
        getAllGroups()
      ]);
      setDepartments(deptData || []);
      setGroups(groupData || []);
    } catch (err) {
      console.error('Error loading initial data:', err);
      setError('Errore nel caricamento dei filtri');
    }
  };

  const loadCalendarEvents = async () => {
    try {
      setLoading(true);
      setError(null);

      const startDate = format(startOfMonth(currentMonth), 'yyyy-MM-dd');
      const endDate = format(endOfMonth(currentMonth), 'yyyy-MM-dd');

      const data = await leaveService.getCalendarEvents(
        startDate,
        endDate,
        filters.departmentId || null,
        filters.employeeGroupId || null
      );

      setEvents(data || []);
    } catch (err) {
      console.error('Error loading calendar events:', err);
      setError('Errore nel caricamento degli eventi');
    } finally {
      setLoading(false);
    }
  };

  const handlePreviousMonth = () => {
    setCurrentMonth(subMonths(currentMonth, 1));
  };

  const handleNextMonth = () => {
    setCurrentMonth(addMonths(currentMonth, 1));
  };

  const handleToday = () => {
    setCurrentMonth(new Date());
  };

  const handleFilterChange = (key, value) => {
    setFilters(prev => ({ ...prev, [key]: value }));
  };

  // Generate calendar days (including previous and next month days for complete weeks)
  const generateCalendarDays = () => {
    const monthStart = startOfMonth(currentMonth);
    const monthEnd = endOfMonth(currentMonth);
    const calendarStart = startOfWeek(monthStart, { weekStartsOn: 1 }); // Start on Monday
    const calendarEnd = endOfWeek(monthEnd, { weekStartsOn: 1 });

    return eachDayOfInterval({ start: calendarStart, end: calendarEnd });
  };

  // Get events for a specific day
  const getEventsForDay = (day) => {
    return events.filter(event => {
      const eventStart = parseISO(event.startDate);
      const eventEnd = parseISO(event.endDate);
      return day >= eventStart && day <= eventEnd;
    });
  };

  const calendarDays = generateCalendarDays();
  const weekDays = ['Lun', 'Mar', 'Mer', 'Gio', 'Ven', 'Sab', 'Dom'];

  return (
    <div className={styles.container}>
      <div className={styles.header}>
        <h1>Calendario Ferie Dipendenti</h1>
      </div>

      {/* Filters */}
      <div className={styles.filters}>
        <div className={styles.filterGroup}>
          <label htmlFor="department">Reparto:</label>
          <select
            id="department"
            value={filters.departmentId}
            onChange={(e) => handleFilterChange('departmentId', e.target.value)}
            className={styles.select}
          >
            <option value="">Tutti i Reparti</option>
            {departments.map(dept => (
              <option key={dept.id} value={dept.id}>{dept.name}</option>
            ))}
          </select>
        </div>

        <div className={styles.filterGroup}>
          <label htmlFor="group">Gruppo:</label>
          <select
            id="group"
            value={filters.employeeGroupId}
            onChange={(e) => handleFilterChange('employeeGroupId', e.target.value)}
            className={styles.select}
          >
            <option value="">Tutti i Gruppi</option>
            {groups.map(group => (
              <option key={group.id} value={group.id}>{group.name}</option>
            ))}
          </select>
        </div>
      </div>

      {/* Month Navigation */}
      <div className={styles.navigation}>
        <button onClick={handlePreviousMonth} className={styles.navButton}>
          ← Mese Precedente
        </button>
        <div className={styles.currentMonth}>
          <h2>{format(currentMonth, 'MMMM yyyy', { locale: it })}</h2>
          <button onClick={handleToday} className={styles.todayButton}>
            Oggi
          </button>
        </div>
        <button onClick={handleNextMonth} className={styles.navButton}>
          Mese Successivo →
        </button>
      </div>

      {/* Error Message */}
      {error && (
        <div className={styles.error}>
          {error}
        </div>
      )}

      {/* Loading State */}
      {loading ? (
        <div className={styles.loading}>
          Caricamento calendario...
        </div>
      ) : (
        <>
          {/* Legend */}
          <div className={styles.legend}>
            <div className={styles.legendItem}>
              <span className={styles.legendBox} style={{ backgroundColor: '#3b82f6' }}></span>
              <span>Ferie</span>
            </div>
            <div className={styles.legendItem}>
              <span>Totale eventi: {events.length}</span>
            </div>
          </div>

          {/* Calendar Grid */}
          <div className={styles.calendar}>
            {/* Week day headers */}
            {weekDays.map(day => (
              <div key={day} className={styles.weekDayHeader}>
                {day}
              </div>
            ))}

            {/* Calendar days */}
            {calendarDays.map((day, index) => {
              const dayEvents = getEventsForDay(day);
              const isCurrentMonth = isSameMonth(day, currentMonth);
              const isToday = isSameDay(day, new Date());
              const isWeekendDay = isWeekend(day);

              return (
                <div
                  key={index}
                  className={`${styles.dayCell} ${
                    !isCurrentMonth ? styles.otherMonth : ''
                  } ${isToday ? styles.today : ''} ${
                    isWeekendDay ? styles.weekend : ''
                  }`}
                >
                  <div className={styles.dayNumber}>
                    {format(day, 'd')}
                  </div>

                  <div className={styles.eventsContainer}>
                    {dayEvents.slice(0, 3).map((event, idx) => (
                      <div
                        key={`${event.leaveRequestId}-${idx}`}
                        className={styles.eventBadge}
                        style={{ backgroundColor: event.color }}
                        title={`${event.userFullName} - ${event.leaveTypeName}\n${event.userBadgeCode} - ${event.departmentName || 'N/A'}\n${event.totalDays} giorni`}
                      >
                        <span className={styles.eventName}>
                          {event.userFullName}
                        </span>
                        <span className={styles.eventType}>
                          {event.leaveTypeName}
                        </span>
                      </div>
                    ))}
                    {dayEvents.length > 3 && (
                      <div className={styles.moreEvents}>
                        +{dayEvents.length - 3} altro/i
                      </div>
                    )}
                  </div>
                </div>
              );
            })}
          </div>

          {/* Events List */}
          {events.length > 0 && (
            <div className={styles.eventsList}>
              <h3>Dettaglio Ferie del Mese</h3>
              <div className={styles.eventsTable}>
                <div className={styles.tableHeader}>
                  <div>Dipendente</div>
                  <div>Badge</div>
                  <div>Reparto</div>
                  <div>Tipo</div>
                  <div>Data Inizio</div>
                  <div>Data Fine</div>
                  <div>Giorni</div>
                </div>
                {events.map(event => (
                  <div key={event.leaveRequestId} className={styles.tableRow}>
                    <div>{event.userFullName}</div>
                    <div>{event.userBadgeCode}</div>
                    <div>{event.departmentName || 'N/A'}</div>
                    <div>
                      <span
                        className={styles.typeBadge}
                        style={{ backgroundColor: event.color }}
                      >
                        {event.leaveTypeName}
                      </span>
                    </div>
                    <div>{format(parseISO(event.startDate), 'dd/MM/yyyy')}</div>
                    <div>{format(parseISO(event.endDate), 'dd/MM/yyyy')}</div>
                    <div>{event.totalDays}</div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {events.length === 0 && !loading && (
            <div className={styles.noEvents}>
              Nessuna feria approvata per questo periodo.
            </div>
          )}
        </>
      )}
    </div>
  );
};

export default LeaveCalendar;
