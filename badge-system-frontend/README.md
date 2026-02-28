# Badge System Frontend - React + Vite

Frontend React per il sistema di rilevazione presenze dipendenti.

## Prerequisiti

- [Node.js 18+](https://nodejs.org/)
- Backend API in esecuzione su http://localhost:5000

## Installazione

```bash
cd badge-system-frontend
npm install
```

## Configurazione

L'applicazione è configurata per connettersi al backend su `http://localhost:5000/api`.

Se il tuo backend è su un'altra porta, modifica `src/services/api.js`:

```javascript
const API_BASE_URL = 'http://localhost:YOUR_PORT/api';
```

## Avvio in Sviluppo

```bash
npm run dev
```

L'applicazione sarà disponibile su: **http://localhost:5173**

## Build per Produzione

```bash
npm run build
```

I file di produzione saranno nella cartella `dist/`.

## Struttura Progetto

```
src/
├── components/
│   ├── Auth/           # Login e autenticazione
│   ├── Employee/       # Interfaccia dipendente
│   ├── Admin/          # Interfaccia admin (da completare)
│   ├── Manager/        # Interfaccia manager (da completare)
│   ├── Common/         # Componenti comuni (Layout, Navbar)
│   └── Scanner/        # Lettore badge (da completare)
├── services/           # API services
├── context/            # React Context (Auth)
├── utils/              # Utility functions
├── App.jsx             # Componente principale
└── main.jsx            # Entry point
```

## Funzionalità Implementate

### Autenticazione
- Login con username e password
- Gestione token JWT
- Protected routes per ruoli

### Interfaccia Employee
- **Timbratura Entrata/Uscita**
  - Visualizzazione stato (in sede / fuori sede)
  - Orologio in tempo reale
  - Ultima timbratura registrata
  - Prevenzione timbrature duplicate

- **Badge Virtuale**
  - QR code personale
  - Informazioni badge
  - Visualizzazione dati utente

### Layout
- Navbar con menu dinamico basato sul ruolo
- Logout
- Responsive design

## Credenziali di Test

| Username | Password | Ruolo |
|----------|----------|-------|
| employee | employee123 | Employee |
| manager | manager123 | Manager |
| admin | admin123 | Admin |

## Routing

- `/` - Dashboard (varia in base al ruolo)
- `/login` - Pagina di login
- `/admin/*` - Area amministrazione (Solo Admin)
- `/manager/*` - Area manager (Manager e Admin)
- `/scanner` - Modalità lettore badge

## Tecnologie Utilizzate

- **React 18** - UI Framework
- **Vite** - Build tool
- **React Router** - Routing
- **Axios** - HTTP client
- **qrcode.react** - Generazione QR code
- **html5-qrcode** - Scansione QR code (da implementare)
- **date-fns** - Gestione date
- **Recharts** - Grafici (per statistiche future)

## Funzionalità da Completare

### Admin Dashboard
- [ ] Gestione utenti (CRUD)
- [ ] Gestione reparti (CRUD)
- [ ] Visualizzazione tutte le timbrature
- [ ] Statistiche generali
- [ ] Export dati

### Manager Dashboard
- [ ] Visualizzazione team
- [ ] Presenze del giorno
- [ ] Statistiche reparto
- [ ] Storico timbrature team

### Scanner
- [ ] Attivazione webcam
- [ ] Scansione QR code
- [ ] Registrazione timbratura per utente scansionato
- [ ] Feedback visivo

### Employee
- [ ] Storico personale timbrature
- [ ] Calendario presenze
- [ ] Statistiche personali

## Sviluppo

### Aggiungere nuove pagine

1. Crea il componente in `src/components/[Area]/`
2. Importa in `App.jsx`
3. Aggiungi la route con `ProtectedRoute` se necessario

### Chiamate API

Usa i servizi in `src/services/`:

```javascript
import { timeEntriesService } from '../services/timeentries';

const entries = await timeEntriesService.getMyTimeEntries();
```

### Autenticazione

Usa il Context:

```javascript
import { useAuth } from '../context/AuthContext';

const { user, isAdmin, logout } = useAuth();
```

## Troubleshooting

### Errore CORS
Assicurati che il backend abbia configurato CORS per `http://localhost:5173`

### Token scaduto
Il token JWT dura 24 ore. Dopo la scadenza, effettua nuovamente il login.

### Connessione al backend fallita
- Verifica che il backend sia in esecuzione su http://localhost:5000
- Controlla la console del browser per errori

## Prossimi Passi

1. Completare Admin Dashboard
2. Completare Manager Dashboard
3. Implementare Scanner con webcam
4. Aggiungere grafici e statistiche
5. Implementare storico e calendario
6. Ottimizzare per mobile (PWA)

## Supporto

Per problemi o domande, consulta la documentazione completa nel README principale del progetto.
