# 🔴 SmartTimbra - Cruscotto Live Presenze
**Piano di Implementazione Completo**
**Data Creazione:** 3 Novembre 2025
**Status:** In Implementazione - Fase 1

---

## 🎯 Obiettivo del Progetto

Implementare un **cruscotto real-time** dove il titolare dell'azienda può monitorare istantaneamente le presenze dei dipendenti. Il sistema mostra:

- **Dipendenti presenti** → Card verdi 🟢
- **Dipendenti assenti** → Card rosse 🔴
- **Organizzazione per**: Sede/Cantiere e Dipartimento
- **Mappa geografica**: Visualizza le sedi con presenze
- **Timeline attività**: Feed in tempo reale dei clock-in/out
- **Alert automatici**: Ritardi, assenze anomale
- **Statistiche live**: % presenza, trend giornaliero
- **Export**: Snapshot corrente in PDF/CSV

---

## 📊 Analisi Sistema Esistente

### ✅ Cosa Esiste Già

**Backend (.NET 9 + MySQL)**
- ✅ Sistema badge completo (QR, NFC, Virtual)
- ✅ TimeEntry API con auto-detect Entry/Exit
- ✅ Statistics endpoints: `/statistics/present`, `/statistics/absent`
- ✅ Sites con GPS (Latitude, Longitude)
- ✅ Departments e UserSites mapping
- ✅ WorkSchedules (orari previsti per calcolo ritardi)
- ✅ 78 API endpoints funzionanti
- ✅ Database con 20 tabelle

**Frontend (React 18 + Vite)**
- ✅ Manager Dashboard (mostra presenze ma senza auto-refresh)
- ✅ Sites components (Sprint 3)
- ✅ HR Module completo (Sprint 1-6)
- ✅ Refactored infrastructure (hooks, utils, constants)
- ✅ StatusBadge, useApiData, useNotification

### ❌ Cosa Manca

- ❌ Real-time communication (SignalR/WebSockets)
- ❌ Dashboard dedicata con auto-refresh
- ❌ Vista per sede/cantiere
- ❌ Mappa interattiva
- ❌ Timeline attività real-time
- ❌ Alert automatici ritardi
- ❌ Export funzionalità

---

## 🏗️ Architettura: Sviluppo Incrementale in 4 Fasi

### **FASE 1: MVP con Polling** ⭐ PRIORITÀ MASSIMA
**Tempo:** 4-6 ore
**Obiettivo:** Dashboard funzionante con auto-refresh

**Approccio:** Polling ogni 10 secondi

**Vantaggi:**
- Veloce da implementare
- Nessuna modifica backend complessa
- Subito funzionante
- Testing facile

**Deliverables:**
- ✅ Dashboard con auto-refresh (10s)
- ✅ Vista riepilogativa (card per dipartimento/sede)
- ✅ Vista dettaglio (card per ogni dipendente)
- ✅ Card colorate (verde/rosso)
- ✅ Statistiche real-time
- ✅ Timeline attività
- ✅ Filtri completi

---

### **FASE 2: Features Avanzate**
**Tempo:** 4-5 ore
**Obiettivo:** Alert, Mappa, Export

**Features:**
1. **Alert System**
   - Endpoint backend per calcolo ritardi
   - Notifiche visive
   - Pattern anomali

2. **Mappa Interattiva**
   - Google Maps integration
   - Marker per sedi
   - Popup con dipendenti presenti
   - Richiede API key

3. **Export**
   - CSV: Lista presenze
   - PDF: Snapshot visuale
   - Print view ottimizzato

**Dipendenze NPM:**
```bash
npm install @react-google-maps/api
npm install jspdf html2canvas
npm install react-csv
```

---

### **FASE 3: SignalR Real-time**
**Tempo:** 4-5 ore
**Obiettivo:** Aggiornamenti istantanei

**Backend:**
- Installare `Microsoft.AspNetCore.SignalR`
- Creare `AttendanceHub.cs`
- Modificare `TimeEntryService` per broadcast
- Update `Program.cs` con SignalR config
- CORS per WebSocket

