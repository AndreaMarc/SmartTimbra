# Badge System API - Backend .NET 9

API REST per il sistema di rilevazione presenze dipendenti.

## Prerequisiti

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [MySQL Server 8.0+](https://dev.mysql.com/downloads/mysql/)
- Un editor di codice (Visual Studio, VS Code, Rider)

## Configurazione Database

1. **Installa MySQL** (se non già installato)

2. **Crea il database**:
```sql
CREATE DATABASE BadgeSystemDB;
```

3. **Configura la connection string** in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=BadgeSystemDB;User=root;Password=your_mysql_password;"
}
```

Sostituisci `your_mysql_password` con la tua password MySQL.

## Installazione Pacchetti

```bash
cd BadgeSystem.API
dotnet restore
```

## Avvio dell'Applicazione

```bash
dotnet run
```

L'API sarà disponibile su:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger UI**: http://localhost:5000 (root)

## Database Seeding

Al primo avvio, il database verrà creato automaticamente e popolato con:

### Utenti di Test

| Username | Password | Ruolo | Email |
|----------|----------|-------|-------|
| admin | admin123 | Admin | admin@badgesystem.com |
| manager | manager123 | Manager | manager@badgesystem.com |
| employee | employee123 | Employee | employee@badgesystem.com |

### Reparto di Test
- **IT Department** con manager assegnato

## Struttura API

### Autenticazione
- `POST /api/auth/login` - Login utente
- `GET /api/auth/me` - Ottieni utente corrente

### Utenti
- `GET /api/users` - Lista utenti (Admin)
- `GET /api/users/{id}` - Dettagli utente
- `POST /api/users` - Crea utente (Admin)
- `PUT /api/users/{id}` - Aggiorna utente
- `DELETE /api/users/{id}` - Elimina utente (Admin)
- `GET /api/users/{id}/qrcode` - Ottieni QR code badge
- `GET /api/users/department/{departmentId}` - Utenti per reparto

### Reparti
- `GET /api/departments` - Lista reparti
- `GET /api/departments/{id}` - Dettagli reparto
- `POST /api/departments` - Crea reparto (Admin)
- `PUT /api/departments/{id}` - Aggiorna reparto (Admin)
- `DELETE /api/departments/{id}` - Elimina reparto (Admin)

### Timbrature
- `POST /api/timeentries` - Crea timbratura
- `POST /api/timeentries/scan` - Scansiona badge
- `GET /api/timeentries/my` - Le mie timbrature
- `GET /api/timeentries/my/last` - Ultima timbratura
- `GET /api/timeentries/user/{userId}` - Timbrature utente
- `GET /api/timeentries` - Tutte le timbrature (Admin)
- `GET /api/timeentries/my/sessions` - Le mie sessioni
- `GET /api/timeentries/user/{userId}/sessions` - Sessioni utente

### Statistiche
- `GET /api/statistics/dashboard` - Statistiche dashboard (Admin)
- `GET /api/statistics/department/{departmentId}` - Statistiche reparto
- `GET /api/statistics/present` - Dipendenti presenti
- `GET /api/statistics/absent` - Dipendenti assenti

---

## 🆕 Modulo HR (v1.1)

Il **Modulo HR** è una funzionalità avanzata che può essere abilitata/disabilitata dalle impostazioni. Include:

### Funzionalità Principali
✅ **Orari di Lavoro** - Definisci orari per giorno della settimana per ogni dipendente
✅ **Sedi Aziendali** - Gestisci sedi con GPS e assegna dipendenti
✅ **Gruppi Dipendenti** - Organizza dipendenti in gruppi con ruoli
✅ **Parco Mezzi** - Gestisci veicoli aziendali e assegnazioni
✅ **Straordinari Automatici** - Calcolo automatico confrontando orario vs timbrature
✅ **Analisi Carichi Lavoro** - 4 algoritmi di analisi automatica con alert

### HR Settings (3 endpoints)
- `GET /api/hr-settings` - Ottieni impostazioni HR
- `PUT /api/hr-settings` - Aggiorna impostazioni HR (Admin)
- `POST /api/hr-settings/toggle` - Abilita/Disabilita modulo (Admin)

### Work Schedules (11 endpoints)
- `GET /api/work-schedules` - Lista orari di lavoro
- `POST /api/work-schedules` - Crea orario (Admin)
- `GET /api/work-schedules/{id}` - Dettaglio orario
- `PUT /api/work-schedules/{id}` - Modifica orario (Admin)
- `DELETE /api/work-schedules/{id}` - Elimina orario (Admin)
- `GET /api/work-schedules/user/{userId}` - Orari per utente
- `GET /api/work-schedules/active/{userId}` - Orario attivo
- `POST /api/work-schedules/{id}/activate` - Attiva orario (Admin)
- `POST /api/work-schedules/{id}/deactivate` - Disattiva orario (Admin)
- `GET /api/work-schedules/{id}/history` - Storico orario
- `GET /api/work-schedules/user/{userId}/history` - Storico utente

### Sites (7 endpoints)
- `GET /api/sites` - Lista sedi
- `POST /api/sites` - Crea sede (Admin)
- `GET /api/sites/{id}` - Dettaglio sede
- `PUT /api/sites/{id}` - Modifica sede (Admin)
- `DELETE /api/sites/{id}` - Elimina sede (Admin)
- `POST /api/sites/{id}/assign-users` - Assegna utenti (Admin/Manager)
- `POST /api/sites/{id}/remove-users` - Rimuovi utenti (Admin/Manager)

### Employee Groups (8 endpoints)
- `GET /api/employee-groups` - Lista gruppi
- `POST /api/employee-groups` - Crea gruppo (Admin)
- `GET /api/employee-groups/{id}` - Dettaglio gruppo
- `PUT /api/employee-groups/{id}` - Modifica gruppo (Admin)
- `DELETE /api/employee-groups/{id}` - Elimina gruppo (Admin)
- `POST /api/employee-groups/{id}/add-members` - Aggiungi membri (Admin/Manager)
- `POST /api/employee-groups/{id}/remove-members` - Rimuovi membri (Admin/Manager)
- `PUT /api/employee-groups/{id}/members/{userId}/role` - Cambia ruolo (Admin)

### Vehicles (12 endpoints)
- `GET /api/vehicles` - Lista veicoli
- `POST /api/vehicles` - Crea veicolo (Admin)
- `GET /api/vehicles/{id}` - Dettaglio veicolo
- `PUT /api/vehicles/{id}` - Modifica veicolo (Admin)
- `DELETE /api/vehicles/{id}` - Elimina veicolo (Admin)
- `GET /api/vehicles/available` - Veicoli disponibili
- `GET /api/vehicles/{id}/history` - Storico veicolo
- `POST /api/vehicles/{id}/assign` - Assegna veicolo (Admin/Manager)
- `POST /api/vehicles/{id}/return` - Restituisci veicolo (Admin/Manager)
- `PUT /api/vehicles/{id}/maintenance` - Imposta manutenzione (Admin)
- `GET /api/vehicles/user/{userId}/history` - Storico utente

### Overtime (7 endpoints)
- `POST /api/overtime/calculate` - Calcola straordinari (Admin/Manager)
- `POST /api/overtime/calculate/batch` - Calcolo batch (Admin/Manager)
- `GET /api/overtime/user/{userId}` - Straordinari utente
- `GET /api/overtime/department/{deptId}` - Straordinari reparto (Admin/Manager)
- `GET /api/overtime/pending-approval` - In attesa approvazione (Admin/Manager)
- `POST /api/overtime/approve` - Approva straordinari (Admin/Manager)
- `GET /api/overtime/summary` - Riepilogo straordinari (Admin/Manager)

### Workload Analysis (5 endpoints)
- `GET /api/workload/alerts` - Lista alert (Admin/Manager)
- `GET /api/workload/alerts/user/{userId}` - Alert utente (Admin/Manager)
- `POST /api/workload/alerts/acknowledge` - Prendi in carico alert (Admin/Manager)
- `POST /api/workload/analyze` - Analizza carichi lavoro (Admin/Manager)
- `GET /api/workload/dashboard` - Dashboard carichi (Admin/Manager)

**Totale nuovi endpoint HR:** 53

### Algoritmi di Analisi Automatica
1. **Overtime Check** - Rileva straordinari eccessivi (10h warning, 15h critical)
2. **Consecutive Days** - Rileva troppi giorni consecutivi (6 warning, 10 critical)
3. **Weekend Work** - Rileva lavoro weekend ripetuto (2+ consecutivi)
4. **Undertime Check** - Rileva ore lavorate insufficienti (< 80%)

### Quick Start HR Module

```bash
# 1. Abilita modulo
curl -X POST http://localhost:5000/api/hr-settings/toggle \
  -H "Authorization: Bearer TOKEN"

