# Frontend HR Module - Piano Implementazione

## Obiettivo
Implementare interfacce React per tutte le funzionalità del Modulo HR Backend (v1.1)

---

## Struttura Cartelle Proposta

```
badge-system-frontend/src/
├── components/
│   └── hr/                          # 🆕 Nuova sezione HR
│       ├── HRDashboard.jsx          # Dashboard principale HR
│       ├── HRSettings.jsx           # Configurazione HR Module
│       ├── WorkSchedules/
│       │   ├── WorkScheduleList.jsx
│       │   ├── WorkScheduleForm.jsx
│       │   ├── WorkScheduleDetail.jsx
│       │   └── ScheduleCalendar.jsx  # Vista calendario settimanale
│       ├── Sites/
│       │   ├── SitesList.jsx
│       │   ├── SiteForm.jsx
│       │   ├── SiteDetail.jsx
│       │   └── SiteMap.jsx           # Mappa con GPS
│       ├── Groups/
│       │   ├── GroupsList.jsx
│       │   ├── GroupForm.jsx
│       │   ├── GroupDetail.jsx
│       │   └── GroupMembers.jsx
│       ├── Vehicles/
│       │   ├── VehiclesList.jsx
│       │   ├── VehicleForm.jsx
│       │   ├── VehicleDetail.jsx
│       │   ├── VehicleAssignment.jsx
│       │   └── MaintenanceCalendar.jsx
│       ├── Overtime/
│       │   ├── OvertimeDashboard.jsx
│       │   ├── OvertimeList.jsx
│       │   ├── OvertimeApproval.jsx
│       │   └── OvertimeSummary.jsx
│       └── Workload/
│           ├── WorkloadDashboard.jsx
│           ├── AlertsList.jsx
│           ├── WorkloadAnalysis.jsx
│           └── WorkloadCharts.jsx
│
├── services/
│   └── hrApi.js                     # 🆕 API client per HR endpoints
│
└── App.jsx                          # Update routing
```

---

## Componenti da Creare (26 nuovi componenti)

### 1. HR Dashboard & Settings (3 componenti)
- ✅ `HRDashboard.jsx` - Landing page HR con overview
- ✅ `HRSettings.jsx` - Form configurazione modulo HR
- ✅ `HRStats.jsx` - Widget statistiche HR

### 2. Work Schedules (4 componenti)
- ✅ `WorkScheduleList.jsx` - Lista orari con filtri
- ✅ `WorkScheduleForm.jsx` - Form creazione/modifica
- ✅ `WorkScheduleDetail.jsx` - Dettaglio orario
- ✅ `ScheduleCalendar.jsx` - Vista calendario settimanale

### 3. Sites (4 componenti)
- ✅ `SitesList.jsx` - Lista sedi con ricerca
- ✅ `SiteForm.jsx` - Form creazione/modifica sede
- ✅ `SiteDetail.jsx` - Dettaglio sede con dipendenti
- ✅ `SiteMap.jsx` - Mappa con marker GPS

### 4. Employee Groups (4 componenti)
- ✅ `GroupsList.jsx` - Lista gruppi
- ✅ `GroupForm.jsx` - Form creazione/modifica gruppo
- ✅ `GroupDetail.jsx` - Dettaglio gruppo
- ✅ `GroupMembers.jsx` - Gestione membri e ruoli

### 5. Vehicles (5 componenti)
- ✅ `VehiclesList.jsx` - Lista veicoli con stati
- ✅ `VehicleForm.jsx` - Form creazione/modifica
- ✅ `VehicleDetail.jsx` - Dettaglio veicolo
- ✅ `VehicleAssignment.jsx` - Form assegnazione/restituzione
- ✅ `MaintenanceCalendar.jsx` - Calendario manutenzioni

### 6. Overtime (4 componenti)
- ✅ `OvertimeDashboard.jsx` - Dashboard straordinari
- ✅ `OvertimeList.jsx` - Lista con filtri
- ✅ `OvertimeApproval.jsx` - Approvazione batch
- ✅ `OvertimeSummary.jsx` - Report riepilogo