**Frontend:**
- Installare `@microsoft/signalr`
- Creare `useAttendanceHub.js` hook
- Rimuovere polling
- Aggiungere event listeners
- Animazioni su cambio status

**Vantaggi:**
- Aggiornamenti istantanei (<1s)
- Scalabile per 100+ utenti
- Professionale

---

### **FASE 4: Ottimizzazioni & Polish**
**Tempo:** 2-3 ore

- Performance: React.memo, useMemo, virtual scrolling
- Mobile responsive
- Testing completo
- Error boundaries
- Accessibility
- Dark mode (opzionale)

---

## 📋 FASE 1 - Implementazione Dettagliata

### Backend (.NET) - Minimo

**File:** `BadgeSystem.API/Controllers/StatisticsController.cs`

**Nuovo Endpoint:**
```csharp
[HttpGet("live-dashboard")]
public async Task<IActionResult> GetLiveDashboard([FromQuery] int? departmentId = null, [FromQuery] int? siteId = null)
{
    var today = DateTime.Today;

    // Get all users
    var users = await _context.Users
        .Include(u => u.Department)
        .Include(u => u.UserSites).ThenInclude(us => us.Site)
        .Where(u => u.IsActive)
        .Where(u => !departmentId.HasValue || u.DepartmentId == departmentId)
        .ToListAsync();

    // Get today's work sessions
    var sessions = await _context.WorkSessions
        .Where(ws => ws.Date == today)
        .ToListAsync();

    // Calculate who's present
    var presentUserIds = sessions.Where(s => s.IsOpen).Select(s => s.UserId).ToHashSet();

    var result = new
    {
        TotalEmployees = users.Count,
        PresentCount = presentUserIds.Count,
        AbsentCount = users.Count - presentUserIds.Count,
        PresentEmployees = users.Where(u => presentUserIds.Contains(u.Id)).Select(MapUser),
        AbsentEmployees = users.Where(u => !presentUserIds.Contains(u.Id)).Select(MapUser),
        LastUpdate = DateTime.UtcNow
    };

    return Ok(result);
}
```

---

### Frontend (React) - Principale

#### 1. Struttura Cartelle

```
badge-system-frontend/src/
├── components/
│   └── Attendance/
│       ├── LiveAttendanceDashboard.jsx
│       ├── LiveAttendanceDashboard.css
│       ├── AttendanceSummaryView.jsx
│       ├── DepartmentDetailView.jsx
│       ├── EmployeeCard.jsx
│       ├── AttendanceFilters.jsx
│       ├── AttendanceStats.jsx
│       ├── ActivityTimeline.jsx
│       └── index.js
├── hooks/
│   └── usePolling.js
└── services/
    └── attendanceService.js
```

---

#### 2. Hook: usePolling.js

```javascript
import { useState, useEffect, useRef } from 'react';

/**
 * Custom hook for automatic polling
 * @param {Function} callback - Function to call on each interval
 * @param {number} interval - Polling interval in ms (default: 10000)
 * @param {boolean} enabled - Enable/disable polling (default: true)
 */
export const usePolling = (callback, interval = 10000, enabled = true) => {
  const [isPolling, setIsPolling] = useState(enabled);
  const savedCallback = useRef();

  useEffect(() => {
    savedCallback.current = callback;
  }, [callback]);

  useEffect(() => {
    if (!isPolling) return;

    const tick = () => {
      if (savedCallback.current) {
        savedCallback.current();
      }
    };

    // Initial call
    tick();

    // Setup interval
    const id = setInterval(tick, interval);

    return () => clearInterval(id);
  }, [interval, isPolling]);

  return {
    isPolling,
    startPolling: () => setIsPolling(true),
    stopPolling: () => setIsPolling(false),
    togglePolling: () => setIsPolling(prev => !prev)
  };
};
```

---

#### 3. Service: attendanceService.js