# 2. Crea orario di lavoro
curl -X POST http://localhost:5000/api/work-schedules \
  -H "Authorization: Bearer TOKEN" \
  -H "Content-Type: application/json" \
  -d '{...}'

# 3. Calcola straordinari
curl -X POST http://localhost:5000/api/overtime/calculate \
  -H "Authorization: Bearer TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"userId":3,"date":"2025-01-27"}'
```

📖 **Documentazione completa:** Vedi `DEPLOYMENT_GUIDE.md` e `QUICK_START.md`

---

## Autenticazione JWT

Tutte le API (eccetto login) richiedono autenticazione JWT.

### Esempio Request con JWT

```http
GET /api/auth/me HTTP/1.1
Host: localhost:5000
Authorization: Bearer <your_jwt_token>
```

### Test con Swagger

1. Apri http://localhost:5000
2. Clicca su "Authorize" (lucchetto in alto a destra)
3. Inserisci: `Bearer <token>` (ottieni il token dal login)
4. Clicca "Authorize"

## Configurazione JWT

In `appsettings.json`:

```json
"JwtSettings": {
  "SecretKey": "YourSuperSecretKeyForJWTTokenGeneration123456789",
  "Issuer": "BadgeSystemAPI",
  "Audience": "BadgeSystemClient",
  "ExpiresInMinutes": "1440"
}
```

⚠️ **IMPORTANTE**: Cambia `SecretKey` in produzione con una chiave sicura!

## CORS

Il backend è configurato per accettare richieste da:
- http://localhost:5173 (Vite React default)
- http://localhost:3000 (Create React App default)

Modifica in `appsettings.json` se necessario:

```json
"Cors": {
  "AllowedOrigins": ["http://localhost:5173", "http://localhost:3000"]
}
```

## Logging

I log vengono salvati in:
- Console
- File `logs/log-YYYYMMDD.txt` (rotazione giornaliera)

## Migrazioni Database (Opzionale)

Se vuoi usare le migrazioni EF Core invece di `EnsureCreated()`:

```bash
# Installa tool EF Core
dotnet tool install --global dotnet-ef

