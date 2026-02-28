# SmartTimbra - Sistema di Rilevazione Presenze Dipendenti

Sistema completo per la gestione delle timbrature e presenze dei dipendenti aziendali, con supporto per badge virtuali e fisici.

## Panoramica

SmartTimbra è un'applicazione web full-stack che permette:
- Timbratura entrata/uscita tramite badge virtuale o fisico
- Gestione utenti e reparti
- Monitoraggio presenze in tempo reale
- Statistiche e report
- Dashboard differenziate per Admin, Manager e Dipendenti
- **🆕 Modulo HR avanzato** (v1.1) con orari lavoro, sedi, veicoli, calcolo straordinari e analisi carichi

## Stack Tecnologico

### Backend
- **.NET 9** - Web API REST
- **MySQL** - Database
- **Entity Framework Core** - ORM
- **JWT** - Autenticazione
- **BCrypt** - Sicurezza password
- **Swagger** - Documentazione API

### Frontend
- **React 18** - UI Framework
- **Vite** - Build tool moderno e veloce
- **React Router** - Routing e navigazione
- **Axios** - HTTP client con interceptor JWT
- **Recharts** - Grafici e visualizzazioni dati
- **html5-qrcode** - Scanner QR Code
- **Web NFC API** - Lettore badge NFC

## Architettura

```
SmartTimbra/
├── BadgeSystem.API/          # Backend .NET 9
│   ├── Controllers/          # API Endpoints
│   ├── Services/             # Business Logic
│   ├── Models/               # Entities, DTOs, Requests
│   ├── Data/                 # DbContext
│   ├── Middleware/           # JWT Middleware
│   └── Utils/                # Helper utilities
│
└── badge-system-frontend/    # Frontend React
    └── src/
        ├── components/       # Componenti React
        ├── services/         # API clients
        ├── context/          # State management
        └── utils/            # Utility functions
```

## Funzionalità Principali

### Sistema di Badge Multiplo
- **Badge Virtuale**: QR code univoco per ogni dipendente (self-service)
- **Scanner QR Code**: Modalità lettore con fotocamera per ingresso ufficio
- **Lettore NFC**: Supporto badge fisici contactless (Chrome Android)
- **Auto-Determinazione**: Sistema riconosce automaticamente entrata/uscita

### Timbrature Intelligenti
- Registrazione entrate/uscite con timestamp preciso
- Prevenzione timbrature duplicate (60 secondi)
- Calcolo automatico sessioni di lavoro giornaliere
- Storico completo con filtri e statistiche
- Export CSV per elaborazioni paghe

### Dashboard per Ruolo

1. **Admin**
   - Gestione completa utenti (CRUD)
   - Gestione reparti con assegnazione manager
   - Visualizzazione tutte le timbrature sistema
   - Statistiche globali con grafici (Recharts)
   - Export dati CSV
   - Download badge QR per dipendenti

2. **Manager**
   - Visualizzazione team del proprio reparto
   - Monitoraggio presenze real-time (presenti/assenti)
   - Statistiche team con grafici
   - Cronologia timbrature team
   - Distribuzione orari entrata

3. **Employee**
   - Timbratura entrata/uscita (pulsante smart)
   - Visualizzazione e download badge virtuale QR
   - Storico personale con due viste (timbrature/sessioni)
   - Statistiche personali (ore totali, media giornaliera)
   - Grafici ore lavorate ultime 2 settimane

---

## 🆕 Modulo HR (v1.1 - Gennaio 2025)

Il **Modulo HR** è una funzionalità avanzata attivabile/disattivabile che estende SmartTimbra con potenti strumenti di gestione risorse umane.

### Funzionalità HR

#### 📅 Orari di Lavoro Personalizzati
- Definizione orari per giorno della settimana
- Regole per ogni dipendente con fasce orarie
- Gestione pause e break
- Storico modifiche orari
- Supporto orari part-time e full-time

#### 🏢 Gestione Sedi Aziendali
- Anagrafica sedi con indirizzo e GPS
- Assegnazione dipendenti a sedi
- Site manager per ogni sede
- Sede primaria per dipendente
- Storico assegnazioni

#### 👥 Gruppi Dipendenti
- Organizzazione in gruppi logici
- Ruoli all'interno dei gruppi (member, leader, assistant)
- Assegnazione multipla (un dipendente può appartenere a più gruppi)
- Gestione gerarchica team

#### 🚗 Parco Mezzi Aziendale
- Gestione veicoli aziendali (auto, furgoni, moto)
- Stati veicolo (disponibile, in uso, manutenzione)
- Assegnazione veicoli a dipendenti
- Storico assegnazioni e chilometraggi
- Tracking manutenzione programmata