```javascript
import axios from 'axios';

const API_URL = 'http://localhost:5000/api';

export const attendanceService = {
  // Get live dashboard data
  getLiveDashboard: async (departmentId = null, siteId = null) => {
    const params = new URLSearchParams();
    if (departmentId) params.append('departmentId', departmentId);
    if (siteId) params.append('siteId', siteId);

    const response = await axios.get(`${API_URL}/statistics/live-dashboard?${params}`);
    return response.data;
  },

  // Get recent activity (last N time entries)
  getRecentActivity: async (limit = 20) => {
    const response = await axios.get(`${API_URL}/timeentries/recent?limit=${limit}`);
    return response.data;
  },

  // Get present employees
  getPresentEmployees: async () => {
    const response = await axios.get(`${API_URL}/statistics/present`);
    return response.data;
  },

  // Get absent employees
  getAbsentEmployees: async () => {
    const response = await axios.get(`${API_URL}/statistics/absent`);
    return response.data;
  }
};
```

---

#### 4. Componente Principale: LiveAttendanceDashboard.jsx

```javascript
import React, { useState, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { useApiData } from '../../../hooks';
import { usePolling } from '../../../hooks/usePolling';
import { attendanceService } from '../../../services/attendanceService';
import AttendanceSummaryView from './AttendanceSummaryView';
import DepartmentDetailView from './DepartmentDetailView';
import AttendanceFilters from './AttendanceFilters';
import AttendanceStats from './AttendanceStats';
import ActivityTimeline from './ActivityTimeline';
import './LiveAttendanceDashboard.css';

function LiveAttendanceDashboard() {
  const navigate = useNavigate();

  // State
  const [viewMode, setViewMode] = useState('summary'); // 'summary', 'detail', 'map'
  const [filters, setFilters] = useState({
    departmentId: null,
    siteId: null,
    date: new Date().toISOString().split('T')[0]
  });
  const [selectedDepartment, setSelectedDepartment] = useState(null);
  const [lastUpdate, setLastUpdate] = useState(new Date());

  // Load data with polling
  const { data: dashboardData, loading, error, refetch } = useApiData(
    () => attendanceService.getLiveDashboard(filters.departmentId, filters.siteId),
    [filters.departmentId, filters.siteId],
    { errorMessage: 'Errore nel caricamento dashboard' }
  );

  // Auto-refresh every 10 seconds
  const { isPolling, togglePolling } = usePolling(async () => {
    await refetch();
    setLastUpdate(new Date());
  }, 10000);

  // Handle filter change
  const handleFilterChange = (newFilters) => {
    setFilters(prev => ({ ...prev, ...newFilters }));
  };

  // Handle department click
  const handleDepartmentClick = (dept) => {
    setSelectedDepartment(dept);
    setViewMode('detail');
  };

  // Manual refresh
  const handleManualRefresh = async () => {
    await refetch();
    setLastUpdate(new Date());
  };

  if (loading && !dashboardData) {
    return (
      <div className="live-attendance-dashboard">
        <div className="loading">Caricamento dashboard...</div>
      </div>
    );
  }

  return (
    <div className="live-attendance-dashboard">
      {/* Header */}
      <div className="dashboard-header">
        <div className="header-content">
          <h1>
            {isPolling && <span className="live-indicator">🔴 LIVE</span>}
            Cruscotto Presenze
          </h1>
          <p className="last-update">
            Ultimo aggiornamento: {lastUpdate.toLocaleTimeString('it-IT')}
          </p>
        </div>

        <div className="header-actions">
          <button
            className={`btn-polling ${isPolling ? 'active' : ''}`}
            onClick={togglePolling}
            title={isPolling ? 'Pausa auto-refresh' : 'Riprendi auto-refresh'}
          >
            {isPolling ? '⏸️' : '▶️'}
          </button>

          <button
            className="btn-refresh"
            onClick={handleManualRefresh}
            title="Aggiorna ora"
          >
            🔄
          </button>

          <button
            className="btn-back"
            onClick={() => navigate('/hr')}
          >
            ← Indietro
          </button>
        </div>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Filters */}
      <AttendanceFilters
        filters={filters}
        viewMode={viewMode}
        onFilterChange={handleFilterChange}
        onViewModeChange={setViewMode}
      />

      {/* Statistics */}
      <AttendanceStats data={dashboardData} />

      {/* Main Content */}
      <div className="dashboard-content">
        <div className="main-view">
          {viewMode === 'summary' && (
            <AttendanceSummaryView
              data={dashboardData}
              onDepartmentClick={handleDepartmentClick}
            />
          )}

          {viewMode === 'detail' && (
            <DepartmentDetailView
              department={selectedDepartment}
              employees={dashboardData?.presentEmployees || []}
              absentEmployees={dashboardData?.absentEmployees || []}
              onBack={() => setViewMode('summary')}
            />
          )}

          {viewMode === 'map' && (
            <div className="map-placeholder">
              <p>🗺️ Mappa - Coming in Phase 2</p>
            </div>
          )}
        </div>

        {/* Timeline Sidebar */}
        <div className="timeline-sidebar">
          <ActivityTimeline />
        </div>
      </div>
    </div>
  );
}

export default LiveAttendanceDashboard;
```

