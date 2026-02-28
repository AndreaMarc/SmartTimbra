# SmartTimbra - Deployment Guide

## Prerequisiti

1. **MySQL Server 8.0+** installato e in esecuzione
2. **.NET 9 SDK** installato
3. **Node.js 18+** (per il frontend React - Fase 2)

---

## Fase 1: Setup Database

### 1.1 Avvia MySQL Server

Assicurati che il server MySQL sia in esecuzione:

```bash
# Windows (se installato come servizio)
net start MySQL80

# Oppure avvia da MySQL Workbench o XAMPP
```

### 1.2 Configura Connection String

Modifica il file `BadgeSystem.API/appsettings.Development.json` (crea il file se non esiste):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BadgeSystemDB;User=root;Password=TUA_PASSWORD_QUI;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Debug",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

**IMPORTANTE:** Non committare questo file su Git. È già in `.gitignore`.

### 1.3 Applica Migration

```bash
cd C:\Repos\SmartTimbra\BadgeSystem.API
dotnet ef database update
```

Questo creerà:
- Il database `BadgeSystemDB`
- Tutte le 20 tabelle (base + HR module)
- Utenti di test (admin, manager, employee)

### 1.4 Verifica Database

Connettiti a MySQL e verifica:

```sql
USE BadgeSystemDB;

-- Verifica tabelle base
SHOW TABLES;

-- Verifica utenti di test
SELECT Id, Username, Role, Email FROM Users;

-- Verifica impostazioni HR
SELECT * FROM HRSettings;
```

Dovresti vedere:
- **Admin:** username `admin`, password `admin123`
- **Manager:** username `manager`, password `manager123`
- **Employee:** username `employee`, password `employee123`

---

## Fase 2: Avvio Backend API

### 2.1 Avvia l'applicazione

```bash
cd C:\Repos\SmartTimbra\BadgeSystem.API
dotnet run
```

Dovresti vedere:
```
info: Badge System API started successfully!
info: Admin credentials - Username: admin, Password: admin123
Now listening on: http://localhost:5000
```

### 2.2 Accedi a Swagger

Apri il browser su: **http://localhost:5000**

Swagger UI si aprirà automaticamente mostrando tutti gli endpoint API.

---

## Fase 3: Test API - HR Module

### 3.1 Ottieni Token JWT

**Via Swagger:**
1. Espandi `POST /api/auth/login`
2. Clicca "Try it out"
3. Inserisci:
```json
{
  "username": "admin",
  "password": "admin123"
}
```
4. Clicca "Execute"
5. Copia il `token` dalla risposta

**Via curl:**
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"admin\",\"password\":\"admin123\"}"
```

### 3.2 Autorizza in Swagger

1. Clicca sul pulsante "Authorize" in alto a destra
2. Inserisci: `Bearer TUO_TOKEN_QUI`
3. Clicca "Authorize"

Ora puoi testare tutti gli endpoint protetti.

### 3.3 Testa HR Module

#### Abilita HR Module
```bash
PUT /api/hr-settings
{
  "isEnabled": true,
  "overtimeThresholdMinutes": 15,
  "weeklyWorkHours": 40,
  "dailyWorkHours": 8,
  "breakMinutes": 60,
  "overtimeCalculationMode": "daily"
}
```

#### Crea una Sede
```bash
POST /api/sites
{
  "name": "Sede Centrale",
  "code": "HQ",
  "address": "Via Roma 1, Milano",
  "latitude": 45.4642,
  "longitude": 9.1900
}
```

#### Crea un Orario di Lavoro
```bash
POST /api/work-schedules
{
  "userId": 3,
  "name": "Orario Standard 9-18",
  "weeklyHours": 40,
  "effectiveFrom": "2025-01-01T00:00:00Z",
  "rules": [
    {
      "dayOfWeek": 1,
      "startTime": "09:00:00",
      "endTime": "18:00:00",
      "breakStart": "13:00:00",
      "breakEnd": "14:00:00",
      "expectedHours": 8,
      "isWorkingDay": true
    },
    {
      "dayOfWeek": 2,
      "startTime": "09:00:00",
      "endTime": "18:00:00",
      "breakStart": "13:00:00",
      "breakEnd": "14:00:00",
      "expectedHours": 8,
      "isWorkingDay": true
    }
  ]
}
```

#### Crea Gruppo Dipendenti
```bash
POST /api/employee-groups
{
  "name": "Team Sviluppo",
  "description": "Sviluppatori software"
}
```

#### Aggiungi Veicolo
```bash
POST /api/vehicles
{
  "licensePlate": "AB123CD",
  "type": "car",
  "brand": "Fiat",
  "model": "Panda",
  "year": 2023,
  "fuelType": "gasoline"
}
```

---

## Fase 4: Test Calcolo Straordinari

### 4.1 Prerequisiti
- HR Module abilitato
- Utente con orario di lavoro assegnato
- Timbrature registrate per l'utente

### 4.2 Registra Timbrature di Test

```bash
POST /api/badge/clock
{
  "badgeCode": "BADGE_DIPENDENTE",
  "timestamp": "2025-01-27T08:00:00Z"
}