#### ⏱️ Calcolo Automatico Straordinari
- Confronto ore lavorate vs orario previsto
- Calcolo automatico giornaliero o settimanale
- Threshold configurabili (tolleranza minuti)
- Workflow approvazione straordinari
- Report riepilogo per periodo
- Gestione straordinari negativi (sottoorario)

#### 📊 Analisi Carichi di Lavoro
4 algoritmi di analisi automatica:
1. **Overtime Check** - Rileva straordinari eccessivi (10h warning, 15h critical)
2. **Consecutive Days** - Rileva troppi giorni consecutivi (6 warning, 10 critical)
3. **Weekend Work** - Rileva lavoro weekend ripetuto
4. **Undertime Check** - Rileva ore insufficienti (< 80%)

Alert con severità (info, warning, critical) e sistema di acknowledgment.

### API HR Module

Il modulo HR aggiunge **53 nuovi endpoint API**:

```
HR Settings:      3 endpoints
Work Schedules:  11 endpoints
Sites:            7 endpoints
Employee Groups:  8 endpoints
Vehicles:        12 endpoints
Overtime:         7 endpoints
Workload:         5 endpoints
```

### Database HR Module

Il modulo HR aggiunge **11 nuove tabelle** al database:
- HRSettings (singleton configurazione)
- WorkSchedule + WorkScheduleRule
- Site + UserSite
- EmployeeGroup + UserGroup
- Vehicle + VehicleAssignment
- OvertimeRecord
- WorkloadAlert

### Quick Start HR Module

```bash
# 1. Leggi la documentazione completa
cat DEPLOYMENT_GUIDE.md
cat QUICK_START.md

# 2. Avvia backend e abilita HR
POST /api/hr-settings/toggle

# 3. Configura orari di lavoro
POST /api/work-schedules

# 4. Sistema calcolerà straordinari automaticamente
POST /api/overtime/calculate/batch
```

📖 **Documentazione Completa HR:**
- [**DEPLOYMENT_GUIDE.md**](./DEPLOYMENT_GUIDE.md) - Setup e deployment HR Module
- [**QUICK_START.md**](./QUICK_START.md) - Test rapido HR Module
- [**HR_MODULE_DESIGN.md**](./HR_MODULE_DESIGN.md) - Design tecnico completo
- [**HR_MODULE_PHASE1_COMPLETE.md**](./HR_MODULE_PHASE1_COMPLETE.md) - Report completamento

---

## Quick Start

### Prerequisiti