# Crea migrazione iniziale
dotnet ef migrations add InitialCreate

# Applica migrazione
dotnet ef database update
```

## Build per Produzione

```bash
dotnet build -c Release
dotnet publish -c Release -o ./publish
```

## Troubleshooting

### Errore: "Unable to connect to MySQL server"
- Verifica che MySQL sia in esecuzione
- Controlla connection string in `appsettings.json`
- Verifica username e password

### Errore: "Access denied for user"
- Controlla le credenziali MySQL
- Assicurati che l'utente abbia i permessi sul database

### Porta già in uso
Modifica le porte in `Properties/launchSettings.json` o usa:
```bash
dotnet run --urls="http://localhost:5500;https://localhost:5501"
```

## Tecnologie Utilizzate

- **.NET 9** - Framework
- **Entity Framework Core 9** - ORM
- **MySQL** - Database
- **JWT** - Autenticazione
- **BCrypt** - Hash password
- **Serilog** - Logging
- **Swagger/OpenAPI** - Documentazione API
- **QRCoder** - Generazione QR code

## Struttura Progetto

```
BadgeSystem.API/
├── Controllers/         # Endpoint API
├── Services/           # Business logic
├── Models/
│   ├── Entities/       # Modelli database
│   ├── DTOs/          # Data Transfer Objects
│   └── Requests/      # Request models
├── Data/              # DbContext e configurazione EF
├── Middleware/        # JWT middleware
├── Utils/             # Helper e utility
├── logs/              # File di log
├── appsettings.json   # Configurazione
└── Program.cs         # Entry point
```

## Versioni

### v1.1 (Gennaio 2025) - HR Module ✨
- ✅ Modulo HR attivabile/disattivabile
- ✅ Orari di lavoro personalizzati per dipendente
- ✅ Gestione sedi aziendali con GPS
- ✅ Gruppi dipendenti con ruoli
- ✅ Parco mezzi aziendale
- ✅ Calcolo automatico straordinari
- ✅ Analisi carichi di lavoro con 4 algoritmi
- ✅ 53 nuovi endpoint API
- ✅ 11 nuove tabelle database

### v1.0 (Gennaio 2025) - Base System
- Sistema di rilevazione presenze
- 3 modalità timbratura (Virtual Badge, QR, NFC)
- 3 ruoli utente (Admin, Manager, Employee)
- Autenticazione JWT
- Dashboard statistiche

## Prossimi Passi

### Per testare il sistema base:
1. Testa le API con Swagger
2. Verifica login con utenti di test
3. Prova le timbrature

### Per testare l'HR Module:
1. Leggi `DEPLOYMENT_GUIDE.md` per setup completo
2. Usa `QUICK_START.md` per test rapido
3. Abilita HR Module via API
4. Configura orari di lavoro
5. Testa calcolo straordinari

### Sviluppo futuro:
- **Fase 2:** Frontend React per HR Module
- **Fase 3:** Sistema richieste ferie/permessi
- **Fase 4:** Prenotazione veicoli
- **Fase 5:** Calendario assenze

## Supporto

Per problemi o domande, consulta la documentazione completa nel README principale del progetto.
