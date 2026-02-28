# SmartTimbra - Quick Start Guide

## Setup Rapido (5 minuti)

### 1. Configura Database (1 min)

```bash
# Crea appsettings.Development.json
cd C:\Repos\SmartTimbra\BadgeSystem.API
```

**Crea file:** `appsettings.Development.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BadgeSystemDB;User=root;Password=TUA_PASSWORD;"
  }
}
```

### 2. Applica Migration (1 min)

```bash
# Assicurati che MySQL sia avviato
dotnet ef database update
```

### 3. Avvia Backend (1 min)

```bash
dotnet run
```

Apri: **http://localhost:5000**

---

## Test Rapido API (3 minuti)

### 1. Login

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"admin\",\"password\":\"admin123\"}"
```

**Copia il token dalla risposta!**

### 2. Abilita HR Module

```bash
curl -X PUT http://localhost:5000/api/hr-settings \
  -H "Authorization: Bearer TUO_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{\"isEnabled\":true,\"overtimeThresholdMinutes\":15,\"weeklyWorkHours\":40,\"dailyWorkHours\":8,\"breakMinutes\":60,\"overtimeCalculationMode\":\"daily\"}"
```

### 3. Crea Sede

```bash
curl -X POST http://localhost:5000/api/sites \
  -H "Authorization: Bearer TUO_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{\"name\":\"Sede Centrale\",\"code\":\"HQ\",\"address\":\"Via Roma 1, Milano\"}"
```

### 4. Crea Orario di Lavoro

```bash
curl -X POST http://localhost:5000/api/work-schedules \
  -H "Authorization: Bearer TUO_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{\"userId\":3,\"name\":\"Orario 9-18\",\"weeklyHours\":40,\"effectiveFrom\":\"2025-01-01T00:00:00Z\",\"rules\":[{\"dayOfWeek\":1,\"startTime\":\"09:00:00\",\"endTime\":\"18:00:00\",\"breakStart\":\"13:00:00\",\"breakEnd\":\"14:00:00\",\"expectedHours\":8,\"isWorkingDay\":true}]}"
```

✅ **HR Module attivo e configurato!**

---

## Comandi Utili

### Database
```bash
# Reset completo database
dotnet ef database drop --force
dotnet ef database update

# Crea nuova migration
dotnet ef migrations add NomeMigrazione

# Vedi pending migrations
dotnet ef migrations list
```

### Backend
```bash
# Build
dotnet build

# Run
dotnet run

# Run con watch (auto-reload)
dotnet watch run

# Pulisci e rebuild
dotnet clean && dotnet build
```

### Verifica
```bash
# Verifica utenti
curl http://localhost:5000/api/users \
  -H "Authorization: Bearer TOKEN"

# Verifica HR Settings
curl http://localhost:5000/api/hr-settings \
  -H "Authorization: Bearer TOKEN"

# Verifica sedi
curl http://localhost:5000/api/sites \
  -H "Authorization: Bearer TOKEN"
```

---

## Credenziali Test

| Ruolo    | Username  | Password     |
|----------|-----------|--------------|
| Admin    | admin     | admin123     |
| Manager  | manager   | manager123   |
| Employee | employee  | employee123  |

---

## Endpoint Principali

### HR Settings
- `GET /api/hr-settings` - Ottieni impostazioni
- `PUT /api/hr-settings` - Aggiorna
- `POST /api/hr-settings/toggle` - Abilita/Disabilita

### Work Schedules
- `GET /api/work-schedules` - Lista
- `POST /api/work-schedules` - Crea
- `GET /api/work-schedules/user/{userId}` - Per utente
- `GET /api/work-schedules/active/{userId}` - Orario attivo

### Sites
- `GET /api/sites` - Lista
- `POST /api/sites` - Crea
- `POST /api/sites/{id}/assign-users` - Assegna utenti

### Employee Groups
- `GET /api/employee-groups` - Lista
- `POST /api/employee-groups` - Crea
- `POST /api/employee-groups/{id}/add-members` - Aggiungi membri

### Vehicles
- `GET /api/vehicles` - Lista
- `POST /api/vehicles` - Crea
- `GET /api/vehicles/available` - Disponibili
- `POST /api/vehicles/{id}/assign` - Assegna

### Overtime
- `POST /api/overtime/calculate` - Calcola
- `GET /api/overtime/user/{userId}` - Per utente
- `POST /api/overtime/approve` - Approva
- `GET /api/overtime/summary` - Riepilogo

### Workload
- `GET /api/workload/alerts` - Alert
- `POST /api/workload/analyze` - Analizza
- `GET /api/workload/dashboard` - Dashboard

---

## Workflow Tipico

### Setup Iniziale Azienda

1. **Abilita HR Module** (Admin)
```bash
PUT /api/hr-settings
```

2. **Crea Sedi** (Admin)
```bash
POST /api/sites
```

3. **Crea Gruppi Dipendenti** (Admin)
```bash
POST /api/employee-groups
```

4. **Definisci Orari di Lavoro** (Admin)
```bash
POST /api/work-schedules
```

5. **Assegna Sedi e Gruppi agli Utenti** (Admin)
```bash
POST /api/sites/{id}/assign-users
POST /api/employee-groups/{id}/add-members
```

6. **Aggiungi Veicoli** (Admin)
```bash
POST /api/vehicles
```

### Operazioni Quotidiane

1. **Dipendente timbra** (Employee)
```bash
POST /api/badge/clock
```

2. **Sistema calcola straordinari automaticamente** (Nightly job)
```bash
POST /api/overtime/calculate/batch
```

3. **Manager approva straordinari** (Manager)
```bash
GET /api/overtime/pending-approval
POST /api/overtime/approve
```

4. **Sistema analizza carichi di lavoro** (Weekly job)
```bash
POST /api/workload/analyze
```

5. **Admin visualizza dashboard** (Admin)
```bash
GET /api/workload/dashboard
GET /api/overtime/summary
```

---

## Errori Comuni

### "Unable to connect to MySQL"
```bash
# Windows
net start MySQL80

# Verifica password in appsettings.Development.json
```

### "401 Unauthorized"
```bash
# Ottieni nuovo token
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"admin\",\"password\":\"admin123\"}"
```

### "Migration already applied"
```bash
# Reset database
dotnet ef database drop --force
dotnet ef database update
```

---

## Prossimi Passi

✅ **Fase 1 Backend** - COMPLETATA
- 20 tabelle database
- 53 endpoint API
- Calcolo straordinari automatico
- Analisi carichi di lavoro

⏳ **Fase 2 Frontend** - DA FARE
- Dashboard HR Admin
- Interfacce gestione
- Dashboard straordinari
- Dashboard carichi lavoro

---

## Documentazione Completa

- **Setup dettagliato:** `DEPLOYMENT_GUIDE.md`
- **Design tecnico:** `HR_MODULE_DESIGN.md`
- **Report completamento:** `HR_MODULE_PHASE1_COMPLETE.md`
- **API docs:** http://localhost:5000 (Swagger)

---

**Versione:** SmartTimbra v1.1 - HR Module Phase 1
**Data:** 27 Gennaio 2025