Assicurati di avere installato:
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/)
- [MySQL 8.0+](https://dev.mysql.com/downloads/mysql/)

### 1. Setup Database

```sql
CREATE DATABASE BadgeSystemDB;
```

### 2. Configurazione Backend

```bash
cd BadgeSystem.API

# Modifica appsettings.json con le tue credenziali MySQL
# "Server=localhost;Database=BadgeSystemDB;User=root;Password=your_password;"

# Ripristina pacchetti
dotnet restore

# Avvia il backend
dotnet run
```

Il backend sarà su: **http://localhost:5000**
Swagger UI: **http://localhost:5000**

### 3. Configurazione Frontend

```bash
cd badge-system-frontend

# Installa dipendenze
npm install

# Avvia il frontend
npm run dev
```

Il frontend sarà su: **http://localhost:5173**

### 4. Login

Accedi con uno degli utenti di test:

| Username | Password | Ruolo |
|----------|----------|-------|
| admin | admin123 | Admin |
| manager | manager123 | Manager |
| employee | employee123 | Employee |

## Documentazione Completa

### Guide per Utenti
- 📖 [**USER_GUIDE.md**](./USER_GUIDE.md) - Guida completa per utenti finali (Admin, Manager, Employee)
- 🎯 [**QUICK_REFERENCE.md**](./QUICK_REFERENCE.md) - Riferimento rapido con comandi e URLs
- 🔖 [**TIMBRATURA_GUIDE.md**](./TIMBRATURA_GUIDE.md) - Dettagli sulle 3 modalità di timbratura

### Guide Tecniche
- 🔧 [**INSTALLATION.md**](./INSTALLATION.md) - Installazione dettagliata step-by-step
- 📋 [**PROJECT_COMPLETION.md**](./PROJECT_COMPLETION.md) - Report completo progetto e deployment
- 🌐 [Backend README](./BadgeSystem.API/README.md) - Guida API backend
- ⚛️ [Frontend README](./badge-system-frontend/README.md) - Guida sviluppo frontend

## Struttura Database

### Tabelle Principali

**Users**
- Informazioni utente
- Badge virtuale (codice univoco)
- Ruolo e reparto

**Departments**
- Gestione reparti
- Manager assegnato

**PhysicalBadges**
- Badge fisici associati agli utenti

**TimeEntries**
- Log di tutte le timbrature
- Tipo (Entry/Exit)
- Badge utilizzato
- Geolocalizzazione (opzionale)

**WorkSessions**
- Sessioni di lavoro calcolate
- Entrata, uscita, durata

## API Endpoints

### Autenticazione
```
POST /api/auth/login
GET  /api/auth/me
```

### Utenti
```
GET    /api/users
POST   /api/users
PUT    /api/users/{id}
DELETE /api/users/{id}
GET    /api/users/{id}/qrcode
```

### Reparti
```
GET    /api/departments
POST   /api/departments
PUT    /api/departments/{id}
DELETE /api/departments/{id}
```

### Timbrature
```
POST /api/timeentries
GET  /api/timeentries/my
GET  /api/timeentries/my/last
GET  /api/timeentries/my/sessions
```

### Statistiche
```
GET /api/statistics/dashboard
GET /api/statistics/department/{id}
GET /api/statistics/present
GET /api/statistics/absent
```

## Sicurezza

- Password hashate con **BCrypt**
- Autenticazione tramite **JWT** (token di 24 ore)
- Validazione input lato server
- CORS configurato
- Rate limiting (raccomandato per produzione)

## Testing

### Test Backend
```bash
cd BadgeSystem.API
dotnet test
```

### Test Frontend
```bash
cd badge-system-frontend
npm test
```

### Test API con Swagger
1. Vai su http://localhost:5000
2. Clicca "Authorize"
3. Inserisci il token JWT dopo il login
4. Testa gli endpoint

## Deployment

### Backend
```bash
cd BadgeSystem.API
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd badge-system-frontend
npm run build
```

I file statici saranno in `badge-system-frontend/dist/`

### Configurazione Produzione

1. **Database**: Usa una connection string sicura
2. **JWT**: Cambia `SecretKey` in `appsettings.json`
3. **CORS**: Configura domini production
4. **HTTPS**: Abilita certificati SSL
5. **Logging**: Configura log level appropriato

## Stato Progetto

### ✅ Completato v1.1 - HR Module (Gennaio 2025)

**Backend HR Module:**
- [x] 11 nuove tabelle database (HRSettings, WorkSchedule, Site, EmployeeGroup, Vehicle, etc.)
- [x] 53 nuovi endpoint API
- [x] 7 nuovi servizi (HRSettingsService, WorkScheduleService, etc.)
- [x] 7 nuovi controller
- [x] Calcolo automatico straordinari con algoritmo intelligente
- [x] 4 algoritmi analisi carichi di lavoro
- [x] Sistema alert con severità (info, warning, critical)
- [x] Workflow approvazione straordinari
- [x] Gestione orari lavoro con regole per giorno
- [x] Gestione sedi con GPS e assegnazioni
- [x] Gestione gruppi dipendenti con ruoli
- [x] Gestione parco mezzi con stati e manutenzione
- [x] Storico completo per tutte le entità

**Documentazione HR:**
- [x] HR_MODULE_DESIGN.md
- [x] HR_MODULE_PHASE1_COMPLETE.md
- [x] DEPLOYMENT_GUIDE.md
- [x] QUICK_START.md
- [x] README aggiornati con sezione HR

### ✅ Completato v1.0 - Base System (Ottobre 2025)

**Backend:**
- [x] API REST completa .NET 9
- [x] Autenticazione JWT sicura
- [x] Sistema badge multiplo (Virtual, QR, NFC)
- [x] Gestione utenti e reparti
- [x] Timbrature con auto-determinazione
- [x] Calcolo work sessions
- [x] Statistiche per ruolo
- [x] API scan unificata

**Frontend:**
- [x] React 18 con Vite
- [x] Dashboard Admin (CRUD utenti/reparti, timbrature)
- [x] Dashboard Manager (team, presenze, grafici)
- [x] Dashboard Employee (timbratura, storico, statistiche)
- [x] Scanner QR Code con html5-qrcode
- [x] Lettore NFC con Web NFC API
- [x] Grafici con Recharts (Line, Bar, Pie)
- [x] Export CSV timbrature
- [x] Download badge QR
- [x] Responsive design

**Documentazione Base:**
- [x] README completo
- [x] INSTALLATION.md
- [x] USER_GUIDE.md
- [x] TIMBRATURA_GUIDE.md
- [x] PROJECT_COMPLETION.md
- [x] QUICK_REFERENCE.md

### 🚀 Roadmap Future

**Fase 2 - Frontend HR Module (Next):**
- [ ] Dashboard HR per Admin
- [ ] Interfaccia gestione orari di lavoro
- [ ] Interfaccia gestione sedi e gruppi
- [ ] Interfaccia gestione veicoli
- [ ] Dashboard visualizzazione straordinari
- [ ] Dashboard analisi carichi di lavoro
- [ ] Grafici e report HR

**Fase 3 - Sistema Richieste (Future):**
- [ ] Gestione ferie con approvazione
- [ ] Gestione permessi
- [ ] Prenotazione veicoli
- [ ] Calendario assenze
- [ ] Notifiche push (timbratura dimenticata)
- [ ] Report mensili automatici

**Priority Media:**
- [ ] PWA per installazione mobile
- [ ] Dark mode
- [ ] Multi-language support (EN, IT)
- [ ] Gestione turni
- [ ] App mobile (React Native)

**Priority Bassa:**
- [ ] Integrazione HR systems esterni
- [ ] Facial recognition
- [ ] Geofencing avanzato (GPS)
- [ ] Slack/Teams integration
- [ ] Dashboard personalizzabili

## Contribuire

1. Fork del repository
2. Crea un branch per la feature (`git checkout -b feature/NomeFeature`)
3. Commit delle modifiche (`git commit -m 'Aggiungi NomeFeature'`)
4. Push al branch (`git push origin feature/NomeFeature`)
5. Apri una Pull Request

## Troubleshooting

### Backend non si avvia
- Verifica che MySQL sia in esecuzione
- Controlla la connection string in `appsettings.json`
- Verifica che la porta 5000 sia libera

### Frontend non si connette al backend
- Verifica che il backend sia in esecuzione su http://localhost:5000
- Controlla la console del browser per errori CORS
- Verifica l'URL in `src/services/api.js`

### Errore di autenticazione
- Verifica che il token JWT sia valido
- Controlla la `SecretKey` in `appsettings.json`
- Rieffettua il login se il token è scaduto

### Database vuoto
- Al primo avvio, il database viene popolato automaticamente con utenti di test
- Se non funziona, controlla i log del backend

## Supporto

Per problemi, domande o suggerimenti:
- Apri una Issue su GitHub
- Consulta la documentazione API su Swagger
- Controlla i log dell'applicazione

---

## Caratteristiche Distintive

### 🎯 Sistema Badge Versatile
SmartTimbra supporta **3 modalità di timbratura** differenti per adattarsi a ogni scenario operativo:
- Badge virtuale per autonomia dipendente
- Scanner QR per ingressi controllati
- Lettore NFC per massima velocità

### 🧠 Intelligenza Automatica
Il sistema **determina automaticamente** se una timbratura è un'entrata o un'uscita, eliminando la necessità di selezione manuale e riducendo gli errori.

### 📊 Visualizzazioni Avanzate
Dashboard dedicate per ogni ruolo con **grafici interattivi** (Recharts) per analisi immediate delle presenze e produttività.

### 🔒 Sicurezza Enterprise
- Password hashate con BCrypt
- Autenticazione JWT
- Role-based access control
- Validazione input completa

### 📱 User Experience Moderna
- Interfaccia responsive (desktop/tablet/mobile)
- Design pulito e intuitivo
- Feedback visivi immediati
- Export dati in un click

---

## Versione e Stato

**Versione Corrente:** 1.1 (HR Module)
**Data Release v1.1:** Gennaio 2025
**Data Release v1.0:** Ottobre 2025
**Stato:** ✅ Production Ready (Backend v1.1 + Frontend v1.0)
**Licenza:** MIT

### Stato Implementazione

**✅ Backend v1.1 - Completo**
- Sistema base (timbrature, utenti, reparti, statistiche)
- Modulo HR (orari, sedi, gruppi, veicoli, straordinari, workload)
- 53 nuovi endpoint API
- 11 nuove tabelle database
- Pronto per deployment produzione

**✅ Frontend v1.0 - Completo**
- Dashboard Admin, Manager, Employee
- Scanner QR e NFC
- Statistiche e grafici
- Export dati
- Pronto per deployment produzione

**⏳ Frontend v1.1 HR - Da Implementare**
- Dashboard e interfacce per nuove funzionalità HR
- Pianificato come Fase 2

Il **backend v1.1** è completo e pronto per il deployment. Il frontend attualmente supporta le funzionalità base (v1.0). Le nuove funzionalità HR sono accessibili via API e Swagger, in attesa dell'implementazione delle interfacce frontend (Fase 2).

## Licenza

Questo progetto è rilasciato sotto licenza MIT.

## Autori

Sviluppato con Claude Code

---

**SmartTimbra** - Gestione Presenze Semplice, Intelligente ed Efficace
*"La soluzione moderna per il controllo presenze aziendale"*