---

#### 5. Vista Riepilogativa: AttendanceSummaryView.jsx

```javascript
import React, { useMemo } from 'react';

function AttendanceSummaryView({ data, onDepartmentClick }) {
  // Group employees by department
  const departmentGroups = useMemo(() => {
    if (!data) return [];

    const allEmployees = [
      ...(data.presentEmployees || []),
      ...(data.absentEmployees || [])
    ];

    const groups = {};
    allEmployees.forEach(emp => {
      const deptName = emp.departmentName || 'Non Assegnato';
      if (!groups[deptName]) {
        groups[deptName] = {
          name: deptName,
          total: 0,
          present: 0,
          absent: 0
        };
      }
      groups[deptName].total++;
      if (emp.isPresent) {
        groups[deptName].present++;
      } else {
        groups[deptName].absent++;
      }
    });

    return Object.values(groups);
  }, [data]);

  return (
    <div className="attendance-summary-view">
      <h2>Riepilogo per Dipartimento</h2>

      <div className="department-cards-grid">
        {departmentGroups.map(dept => (
          <div
            key={dept.name}
            className="department-card"
            onClick={() => onDepartmentClick(dept)}
          >
            <div className="card-header">
              <h3>{dept.name}</h3>
              <span className="card-badge">
                {dept.present}/{dept.total}
              </span>
            </div>

            <div className="card-body">
              <div className="presence-bar">
                <div
                  className="presence-fill"
                  style={{
                    width: `${(dept.present / dept.total) * 100}%`,
                    backgroundColor: dept.present === dept.total ? '#10b981' : '#f59e0b'
                  }}
                />
              </div>

              <div className="card-stats">
                <div className="stat present">
                  <span className="stat-icon">🟢</span>
                  <span className="stat-value">{dept.present}</span>
                  <span className="stat-label">Presenti</span>
                </div>

                <div className="stat absent">
                  <span className="stat-icon">🔴</span>
                  <span className="stat-value">{dept.absent}</span>
                  <span className="stat-label">Assenti</span>
                </div>

                <div className="stat percentage">
                  <span className="stat-value">
                    {((dept.present / dept.total) * 100).toFixed(0)}%
                  </span>
                  <span className="stat-label">Presenza</span>
                </div>
              </div>
            </div>

            <div className="card-footer">
              <span>Clicca per dettagli →</span>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

export default AttendanceSummaryView;
```

---

#### 6. Card Dipendente: EmployeeCard.jsx

```javascript
import React from 'react';

function EmployeeCard({ employee, isPresent }) {
  return (
    <div className={`employee-card ${isPresent ? 'present' : 'absent'}`}>
      <div className="employee-avatar">
        {employee.firstName?.charAt(0)}{employee.lastName?.charAt(0)}
      </div>

      <div className="employee-info">
        <div className="employee-name">
          {employee.firstName} {employee.lastName}
        </div>
        <div className="employee-details">
          <span className="employee-role">{employee.role || 'Employee'}</span>
          {employee.departmentName && (
            <span className="employee-department">{employee.departmentName}</span>
          )}
        </div>
      </div>

      <div className="employee-status">
        <span className={`status-indicator ${isPresent ? 'present' : 'absent'}`}>
          {isPresent ? '🟢' : '🔴'}
        </span>
        <span className="status-label">
          {isPresent ? 'Presente' : 'Assente'}
        </span>
        {isPresent && employee.entryTime && (
          <span className="entry-time">
            {new Date(employee.entryTime).toLocaleTimeString('it-IT', {
              hour: '2-digit',
              minute: '2-digit'
            })}
          </span>
        )}
      </div>
    </div>
  );
}

export default EmployeeCard;
```