### 7. Workload Analysis (4 componenti)
- ✅ `WorkloadDashboard.jsx` - Dashboard carichi lavoro
- ✅ `AlertsList.jsx` - Lista alert con severity
- ✅ `WorkloadAnalysis.jsx` - Form analisi manuale
- ✅ `WorkloadCharts.jsx` - Grafici Recharts

---

## API Service Layer

### hrApi.js - Metodi da Implementare (53 endpoints)

```javascript
// HR Settings (3)
getHRSettings()
updateHRSettings(data)
toggleHRModule()

// Work Schedules (11)
getAllSchedules()
getScheduleById(id)
getSchedulesByUser(userId)
getActiveSchedule(userId)
createSchedule(data)
updateSchedule(id, data)
deleteSchedule(id)
activateSchedule(id)
deactivateSchedule(id)
getScheduleHistory(id)
getUserScheduleHistory(userId)

// Sites (7)
getAllSites()
getSiteById(id)
createSite(data)
updateSite(id, data)
deleteSite(id)
assignUsersToSite(siteId, userIds)
removeUsersFromSite(siteId, userIds)

// Employee Groups (8)
getAllGroups()
getGroupById(id)
createGroup(data)
updateGroup(id, data)
deleteGroup(id)
addGroupMembers(groupId, members)
removeGroupMembers(groupId, userIds)
updateMemberRole(groupId, userId, role)

// Vehicles (12)
getAllVehicles(includeInactive)
getAvailableVehicles()
getVehicleById(id)
createVehicle(data)
updateVehicle(id, data)
deleteVehicle(id)
getVehicleHistory(id)
assignVehicle(id, data)
returnVehicle(id, data)
setVehicleMaintenance(id, dates)
getUserVehicleHistory(userId)

// Overtime (7)
calculateOvertime(userId, date)
calculateBatchOvertime(data)
getUserOvertime(userId, filters)
getDepartmentOvertime(deptId, filters)
getPendingApprovals(deptId)
approveOvertime(recordIds, notes)
getOvertimeSummary(startDate, endDate, deptId)

// Workload (5)
getAllAlerts(includeAcknowledged)
getUserAlerts(userId, includeAcknowledged)
acknowledgeAlerts(alertIds)
analyzeWorkload(data)
getWorkloadDashboard(deptId)
```

---

## Routing (App.jsx)

Aggiungi route protette per Admin/Manager:

```javascript
// HR Module Routes (Admin/Manager only)
<Route path="/hr" element={<ProtectedRoute allowedRoles={['Admin', 'Manager']} />}>
  <Route index element={<HRDashboard />} />
  <Route path="settings" element={<HRSettings />} />

  <Route path="schedules" element={<WorkScheduleList />} />
  <Route path="schedules/new" element={<WorkScheduleForm />} />
  <Route path="schedules/:id" element={<WorkScheduleDetail />} />
  <Route path="schedules/:id/edit" element={<WorkScheduleForm />} />

  <Route path="sites" element={<SitesList />} />
  <Route path="sites/new" element={<SiteForm />} />
  <Route path="sites/:id" element={<SiteDetail />} />

  <Route path="groups" element={<GroupsList />} />
  <Route path="groups/new" element={<GroupForm />} />
  <Route path="groups/:id" element={<GroupDetail />} />

  <Route path="vehicles" element={<VehiclesList />} />
  <Route path="vehicles/new" element={<VehicleForm />} />
  <Route path="vehicles/:id" element={<VehicleDetail />} />

  <Route path="overtime" element={<OvertimeDashboard />} />
  <Route path="workload" element={<WorkloadDashboard />} />
</Route>
```

---

## Navigation Menu

Aggiungi sezione HR al menu principale (per Admin/Manager):