POST /api/badge/clock
{
  "badgeCode": "BADGE_DIPENDENTE",
  "timestamp": "2025-01-27T20:00:00Z"
}
```

### 4.3 Calcola Straordinari

```bash
POST /api/overtime/calculate
{
  "userId": 3,
  "date": "2025-01-27"
}
```

Risposta attesa:
```json
{
  "id": 1,
  "userId": 3,
  "date": "2025-01-27",
  "expectedMinutes": 480,
  "actualMinutes": 720,
  "overtimeMinutes": 240,
  "isApproved": false
}
```

### 4.4 Analizza Carichi di Lavoro

```bash
POST /api/workload/analyze
{
  "userIds": [3],
  "periodStart": "2025-01-20",
  "periodEnd": "2025-01-27"
}

GET /api/workload/dashboard
```

---

## Fase 5: Endpoint Principali HR Module

### HR Settings (3 endpoints)
- `GET /api/hr-settings` - Ottieni impostazioni
- `PUT /api/hr-settings` - Aggiorna impostazioni
- `POST /api/hr-settings/toggle` - Abilita/disabilita

### Work Schedules (11 endpoints)
- `GET /api/work-schedules` - Lista tutti gli orari
- `POST /api/work-schedules` - Crea orario
- `GET /api/work-schedules/{id}` - Dettaglio orario
- `PUT /api/work-schedules/{id}` - Modifica orario
- `DELETE /api/work-schedules/{id}` - Elimina orario
- `GET /api/work-schedules/user/{userId}` - Orari per utente
- `GET /api/work-schedules/active/{userId}` - Orario attivo
- `POST /api/work-schedules/{id}/activate` - Attiva orario
- `POST /api/work-schedules/{id}/deactivate` - Disattiva orario
- `GET /api/work-schedules/{id}/history` - Storico orario
- `GET /api/work-schedules/user/{userId}/history` - Storico utente

### Sites (7 endpoints)
- `GET /api/sites` - Lista sedi
- `POST /api/sites` - Crea sede
- `GET /api/sites/{id}` - Dettaglio sede
- `PUT /api/sites/{id}` - Modifica sede
- `DELETE /api/sites/{id}` - Elimina sede
- `POST /api/sites/{id}/assign-users` - Assegna utenti
- `POST /api/sites/{id}/remove-users` - Rimuovi utenti

### Employee Groups (8 endpoints)
- `GET /api/employee-groups` - Lista gruppi
- `POST /api/employee-groups` - Crea gruppo
- `GET /api/employee-groups/{id}` - Dettaglio gruppo
- `PUT /api/employee-groups/{id}` - Modifica gruppo
- `DELETE /api/employee-groups/{id}` - Elimina gruppo
- `POST /api/employee-groups/{id}/add-members` - Aggiungi membri
- `POST /api/employee-groups/{id}/remove-members` - Rimuovi membri
- `PUT /api/employee-groups/{id}/members/{userId}/role` - Cambia ruolo

### Vehicles (12 endpoints)
- `GET /api/vehicles` - Lista veicoli
- `POST /api/vehicles` - Crea veicolo
- `GET /api/vehicles/{id}` - Dettaglio veicolo
- `PUT /api/vehicles/{id}` - Modifica veicolo
- `DELETE /api/vehicles/{id}` - Elimina veicolo
- `GET /api/vehicles/available` - Veicoli disponibili
- `GET /api/vehicles/{id}/history` - Storico veicolo
- `POST /api/vehicles/{id}/assign` - Assegna veicolo
- `POST /api/vehicles/{id}/return` - Restituisci veicolo
- `PUT /api/vehicles/{id}/maintenance` - Imposta manutenzione
- `GET /api/vehicles/user/{userId}/history` - Storico utente

### Overtime (7 endpoints)
- `POST /api/overtime/calculate` - Calcola straordinari
- `POST /api/overtime/calculate/batch` - Calcolo batch
- `GET /api/overtime/user/{userId}` - Straordinari utente
- `GET /api/overtime/department/{deptId}` - Straordinari reparto
- `GET /api/overtime/pending-approval` - In attesa approvazione
- `POST /api/overtime/approve` - Approva straordinari
- `GET /api/overtime/summary` - Riepilogo straordinari

### Workload Analysis (5 endpoints)
- `GET /api/workload/alerts` - Lista alert
- `GET /api/workload/alerts/user/{userId}` - Alert utente
- `POST /api/workload/alerts/acknowledge` - Prendi in carico alert
- `POST /api/workload/analyze` - Analizza carichi lavoro
- `GET /api/workload/dashboard` - Dashboard carichi

**Totale: 53 nuovi endpoint**

---

## Fase 6: Autorizzazioni per Ruolo

### Admin
- Accesso completo a tutti gli endpoint
- Può modificare HR Settings
- Può gestire sedi, veicoli, gruppi
- Può approvare straordinari
- Può analizzare carichi di lavoro

### Manager
- Può visualizzare e gestire risorse del proprio reparto
- Può approvare straordinari del reparto
- Può analizzare carichi di lavoro del reparto
- Può assegnare veicoli
- **NON può** modificare HR Settings

### Employee
- Può visualizzare i propri orari di lavoro
- Può visualizzare i propri straordinari
- Può visualizzare i propri veicoli assegnati
- **NON può** accedere a dati di altri dipendenti

---

## Troubleshooting

### Errore: "Unable to connect to MySQL"
- Verifica che MySQL sia avviato
- Controlla la password in `appsettings.Development.json`
- Verifica che la porta 3306 sia aperta

### Errore: "Migration already applied"
```bash
# Reset database (ATTENZIONE: cancella tutti i dati)
dotnet ef database drop --force
dotnet ef database update
```

### Errore: "401 Unauthorized"
- Verifica di aver incluso il token JWT nell'header `Authorization: Bearer TOKEN`
- Controlla che il token non sia scaduto (valido 24h)

### Errore: "403 Forbidden"
- L'utente non ha il ruolo richiesto per quell'endpoint
- Verifica il ruolo dell'utente nel database

### Swagger non si apre
- Verifica che l'app sia in modalità Development
- Controlla che l'URL sia `http://localhost:5000` (non https)

