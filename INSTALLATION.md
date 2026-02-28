# SmartTimbra - Guida Installazione Completa

## Prerequisiti

### Software Richiesto
- **MySQL 8.0+** - [Download](https://dev.mysql.com/downloads/mysql/)
- **.NET 9 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **Git** - [Download](https://git-scm.com/)

### Browser Consigliati
- **Chrome** (consigliato per tutte le funzionalità)
- Edge, Firefox, Safari (Scanner QR funziona, NFC no)

---

## Passo 1: Setup Database MySQL

### Windows
```cmd
# Avvia MySQL dalla riga di comando o MySQL Workbench
mysql -u root -p

# Crea il database
CREATE DATABASE BadgeSystemDB;

# Verifica
SHOW DATABASES;
```

### Linux/Mac
```bash
# Avvia MySQL
sudo mysql -u root -p

# Crea il database
CREATE DATABASE BadgeSystemDB;
```

---

## Passo 2: Clone del Repository

```bash
cd C:\Repos  # O la tua directory preferita
git clone <repository-url> SmartTimbra
cd SmartTimbra
```

---

## Passo 3: Configurazione Backend

### 1. Modifica Connection String

Apri `BadgeSystem.API/appsettings.json` e modifica:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BadgeSystemDB;User=root;Password=TUA_PASSWORD_QUI;"
  }
}
```

### 2. Installa Dipendenze

```bash
cd BadgeSystem.API
dotnet restore
```

### 3. Avvia il Backend

```bash
dotnet run
```

✅ Il backend sarà disponibile su:
- API: `http://localhost:5000`
- Swagger: `http://localhost:5000` (root)

### 4. Verifica Seeding Automatico

Al primo avvio, il database viene popolato automaticamente con:

**Utenti di test:**
- Admin: `admin` / `admin123`
- Manager: `manager` / `manager123`
- Employee: `employee` / `employee123`

**Reparto:** IT Department

Controlla i log per confermare:
```
[INFO] Initial data seeded successfully!
[INFO] Admin credentials - Username: admin, Password: admin123
```

---

## Passo 4: Configurazione Frontend

### 1. Installa Dipendenze

```bash
cd badge-system-frontend
npm install
```

### 2. Installa Libreria Scanner QR

```bash
npm install html5-qrcode
```

### 3. Verifica Configurazione API

Il frontend è già configurato per `http://localhost:5000/api`.

Se il tuo backend usa una porta diversa, modifica `src/services/api.js`:

```javascript
const API_BASE_URL = 'http://localhost:YOUR_PORT/api';
```

### 4. Avvia il Frontend

```bash
npm run dev
```

✅ Il frontend sarà disponibile su: `http://localhost:5173`

---

## Passo 5: Test del Sistema

### 1. Test Login
```
1. Apri http://localhost:5173
2. Login con: employee / employee123
3. ✓ Dovresti vedere la dashboard dipendente
```

### 2. Test Badge Virtuale
```
1. Nella dashboard, clicca "Timbra Entrata"
2. ✓ Dovresti vedere conferma timbratura
3. Lo stato cambia in "SEI IN SEDE"
```

### 3. Test Scanner QR
```
1. Clicca su "Modalità Lettore" nel menu
2. Seleziona "QR Code"
3. Clicca "Avvia Scanner"
4. Concedi permessi alla webcam
5. Mostra il tuo badge virtuale (vai alla dashboard employee)
6. ✓ Il sistema dovrebbe registrare la timbratura
```

### 4. Test NFC (Solo Android)
```
1. Apri l'app su Chrome Android
2. Vai su "Modalità Lettore"
3. Seleziona "NFC"
4. Avvicina un tag NFC al dispositivo
5. ✓ Se compatibile, registra la timbratura
```

---

## Troubleshooting

### Backend non si avvia

**Problema**: `Unable to connect to MySQL server`
```bash
Soluzione:
1. Verifica che MySQL sia in esecuzione
2. Controlla username/password in appsettings.json
3. Verifica che il database BadgeSystemDB esista
```

**Problema**: `Port 5000 already in use`
```bash
Soluzione: Usa porta diversa
dotnet run --urls="http://localhost:5500"

Poi aggiorna frontend src/services/api.js
```

### Frontend non si connette

**Problema**: Errore CORS
```bash
Soluzione: Verifica che nel backend appsettings.json ci sia:
"Cors": {
  "AllowedOrigins": ["http://localhost:5173"]
}
```

**Problema**: 401 Unauthorized
```bash
Soluzione: Token scaduto, rifai il login
```

### Scanner QR non funziona

**Problema**: Camera permission denied
```bash
Soluzione:
1. Vai nelle impostazioni del browser
2. Consenti accesso alla webcam per localhost
3. Ricarica la pagina
```

**Problema**: html5-qrcode not found
```bash
Soluzione:
cd badge-system-frontend
npm install html5-qrcode
```

### NFC non funziona

**Problema**: NFC non supportato
```bash
Soluzione: Web NFC funziona SOLO su:
- Chrome per Android
- NFC abilitato nelle impostazioni del telefono
- Permessi NFC concessi
```

---

## Configurazione Produzione

### 1. Database
```sql
-- Usa credenziali sicure
CREATE USER 'badgesystem'@'localhost' IDENTIFIED BY 'STRONG_PASSWORD_HERE';
GRANT ALL PRIVILEGES ON BadgeSystemDB.* TO 'badgesystem'@'localhost';
FLUSH PRIVILEGES;
```