```javascript
{user.role === 'Admin' || user.role === 'Manager' ? (
  <div className="hr-section">
    <h3>HR Module</h3>
    <Link to="/hr">Dashboard HR</Link>
    <Link to="/hr/schedules">Orari Lavoro</Link>
    <Link to="/hr/sites">Sedi</Link>
    <Link to="/hr/groups">Gruppi</Link>
    <Link to="/hr/vehicles">Veicoli</Link>
    <Link to="/hr/overtime">Straordinari</Link>
    <Link to="/hr/workload">Carichi Lavoro</Link>
    {user.role === 'Admin' && (
      <Link to="/hr/settings">Impostazioni HR</Link>
    )}
  </div>
) : null}
```

---

## Ordine Implementazione Consigliato

### Sprint 1 - Foundation (Priorità Alta)
1. ✅ **hrApi.js** - Service layer completo
2. ✅ **HRSettings.jsx** - Abilitazione modulo
3. ✅ **HRDashboard.jsx** - Landing page
4. ✅ **Navigation menu** - Aggiunta link HR
5. ✅ **Routing** - Setup route protette

### Sprint 2 - Work Schedules (Priorità Alta)
6. ✅ **WorkScheduleList.jsx** - Lista base
7. ✅ **WorkScheduleForm.jsx** - CRUD form
8. ✅ **ScheduleCalendar.jsx** - Vista settimanale
9. ✅ **WorkScheduleDetail.jsx** - Dettaglio

### Sprint 3 - Sites & Groups (Priorità Media)
10. ✅ **SitesList.jsx + SiteForm.jsx**
11. ✅ **SiteDetail.jsx + SiteMap.jsx**
12. ✅ **GroupsList.jsx + GroupForm.jsx**
13. ✅ **GroupDetail.jsx + GroupMembers.jsx**

### Sprint 4 - Vehicles (Priorità Media)
14. ✅ **VehiclesList.jsx + VehicleForm.jsx**
15. ✅ **VehicleDetail.jsx**
16. ✅ **VehicleAssignment.jsx**
17. ✅ **MaintenanceCalendar.jsx**

### Sprint 5 - Overtime (Priorità Alta)
18. ✅ **OvertimeDashboard.jsx**
19. ✅ **OvertimeList.jsx**
20. ✅ **OvertimeApproval.jsx**
21. ✅ **OvertimeSummary.jsx**

### Sprint 6 - Workload (Priorità Alta)
22. ✅ **WorkloadDashboard.jsx**
23. ✅ **AlertsList.jsx**
24. ✅ **WorkloadAnalysis.jsx**
25. ✅ **WorkloadCharts.jsx**

### Sprint 7 - Polish & Testing
26. ✅ Testing completo
27. ✅ Responsive design
28. ✅ Error handling
29. ✅ Loading states
30. ✅ Documentation

---

## Librerie Aggiuntive Necessarie

```bash
npm install --save date-fns          # Date formatting
npm install --save react-datepicker  # Date picker
npm install --save leaflet           # Maps (per SiteMap)
npm install --save react-leaflet     # React wrapper for Leaflet
```

Già installate:
- ✅ React Router
- ✅ Axios
- ✅ Recharts

---

## Mock Mode (Opzionale)

Per sviluppare senza backend attivo, posso creare:

```javascript
// services/hrApiMock.js
// Simulazione risposte API con dati fake
```

---

## Stima Tempo Implementazione

| Sprint | Componenti | Tempo Stimato |
|--------|-----------|---------------|
| Sprint 1 | Foundation (5) | 2-3 ore |
| Sprint 2 | Schedules (4) | 3-4 ore |
| Sprint 3 | Sites & Groups (6) | 4-5 ore |
| Sprint 4 | Vehicles (4) | 3-4 ore |
| Sprint 5 | Overtime (4) | 3-4 ore |
| Sprint 6 | Workload (4) | 3-4 ore |
| Sprint 7 | Polish & Testing | 2-3 ore |
| **TOTALE** | **31 task** | **20-27 ore** |

---

## Next Step Immediato

Iniziamo con **Sprint 1 - Foundation**:

1. Creare `services/hrApi.js` con tutti i 53 metodi
2. Creare `components/hr/HRDashboard.jsx`
3. Creare `components/hr/HRSettings.jsx`
4. Aggiornare routing in `App.jsx`
5. Aggiungere menu HR nella navigation

Procedo? 🚀