---

## Prossimi Passi

✅ **Fase 1 Backend - COMPLETATA**
- Database schema con 20 tabelle
- 53 endpoint API per HR Module
- Calcolo automatico straordinari
- Analisi carichi di lavoro

⏳ **Fase 2 Frontend - DA IMPLEMENTARE**
- Dashboard HR per Admin
- Interfaccia gestione orari
- Interfaccia gestione sedi e gruppi
- Interfaccia gestione veicoli
- Dashboard straordinari
- Dashboard carichi di lavoro

⏳ **Fase 3 Sistema Richieste - FUTURA**
- Richieste ferie
- Richieste permessi
- Prenotazione veicoli
- Calendario assenze

---

## Risorse

- **Swagger UI:** http://localhost:5000
- **Database:** BadgeSystemDB su localhost:3306
- **Logs:** `BadgeSystem.API/logs/`
- **Migration:** `BadgeSystem.API/Migrations/`

---

## Contatti e Supporto

Per problemi o domande sull'HR Module, consultare:
- `HR_MODULE_DESIGN.md` - Design tecnico completo
- `HR_MODULE_PHASE1_COMPLETE.md` - Report di completamento
- Swagger UI per documentazione API

---

**Data completamento Fase 1:** 27 Gennaio 2025
**Versione:** SmartTimbra v1.1 - HR Module Phase 1
