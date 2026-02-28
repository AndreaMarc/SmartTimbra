# SmartTimbra - HR Module Design Document

## Indice
1. [Overview](#overview)
2. [Obiettivi](#obiettivi)
3. [Database Schema](#database-schema)
4. [Backend API](#backend-api)
5. [Frontend UI](#frontend-ui)
6. [Business Logic](#business-logic)
7. [Fasi di Implementazione](#fasi-di-implementazione)

---

## Overview

Il modulo HR estende SmartTimbra con funzionalità avanzate di gestione risorse umane:
- Definizione orari di lavoro per dipendente
- Organizzazione in gruppi
- Gestione sedi aziendali
- Gestione parco mezzi
- Calcolo automatico straordinari e sovraccarichi
- Sistema richieste (ferie, permessi, mezzi) - Fase 2

**Caratteristica Chiave:** Modulo attivabile/disattivabile dalle impostazioni sistema.

---

## Obiettivi

### Fase 1 - Core HR Module
1. ✅ Definire orari di lavoro standard per dipendente
2. ✅ Creare e gestire gruppi di dipendenti
3. ✅ Censire sedi aziendali
4. ✅ Gestire parco mezzi aziendale
5. ✅ Calcolare automaticamente straordinari
6. ✅ Identificare sovraccarichi di lavoro
7. ✅ Dashboard HR per Admin

### Fase 2 - Workflow Richieste (Futuro)
- Sistema richieste ferie con approvazione
- Sistema richieste permessi con approvazione
- Sistema prenotazione mezzi
- Calendario assenze
- Notifiche email/push

---

## Database Schema

### Nuove Entità

#### 1. HRSettings
Impostazioni globali modulo HR.

```sql
CREATE TABLE hr_settings (
    id INT PRIMARY KEY AUTO_INCREMENT,
    is_enabled BOOLEAN DEFAULT FALSE,
    overtime_threshold_minutes INT DEFAULT 0, -- Soglia minuti per considerare straordinario
    weekly_work_hours INT DEFAULT 40, -- Ore settimanali standard
    daily_work_hours INT DEFAULT 8, -- Ore giornaliere standard
    break_minutes INT DEFAULT 60, -- Pausa pranzo standard
    overtime_calculation_mode VARCHAR(20) DEFAULT 'daily', -- 'daily' o 'weekly'
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
```

**Note:**
- Solo un record nella tabella (singleton)
- `is_enabled` controlla attivazione modulo
- `overtime_threshold_minutes`: minuti oltre orario per considerare straordinario (es: 30 minuti = ignorati piccoli sforamenti)
- `overtime_calculation_mode`: calcolo giornaliero o settimanale

---

#### 2. WorkSchedule
Orario di lavoro per dipendente.

```sql
CREATE TABLE work_schedules (
    id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT NOT NULL,
    name VARCHAR(100) NOT NULL, -- Es: "Orario Standard", "Part-Time Mattino"
    is_active BOOLEAN DEFAULT TRUE,
    weekly_hours DECIMAL(5,2) DEFAULT 40.00,
    effective_from DATE NOT NULL,
    effective_to DATE NULL, -- NULL = valido a tempo indeterminato

    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    INDEX idx_user_active (user_id, is_active),
    INDEX idx_effective_dates (effective_from, effective_to)
);
```

**Note:**
- Un dipendente può avere più schedule (storico)
- `is_active` = TRUE per schedule corrente
- `effective_from/to` per gestire cambi orario nel tempo

---

#### 3. WorkScheduleRule
Regole dettagliate per ogni giorno della settimana.

```sql
CREATE TABLE work_schedule_rules (
    id INT PRIMARY KEY AUTO_INCREMENT,
    work_schedule_id INT NOT NULL,
    day_of_week INT NOT NULL, -- 1=Lunedì, 7=Domenica
    start_time TIME NOT NULL,
    end_time TIME NOT NULL,
    break_start TIME NULL,
    break_end TIME NULL,
    expected_hours DECIMAL(4,2) NOT NULL, -- Ore previste per questo giorno
    is_working_day BOOLEAN DEFAULT TRUE,

    FOREIGN KEY (work_schedule_id) REFERENCES work_schedules(id) ON DELETE CASCADE,
    UNIQUE KEY unique_schedule_day (work_schedule_id, day_of_week),
    INDEX idx_schedule (work_schedule_id)
);
```

**Esempio:**
- Lunedì: 09:00-18:00, pausa 13:00-14:00 = 8 ore
- Venerdì: 09:00-13:00 = 4 ore (part-time venerdì)
- Sabato/Domenica: is_working_day = FALSE

---

#### 4. Site (Sedi Aziendali)
Sedi fisiche dell'azienda.

```sql
CREATE TABLE sites (
    id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL UNIQUE,
    code VARCHAR(20) UNIQUE, -- Codice breve (es: "HQ", "MIL01")
    address VARCHAR(255),
    city VARCHAR(100),
    postal_code VARCHAR(20),
    country VARCHAR(100) DEFAULT 'Italia',
    latitude DECIMAL(10, 8) NULL,
    longitude DECIMAL(11, 8) NULL,
    site_manager_id INT NULL, -- Responsabile sede
    is_active BOOLEAN DEFAULT TRUE,
    notes TEXT,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (site_manager_id) REFERENCES users(id) ON DELETE SET NULL,
    INDEX idx_active (is_active),
    INDEX idx_manager (site_manager_id)
);
```

**Note:**
- `code` per identificazione rapida
- GPS coordinates opzionali per geofencing futuro
- `site_manager_id` può essere Manager o Admin

---

#### 5. EmployeeGroup (Gruppi Dipendenti)
Gruppi logici per organizzazione.

```sql
CREATE TABLE employee_groups (
    id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL UNIQUE,
    description TEXT,
    group_leader_id INT NULL, -- Capo gruppo
    default_site_id INT NULL, -- Sede principale gruppo
    color VARCHAR(7) DEFAULT '#667eea', -- Colore UI (es: "#FF5733")
    is_active BOOLEAN DEFAULT TRUE,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (group_leader_id) REFERENCES users(id) ON DELETE SET NULL,
    FOREIGN KEY (default_site_id) REFERENCES sites(id) ON DELETE SET NULL,
    INDEX idx_active (is_active),
    INDEX idx_leader (group_leader_id)
);
```

**Esempi Gruppi:**
- "Team Produzione"
- "Ufficio Tecnico"
- "Amministrazione"
- "Turno Notte"

---

#### 6. UserGroup (Associazione Many-to-Many)
Assegnazione dipendenti a gruppi.

```sql
CREATE TABLE user_groups (
    id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT NOT NULL,
    employee_group_id INT NOT NULL,
    joined_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    role_in_group VARCHAR(50) DEFAULT 'member', -- 'member', 'leader', 'assistant'

    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (employee_group_id) REFERENCES employee_groups(id) ON DELETE CASCADE,
    UNIQUE KEY unique_user_group (user_id, employee_group_id),
    INDEX idx_user (user_id),
    INDEX idx_group (employee_group_id)
);
```

**Note:**
- Un dipendente può appartenere a più gruppi
- `role_in_group` per ruoli all'interno del gruppo

---

#### 7. UserSite (Assegnazione Dipendente-Sede)
Sedi di lavoro per dipendente.

```sql
CREATE TABLE user_sites (
    id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT NOT NULL,
    site_id INT NOT NULL,
    is_primary BOOLEAN DEFAULT FALSE, -- Sede principale
    effective_from DATE NOT NULL,
    effective_to DATE NULL,

    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (site_id) REFERENCES sites(id) ON DELETE CASCADE,
    INDEX idx_user (user_id),
    INDEX idx_site (site_id),
    INDEX idx_primary (user_id, is_primary)
);
```

**Note:**
- Un dipendente può lavorare in più sedi
- `is_primary` per sede principale
- Storico con `effective_from/to`

---

#### 8. Vehicle (Parco Mezzi)
Mezzi aziendali.

```sql
CREATE TABLE vehicles (
    id INT PRIMARY KEY AUTO_INCREMENT,
    license_plate VARCHAR(20) NOT NULL UNIQUE,
    vehicle_type VARCHAR(50) NOT NULL, -- 'Car', 'Van', 'Truck', 'Motorcycle'
    brand VARCHAR(50),
    model VARCHAR(50),
    year INT,
    color VARCHAR(30),
    current_site_id INT NULL, -- Sede attuale
    status VARCHAR(20) DEFAULT 'available', -- 'available', 'in_use', 'maintenance', 'out_of_service'
    mileage INT DEFAULT 0,
    last_maintenance_date DATE,
    next_maintenance_date DATE,
    notes TEXT,
    is_active BOOLEAN DEFAULT TRUE,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (current_site_id) REFERENCES sites(id) ON DELETE SET NULL,
    INDEX idx_status (status),
    INDEX idx_site (current_site_id),
    INDEX idx_active (is_active)
);
```

---

#### 9. VehicleAssignment (Assegnazione Mezzo)
Storico assegnazioni mezzi a dipendenti.

```sql
CREATE TABLE vehicle_assignments (
    id INT PRIMARY KEY AUTO_INCREMENT,
    vehicle_id INT NOT NULL,
    user_id INT NOT NULL,
    assigned_at DATETIME NOT NULL,
    returned_at DATETIME NULL, -- NULL = ancora in uso
    purpose VARCHAR(255), -- Motivo utilizzo
    starting_mileage INT,
    ending_mileage INT,
    notes TEXT,

    FOREIGN KEY (vehicle_id) REFERENCES vehicles(id) ON DELETE CASCADE,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    INDEX idx_vehicle (vehicle_id),
    INDEX idx_user (user_id),
    INDEX idx_dates (assigned_at, returned_at)
);
```

---

#### 10. OvertimeRecord (Straordinari Calcolati)
Calcoli automatici straordinari.

```sql
CREATE TABLE overtime_records (
    id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT NOT NULL,
    date DATE NOT NULL,
    expected_minutes INT NOT NULL, -- Minuti previsti da schedule
    actual_minutes INT NOT NULL, -- Minuti effettivi da work_session
    overtime_minutes INT NOT NULL, -- Differenza (può essere negativa)
    is_approved BOOLEAN DEFAULT FALSE,
    approved_by_id INT NULL,
    approved_at DATETIME NULL,
    notes TEXT,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (approved_by_id) REFERENCES users(id) ON DELETE SET NULL,
    UNIQUE KEY unique_user_date (user_id, date),
    INDEX idx_user_date (user_id, date),
    INDEX idx_overtime (overtime_minutes)
);
```

**Note:**
- Generato automaticamente ogni notte o on-demand
- `overtime_minutes` > 0 = straordinario
- `overtime_minutes` < 0 = sotto-orario
- Sistema approvazione per validazione manager

---

#### 11. WorkloadAlert (Alert Sovraccarichi)
Sistema alert automatici per sovraccarichi.

```sql
CREATE TABLE workload_alerts (
    id INT PRIMARY KEY AUTO_INCREMENT,
    user_id INT NOT NULL,
    alert_type VARCHAR(50) NOT NULL, -- 'overtime', 'consecutive_days', 'weekend_work', 'night_shift'
    severity VARCHAR(20) DEFAULT 'warning', -- 'info', 'warning', 'critical'
    description TEXT NOT NULL,
    period_start DATE NOT NULL,
    period_end DATE NOT NULL,
    metric_value DECIMAL(10,2), -- Valore metrica (es: 15.5 ore straordinario)
    threshold_value DECIMAL(10,2), -- Soglia superata
    is_acknowledged BOOLEAN DEFAULT FALSE,
    acknowledged_by_id INT NULL,
    acknowledged_at DATETIME NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (acknowledged_by_id) REFERENCES users(id) ON DELETE SET NULL,
    INDEX idx_user (user_id),
    INDEX idx_type_severity (alert_type, severity),
    INDEX idx_acknowledged (is_acknowledged)
);
```

**Esempi Alert:**
- "Mario Rossi: 12 ore straordinari ultima settimana"
- "Team Produzione: 7 giorni consecutivi senza riposo"
- "Giulia Bianchi: lavoro in 3 weekend consecutivi"

---

### Modifiche Tabelle Esistenti

#### Users
Aggiungere campo per collegamento schedule corrente:

```sql
ALTER TABLE users
ADD COLUMN current_work_schedule_id INT NULL,
ADD COLUMN default_site_id INT NULL,
ADD FOREIGN KEY (current_work_schedule_id) REFERENCES work_schedules(id) ON DELETE SET NULL,
ADD FOREIGN KEY (default_site_id) REFERENCES sites(id) ON DELETE SET NULL;
```

---

## Backend API

### Nuovi Controllers

#### 1. HRSettingsController

**Endpoints:**
```
GET    /api/hr/settings              # Get impostazioni HR
PUT    /api/hr/settings              # Update impostazioni HR
POST   /api/hr/settings/toggle       # Abilita/disabilita modulo
```

**Autorizzazione:** Solo Admin

---

#### 2. WorkSchedulesController

**Endpoints:**
```
GET    /api/workschedules                    # Lista tutti schedules (Admin)
GET    /api/workschedules/user/{userId}      # Schedules per utente
GET    /api/workschedules/{id}               # Dettaglio schedule
POST   /api/workschedules                    # Crea schedule
PUT    /api/workschedules/{id}               # Aggiorna schedule
DELETE /api/workschedules/{id}               # Elimina schedule
POST   /api/workschedules/{id}/activate      # Attiva schedule
GET    /api/workschedules/{id}/rules         # Regole schedule
POST   /api/workschedules/{id}/rules         # Aggiungi regola
PUT    /api/workschedules/rules/{ruleId}     # Aggiorna regola
DELETE /api/workschedules/rules/{ruleId}     # Elimina regola
```

**Autorizzazione:** Admin, Manager (solo proprio team)

---

#### 3. SitesController

**Endpoints:**
```
GET    /api/sites                   # Lista sedi
GET    /api/sites/{id}              # Dettaglio sede
POST   /api/sites                   # Crea sede
PUT    /api/sites/{id}              # Aggiorna sede
DELETE /api/sites/{id}              # Elimina sede
GET    /api/sites/{id}/employees    # Dipendenti per sede
GET    /api/sites/{id}/vehicles     # Mezzi per sede
```

**Autorizzazione:** Admin

---

#### 4. EmployeeGroupsController

**Endpoints:**
```
GET    /api/employeegroups                    # Lista gruppi
GET    /api/employeegroups/{id}               # Dettaglio gruppo
POST   /api/employeegroups                    # Crea gruppo
PUT    /api/employeegroups/{id}               # Aggiorna gruppo
DELETE /api/employeegroups/{id}               # Elimina gruppo
GET    /api/employeegroups/{id}/members       # Membri gruppo
POST   /api/employeegroups/{id}/members       # Aggiungi membro
DELETE /api/employeegroups/{id}/members/{userId}  # Rimuovi membro
```

**Autorizzazione:** Admin, Manager (propri gruppi)

---

#### 5. VehiclesController

**Endpoints:**
```
GET    /api/vehicles                     # Lista mezzi
GET    /api/vehicles/{id}                # Dettaglio mezzo
POST   /api/vehicles                     # Crea mezzo
PUT    /api/vehicles/{id}                # Aggiorna mezzo
DELETE /api/vehicles/{id}                # Elimina mezzo
GET    /api/vehicles/available           # Mezzi disponibili
GET    /api/vehicles/{id}/history        # Storico assegnazioni
POST   /api/vehicles/{id}/assign         # Assegna mezzo
POST   /api/vehicles/{id}/return         # Restituisci mezzo
PUT    /api/vehicles/{id}/maintenance    # Segnala manutenzione
```

**Autorizzazione:**
- Admin: tutte le operazioni
- Manager: view e assign per team
- Employee: view e history personale

---

#### 6. OvertimeController

**Endpoints:**
```
GET    /api/overtime/calculate/{userId}/{date}   # Calcola straordinari giorno
POST   /api/overtime/calculate/batch             # Calcola batch (range date)
GET    /api/overtime/user/{userId}               # Straordinari utente
GET    /api/overtime/department/{deptId}         # Straordinari reparto
GET    /api/overtime/pending-approval            # In attesa approvazione
POST   /api/overtime/{id}/approve                # Approva straordinari
GET    /api/overtime/report                      # Report straordinari (filtri)
```

**Autorizzazione:**
- Admin: tutti
- Manager: proprio team
- Employee: solo propri dati

---

#### 7. WorkloadController

**Endpoints:**
```
GET    /api/workload/alerts                    # Tutti alert
GET    /api/workload/alerts/user/{userId}      # Alert per utente
GET    /api/workload/alerts/unacknowledged     # Alert non gestiti
POST   /api/workload/alerts/{id}/acknowledge   # Riconosci alert
GET    /api/workload/dashboard                 # Dashboard sovraccarichi
POST   /api/workload/analyze                   # Analisi periodo custom
```

**Autorizzazione:** Admin, Manager

---

### Nuovi Services

#### 1. WorkScheduleService
- Gestione CRUD schedules e rules
- Validazione orari
- Calcolo ore previste settimana/mese
- Verifica schedule attivo per data specifica

#### 2. OvertimeCalculationService
- Calcolo automatico straordinari
- Confronto schedule vs work_sessions
- Batch calculation nightly
- Identificazione pattern anomali

#### 3. WorkloadAnalysisService
- Analisi sovraccarichi
- Generazione alert automatici
- Calcolo metriche (giorni consecutivi, weekend, ore notturne)
- Dashboard aggregata

#### 4. VehicleManagementService
- Gestione assegnazioni
- Tracking disponibilità
- Alert manutenzioni
- Report utilizzo

---

## Frontend UI

### Nuove Sezioni Admin

#### 1. HR Settings (Impostazioni HR)
**Route:** `/admin/hr/settings`

**Componente:** `HRSettings.jsx`

**Contenuto:**
- Toggle on/off modulo HR
- Configurazioni globali:
  - Ore settimanali standard
  - Ore giornaliere standard
  - Soglia straordinari (minuti)
  - Modalità calcolo (giornaliero/settimanale)
  - Pausa pranzo standard
- Salvataggio configurazioni

---

#### 2. Work Schedules (Orari Lavoro)
**Route:** `/admin/hr/schedules`

**Componente:** `WorkScheduleManagement.jsx`

**Features:**
- Lista schedules per utente
- Crea/Modifica schedule
- Modal con form:
  - Nome schedule
  - Ore settimanali totali
  - Data inizio validità
  - Regole per giorno settimana:
    - Checkboxes giorni lavorativi
    - Time picker inizio/fine
    - Time picker pausa
    - Ore previste calcolate automaticamente
- Preview calendario settimanale
- Attiva/disattiva schedule
- Storico schedules per utente

---

#### 3. Sites (Sedi)
**Route:** `/admin/hr/sites`

**Componente:** `SiteManagement.jsx`

**Features:**
- Card grid sedi
- Crea/Modifica sede
- Form completo:
  - Nome e codice
  - Indirizzo completo
  - Manager sede (dropdown)
  - GPS coordinates (opzionale)
  - Note
- Visualizza dipendenti per sede
- Visualizza mezzi per sede
- Mappa sedi (opzionale, con Leaflet)

---

#### 4. Employee Groups (Gruppi)
**Route:** `/admin/hr/groups`

**Componente:** `EmployeeGroupManagement.jsx`

**Features:**
- Lista gruppi con colori
- Card per gruppo con:
  - Nome e descrizione
  - Capo gruppo
  - Numero membri
  - Sede principale
- Crea/Modifica gruppo
- Gestione membri:
  - Aggiungi dipendenti (multi-select)
  - Rimuovi membri
  - Assegna ruolo in gruppo
- Color picker per UI

---

#### 5. Vehicles (Parco Mezzi)
**Route:** `/admin/hr/vehicles`

**Componente:** `VehicleManagement.jsx`

**Features:**
- Tabella mezzi con:
  - Targa
  - Tipo, marca, modello
  - Stato (badge colorato)
  - Sede attuale
  - Km percorsi
  - Prossima manutenzione
- Filtri: tipo, stato, sede
- Crea/Modifica mezzo
- Assegna mezzo a dipendente
- Restituisci mezzo
- Storico assegnazioni
- Alert manutenzione

---

#### 6. Overtime Management (Straordinari)
**Route:** `/admin/hr/overtime`

**Componente:** `OvertimeManagement.jsx`

**Features:**
- Tabella straordinari:
  - Dipendente
  - Data
  - Ore previste
  - Ore effettive
  - Straordinari
  - Stato approvazione
- Filtri:
  - Dipendente
  - Reparto
  - Date range
  - Solo da approvare
- Azioni:
  - Approva singolo
  - Approva batch (selezione multipla)
  - Rifiuta con nota
- Grafici:
  - Line chart: straordinari per dipendente nel tempo
  - Bar chart: totale straordinari per reparto
- Export CSV straordinari

---

#### 7. Workload Dashboard (Sovraccarichi)
**Route:** `/admin/hr/workload`

**Componente:** `WorkloadDashboard.jsx`

**Features:**
- Statistiche generali:
  - Dipendenti in sovraccarico
  - Alert critici
  - Ore straordinario totali settimana
- Lista alert con severità:
  - Critical (rosso)
  - Warning (arancione)
  - Info (blu)
- Card per alert:
  - Dipendente
  - Tipo (straordinario, giorni consecutivi, weekend)
  - Descrizione
  - Metrica
  - Azione: Riconosci
- Grafici:
  - Heat map: sovraccarichi per reparto
  - Timeline: ore lavorate vs previste
- Analisi custom: range date personalizzato

---

### Aggiornamenti Componenti Esistenti

#### Admin Dashboard
Aggiungere card HR se modulo abilitato:
- Dipendenti in sovraccarico
- Straordinari da approvare
- Mezzi in manutenzione
- Link rapido HR settings

#### Manager Dashboard
Aggiungere sezione HR se abilitato:
- Straordinari team settimana corrente
- Alert sovraccarico team
- Approvazione straordinari team

#### Employee Dashboard
Aggiungere info personali:
- Orario lavoro corrente
- Ore previste settimana
- Straordinari mese corrente
- Gruppi appartenenza
- Sede principale

#### User Management
Aggiungere nella form utente:
- Selezione work schedule
- Selezione sede principale
- Multi-select gruppi appartenenza

---

### Nuovo Menu Admin (se HR abilitato)

```
Admin
├── Dashboard
├── Utenti
├── Reparti
├── Timbrature
├── HR Module ⬇️
│   ├── Impostazioni
│   ├── Orari Lavoro
│   ├── Sedi
│   ├── Gruppi
│   ├── Mezzi
│   ├── Straordinari
│   └── Sovraccarichi
└── Lettore
```

---

## Business Logic

### 1. Calcolo Straordinari

**Algoritmo Giornaliero:**
```
Per ogni giorno lavorativo:
1. Recupera WorkScheduleRule per giorno settimana
2. Calcola ore previste (expected_hours)
3. Recupera WorkSession effettiva
4. Calcola ore effettive (duration)
5. Differenza = effettive - previste
6. Se differenza > threshold: crea OvertimeRecord
```

**Algoritmo Settimanale:**
```
Per ogni settimana:
1. Somma ore previste settimana (da schedule rules)
2. Somma ore effettive settimana (da work_sessions)
3. Differenza = effettive_settimana - previste_settimana
4. Se differenza > threshold: registra straordinario settimanale
5. Distribuisci su giorni settimana proporzionalmente
```

**Trigger:**
- Automatico ogni notte (batch job)
- Manuale da UI admin
- Automatico alla chiusura work_session

---

### 2. Analisi Sovraccarichi

**Metriche Monitorate:**

1. **Straordinari Eccessivi**
   - Soglia: > 10 ore/settimana
   - Severity: Warning se 10-15h, Critical se > 15h

2. **Giorni Consecutivi**
   - Soglia: > 6 giorni senza riposo
   - Severity: Critical

3. **Lavoro Weekend**
   - Soglia: > 2 weekend consecutivi
   - Severity: Warning

4. **Turni Notturni**
   - Soglia: > 3 turni notte/settimana
   - Severity: Warning

5. **Sotto-Orario Cronico**
   - Soglia: < 80% ore previste per 2 settimane
   - Severity: Info

**Alert Generation:**
```csharp
public async Task AnalyzeWorkload(int userId, DateTime periodStart, DateTime periodEnd)
{
    // Recupera tutti work_sessions periodo
    var sessions = await GetWorkSessions(userId, periodStart, periodEnd);

    // Analisi straordinari
    var overtimeHours = CalculateTotalOvertime(sessions);
    if (overtimeHours > 10)
        CreateAlert("overtime", overtimeHours >= 15 ? "critical" : "warning");

    // Analisi giorni consecutivi
    var consecutiveDays = CalculateConsecutiveWorkDays(sessions);
    if (consecutiveDays > 6)
        CreateAlert("consecutive_days", "critical");

    // Analisi weekend
    var weekendDays = CountWeekendWork(sessions);
    if (weekendDays > 4) // 2 weekend
        CreateAlert("weekend_work", "warning");
}
```

---

### 3. Gestione Orari Lavoro

**Validazioni:**
- Orario fine > orario inizio
- Pausa entro orario lavoro
- Ore previste coerenti con orario
- No sovrapposizioni schedule attivi per stesso utente
- Almeno 1 giorno lavorativo per schedule

**Calcoli:**
```csharp
public decimal CalculateExpectedHours(WorkScheduleRule rule)
{
    var workMinutes = (rule.EndTime - rule.StartTime).TotalMinutes;

    if (rule.BreakStart != null && rule.BreakEnd != null)
    {
        var breakMinutes = (rule.BreakEnd.Value - rule.BreakStart.Value).TotalMinutes;
        workMinutes -= breakMinutes;
    }

    return (decimal)(workMinutes / 60);
}
```

---

### 4. Gestione Mezzi

**Stati Mezzo:**
- `available`: Disponibile per assegnazione
- `in_use`: Attualmente assegnato
- `maintenance`: In manutenzione
- `out_of_service`: Fuori servizio

**Workflow Assegnazione:**
```
1. Check mezzo disponibile
2. Crea VehicleAssignment (returned_at = NULL)
3. Update vehicle status = 'in_use'
4. Registra km iniziali
```

**Workflow Restituzione:**
```
1. Trova VehicleAssignment aperta
2. Set returned_at = NOW
3. Registra km finali
4. Update vehicle status = 'available'
5. Check km per manutenzione programmata
```

---

## Fasi di Implementazione

### Fase 1A - Database e Backend Core (3-4 giorni)
- [x] Design database schema
- [ ] Creare migrations
- [ ] Implementare entità e DbContext
- [ ] Creare DTOs per tutte le entità
- [ ] Implementare HRSettingsService
- [ ] Implementare WorkScheduleService
- [ ] Implementare SiteService
- [ ] Implementare EmployeeGroupService
- [ ] Implementare VehicleService
- [ ] Testare services

**Deliverable:** Backend API funzionante per gestione base HR

---

### Fase 1B - Backend Calcoli (2-3 giorni)
- [ ] Implementare OvertimeCalculationService
- [ ] Implementare WorkloadAnalysisService
- [ ] Creare scheduled job per calcoli notturni
- [ ] Implementare controllers per overtime
- [ ] Implementare controllers per workload
- [ ] Testare calcoli con dati reali

**Deliverable:** Sistema calcolo straordinari funzionante

---

### Fase 2A - Frontend Admin UI Basic (3-4 giorni)
- [ ] HRSettings.jsx - Configurazione modulo
- [ ] SiteManagement.jsx - Gestione sedi
- [ ] EmployeeGroupManagement.jsx - Gestione gruppi
- [ ] VehicleManagement.jsx - Gestione mezzi
- [ ] Aggiornare menu Admin
- [ ] Testare CRUD operazioni

**Deliverable:** UI Admin per gestione base HR

---

### Fase 2B - Frontend Admin UI Advanced (3-4 giorni)
- [ ] WorkScheduleManagement.jsx - Orari lavoro complessi
- [ ] OvertimeManagement.jsx - Gestione straordinari
- [ ] WorkloadDashboard.jsx - Dashboard sovraccarichi
- [ ] Grafici Recharts per tutte le viste
- [ ] Export CSV per report

**Deliverable:** UI Admin completa modulo HR

---

### Fase 3 - Frontend Manager/Employee Updates (2 giorni)
- [ ] Aggiornare Manager Dashboard con info HR
- [ ] Aggiornare Employee Dashboard con info HR
- [ ] Sezione approvazione straordinari Manager
- [ ] Visualizzazione orari e gruppi Employee
- [ ] Testare tutte le dashboard

**Deliverable:** Dashboard aggiornate con info HR

---

### Fase 4 - Testing e Documentation (2 giorni)
- [ ] Testing end-to-end completo
- [ ] Testing calcoli straordinari vari scenari
- [ ] Documentazione API Swagger
- [ ] Aggiornamento USER_GUIDE.md
- [ ] Creazione HR_USER_GUIDE.md
- [ ] Migration guide per database esistenti

**Deliverable:** Sistema completo, testato e documentato

---

## Timeline Stimata

**Totale: 15-20 giorni lavorativi**

- Settimana 1: Database, backend core, calcoli
- Settimana 2: Frontend admin UI base
- Settimana 3: Frontend admin UI avanzata, updates altre dashboard
- Fine Settimana 3: Testing e documentazione

---

## Note Tecniche

### Performance Considerations
1. **Indici Database:** Assicurare indici su tutte le foreign keys e campi filtrati
2. **Calcoli Batch:** Eseguire calcoli straordinari in background job notturno
3. **Caching:** Cache work schedules attivi (aggiornamento raro)
4. **Paginazione:** Implementare paginazione per liste overtime/alerts lunghe

### Security
1. **Authorization:** Verificare role su tutti endpoints HR
2. **Data Isolation:** Manager vedono solo proprio team
3. **Audit Log:** Registrare modifiche a schedules e approvazioni

### Scalability
1. **Partitioning:** Partizione overtime_records per anno
2. **Archiving:** Archiviare alerts riconosciuti dopo 90 giorni
3. **Aggregation Tables:** Tabelle aggregate per report veloci

---

## Fase 2 - Sistema Richieste (Design Futuro)

### Overview
Sistema workflow per richieste approvabili:
- Ferie
- Permessi
- Mezzi
- Cambio turno
- Smart working

### Entità Principali
```sql
-- Richieste generiche
CREATE TABLE requests (
    id INT PRIMARY KEY,
    user_id INT,
    request_type VARCHAR(50), -- 'leave', 'permit', 'vehicle', etc.
    status VARCHAR(20), -- 'pending', 'approved', 'rejected'
    ...
);

-- Specifiche per tipo
CREATE TABLE leave_requests (
    request_id INT PRIMARY KEY,
    leave_type VARCHAR(50), -- 'vacation', 'sick', 'personal'
    start_date DATE,
    end_date DATE,
    days_count INT,
    ...
);
```

### Workflow
1. Dipendente crea richiesta
2. Notifica manager/admin
3. Approvazione/Rifiuto con nota
4. Aggiornamento calendario
5. Notifica dipendente

**Dettagli in futuro documento separato.**

---

## Conclusioni

Il modulo HR aggiunge funzionalità enterprise significative a SmartTimbra:

**Benefici:**
- ✅ Gestione centralizzata orari lavoro
- ✅ Identificazione automatica straordinari
- ✅ Alert proattivi sovraccarichi
- ✅ Organizzazione risorse (sedi, gruppi, mezzi)
- ✅ Visibilità completa per management

**Complessità:**
- Database: +11 tabelle, ~60 campi
- Backend: +6 controllers, +5 services
- Frontend: +7 nuovi componenti, aggiornamenti 5 esistenti
- Business Logic: Algoritmi calcolo complessi

Il sistema è progettato per essere:
- **Modulare:** Attivabile on-demand
- **Scalabile:** Performance ottimizzate
- **Estensibile:** Pronto per Fase 2 (richieste)
- **User-Friendly:** UI intuitiva per tutti i ruoli

---

**Document Version:** 1.0
**Date:** 2025-10-27
**Status:** Design Complete - Ready for Implementation