---

## 🎨 Design & Styling

### Colori

```css
:root {
  /* Status Colors */
  --color-present: #10b981;  /* Green */
  --color-absent: #ef4444;   /* Red */
  --color-late: #f59e0b;     /* Amber */
  --color-neutral: #6b7280; /* Gray */

  /* UI Colors */
  --color-primary: #4f46e5;
  --color-bg: #f9fafb;
  --color-card: #ffffff;
  --color-border: #e5e7eb;

  /* Shadows */
  --shadow-sm: 0 1px 2px rgba(0, 0, 0, 0.05);
  --shadow-md: 0 4px 6px rgba(0, 0, 0, 0.1);
  --shadow-lg: 0 10px 15px rgba(0, 0, 0, 0.1);
}
```

### Layout

- **Header:** Fixed top, 80px height
- **Filters:** 120px height
- **Stats:** 4 card grid, 150px height
- **Main Content:** Flex 1, scroll
- **Timeline:** 400px width sidebar

### Responsive Breakpoints

- Desktop: > 1280px
- Tablet: 768px - 1279px
- Mobile: < 768px

---

## 📦 Dipendenze NPM

### Fase 1 (MVP)
Nessuna nuova dipendenza - usa solo esistenti

### Fase 2 (Advanced)
```bash
npm install @react-google-maps/api
npm install jspdf html2canvas
npm install react-csv
```

### Fase 3 (SignalR)
```bash
npm install @microsoft/signalr
```

---

## 🧪 Testing Plan

### Test Manuali
1. ✅ Dashboard carica correttamente
2. ✅ Polling funziona (ogni 10s)
3. ✅ Filtri applicano correttamente
4. ✅ Vista riepilogo mostra tutti i dipartimenti
5. ✅ Click su card dipartimento → vista dettaglio
6. ✅ Card dipendenti colorate correttamente
7. ✅ Timeline mostra attività recenti
8. ✅ Statistiche calcolate correttamente
9. ✅ Manual refresh funziona
10. ✅ Pause/resume polling funziona

### Test Performance
- 10 dipendenti: < 100ms render
- 50 dipendenti: < 300ms render
- 100 dipendenti: < 500ms render

### Test Browser
- Chrome 90+
- Firefox 88+
- Safari 14+
- Edge 90+

---

## 📈 Stima Tempi & Effort

### Fase 1: MVP con Polling
| Task | Tempo |
|------|-------|
| Backend endpoint | 30 min |
| usePolling hook | 20 min |
| attendanceService | 20 min |
| LiveAttendanceDashboard | 60 min |
| AttendanceSummaryView | 45 min |
| DepartmentDetailView | 45 min |
| EmployeeCard | 30 min |
| AttendanceFilters | 30 min |
| AttendanceStats | 30 min |
| ActivityTimeline | 45 min |
| CSS Styling | 60 min |
| Routing & Navigation | 15 min |
| Testing | 30 min |
| **TOTALE** | **~6 ore** |

### Fase 2: Advanced Features
| Task | Tempo |
|------|-------|
| Alert System | 2 ore |
| Google Maps | 2 ore |
| Export PDF/CSV | 1 ora |
| **TOTALE** | **~5 ore** |

### Fase 3: SignalR
| Task | Tempo |
|------|-------|
| Backend SignalR Hub | 2 ore |
| Frontend integration | 2 ore |
| Testing real-time | 1 ora |
| **TOTALE** | **~5 ore** |