### 2. Backend
```json
// appsettings.Production.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=production-server;Database=BadgeSystemDB;User=badgesystem;Password=STRONG_PASSWORD;"
  },
  "JwtSettings": {
    "SecretKey": "GENERA_CHIAVE_SICURA_ALMENO_32_CARATTERI_QUI",
    "ExpiresInMinutes": "480"
  }
}
```

**Build backend:**
```bash
dotnet publish -c Release -o ./publish
```

### 3. Frontend
```bash
# Build per produzione
npm run build

# I file saranno in dist/
# Deploy su nginx/apache/IIS
```

**Configura URL produzione:**
```javascript
// src/services/api.js
const API_BASE_URL = 'https://your-domain.com/api';
```

### 4. HTTPS
```bash
# Genera certificato SSL
# Configura in Program.cs o reverse proxy (nginx)
```

---

## Struttura Finale Progetto

```
SmartTimbra/
├── BadgeSystem.API/              # Backend .NET 9 ✅
│   ├── Controllers/              # 6 controller (Auth, Users, Departments, TimeEntries, Statistics, Badges)
│   ├── Services/                 # 6 servizi business logic
│   ├── Models/                   # Entità, DTOs, Requests
│   ├── Data/                     # DbContext + EF Core
│   ├── Middleware/               # JWT middleware
│   ├── Utils/                    # Badge + JWT helpers
│   └── logs/                     # File log (auto-creato)
│
├── badge-system-frontend/        # Frontend React ✅
│   ├── src/
│   │   ├── components/
│   │   │   ├── Auth/            # Login, Protected Routes
│   │   │   ├── Employee/        # TimeEntry, BadgeCard, Dashboard
│   │   │   ├── Scanner/         # QRScanner, NFCScanner, ReaderMode ✅
│   │   │   └── Common/          # Layout, Navbar
│   │   ├── services/            # API clients (auth, users, timeentries, badges)
│   │   ├── context/             # AuthContext
│   │   └── utils/               # Date helpers
│   └── node_modules/            # Dipendenze npm
│
├── README.md                     # Guida principale
├── INSTALLATION.md              # Questa guida
└── TIMBRATURA_GUIDE.md          # Guida modalità timbratura ✅
```

---

## Funzionalità Implementate ✅

### Backend
- ✅ Autenticazione JWT completa
- ✅ CRUD utenti con ruoli (Admin/Manager/Employee)
- ✅ CRUD reparti
- ✅ Sistema timbrature con prevenzione duplicati
- ✅ Calcolo automatico sessioni lavoro
- ✅ Gestione badge fisici (API)
- ✅ **Scansione automatica con determinazione entry/exit**
- ✅ Statistiche e dashboard
- ✅ Swagger UI per test API

### Frontend
- ✅ Login e autenticazione JWT
- ✅ Protected routes per ruoli
- ✅ **Dashboard Employee con timbratura**
- ✅ **Badge virtuale con QR code**
- ✅ **Scanner QR con webcam** 📷
- ✅ **Lettore NFC per badge fisici** 📱
- ✅ Layout responsive con navbar dinamica
- ✅ Gestione errori e feedback utente

---

## Prossimi Passi (Opzionale)

### Admin Dashboard
- [ ] Gestione utenti (CRUD UI)
- [ ] Gestione reparti (CRUD UI)
- [ ] Visualizzazione tutte le timbrature
- [ ] Assegnazione badge fisici agli utenti
- [ ] Export dati CSV/Excel

### Manager Dashboard
- [ ] Visualizzazione team
- [ ] Presenze del giorno
- [ ] Statistiche reparto
- [ ] Storico team

### Employee
- [ ] Storico personale timbrature
- [ ] Calendario presenze
- [ ] Statistiche ore lavorate

---

## Supporto

### Documentazione
- **README.md**: Panoramica generale
- **TIMBRATURA_GUIDE.md**: Guida completa modalità timbratura
- **BadgeSystem.API/README.md**: Documentazione API backend
- **badge-system-frontend/README.md**: Documentazione frontend

### Swagger API
Accedi a `http://localhost:5000` per:
- Testare gli endpoint
- Vedere la documentazione completa
- Provare le chiamate con autenticazione

### Log
- Backend: `BadgeSystem.API/logs/log-YYYYMMDD.txt`
- Frontend: Console browser (F12)

---

## Credenziali di Test

| Username | Password | Ruolo | Badge Code |
|----------|----------|-------|------------|
| admin | admin123 | Admin | BADGE-XXXXXXXX |
| manager | manager123 | Manager | BADGE-YYYYYYYY |
| employee | employee123 | Employee | BADGE-ZZZZZZZZ |

---

## Checklist Finale

Prima di iniziare a usare il sistema:

- [ ] MySQL installato e in esecuzione
- [ ] Database BadgeSystemDB creato
- [ ] Backend avviato su http://localhost:5000
- [ ] Frontend avviato su http://localhost:5173
- [ ] Utenti di test creati (verifica login)
- [ ] Test timbratura badge virtuale OK
- [ ] Test scanner QR OK (se necessario)
- [ ] Test NFC OK (se hai Android)

---

**SmartTimbra** - Installazione Completa ✅

Buon lavoro! 🚀