### Fase 4: Polish
| Task | Tempo |
|------|-------|
| Performance optimization | 1 ora |
| Mobile responsive | 1 ora |
| Testing completo | 1 ora |
| **TOTALE** | **~3 ore** |

---

## 🚀 Deployment Checklist

### Backend
- [ ] Endpoint `/api/statistics/live-dashboard` testato
- [ ] Swagger documentation aggiornata
- [ ] Database performance verificata
- [ ] CORS configurato per frontend

### Frontend
- [ ] Build passa senza errori
- [ ] Route `/attendance/live` accessibile
- [ ] Permissions corrette (Admin/Manager only)
- [ ] Polling configurato (10s default)
- [ ] CSS responsive testato

### Production
- [ ] Environment variables configurate
- [ ] Google Maps API key (Fase 2)
- [ ] SignalR CORS (Fase 3)
- [ ] Load testing completato
- [ ] Documentation aggiornata

---

## 🔧 Troubleshooting

### Problema: Polling non funziona
**Soluzione:** Verificare usePolling hook, console errors, network tab

### Problema: Dati non si aggiornano
**Soluzione:** Verificare refetch(), check API response

### Problema: Card non colorate
**Soluzione:** Verificare CSS classes, isPresent flag

### Problema: Performance lenta
**Soluzione:** Aggiungere useMemo, verificare filtri, check bundle size

---

## 📚 Riferimenti

### Documentazione Sistema
- `REFACTORING_SUMMARY.md` - Infrastruttura refactoring
- `PROJECT_STATUS_COMPLETE.md` - Status progetto completo
- `REFACTORING_BEFORE_AFTER.md` - Esempi refactoring

### API Endpoints
- `GET /api/statistics/present` - Dipendenti presenti
- `GET /api/statistics/absent` - Dipendenti assenti
- `GET /api/statistics/dashboard` - Stats generali
- `GET /api/statistics/live-dashboard` - ⭐ NUOVO (Fase 1)

### Componenti Esistenti Riusabili
- `useApiData` hook
- `useNotification` hook
- `StatusBadge` component
- Formatters utils
- Constants (COLORS, STATUS)

---

## ✅ Checklist Implementazione Fase 1

### Backend
- [ ] Creare endpoint `GET /api/statistics/live-dashboard`
- [ ] Testare con Swagger
- [ ] Verificare performance query

### Frontend Structure
- [ ] Creare folder `src/components/Attendance/`
- [ ] Creare `usePolling.js` hook
- [ ] Creare `attendanceService.js`

### Componenti
- [ ] `LiveAttendanceDashboard.jsx` + CSS
- [ ] `AttendanceSummaryView.jsx`
- [ ] `DepartmentDetailView.jsx`
- [ ] `EmployeeCard.jsx`
- [ ] `AttendanceFilters.jsx`
- [ ] `AttendanceStats.jsx`
- [ ] `ActivityTimeline.jsx`
- [ ] `index.js` exports

### Routing
- [ ] Aggiungere route in `App.jsx`
- [ ] Aggiungere link in `Navbar.jsx`
- [ ] Protezione Admin/Manager

### Testing
- [ ] Build frontend
- [ ] Test funzionalità base
- [ ] Test polling
- [ ] Test filtri
- [ ] Test responsive

---

## 🎯 Success Criteria Fase 1

### Funzionalità
✅ Dashboard carica e mostra dati
✅ Auto-refresh ogni 10 secondi
✅ Vista riepilogativa con card dipartimenti
✅ Vista dettaglio con card dipendenti
✅ Card colorate (verde/rosso)
✅ Statistiche calcolate correttamente
✅ Timeline mostra attività
✅ Filtri funzionano
✅ Pause/resume polling

### Performance
✅ Render < 500ms (100 dipendenti)
✅ Polling non blocca UI
✅ No memory leaks

### UX
✅ Loading states chiari
✅ Error handling
✅ Responsive design
✅ Animazioni smooth

---

**Prossimi Step:** Iniziare implementazione Fase 1 🚀

**Note:** Questo file verrà aggiornato man mano che procediamo con l'implementazione.
