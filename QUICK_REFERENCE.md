# SmartTimbra - Quick Reference Card

## URLs di Accesso

| Servizio | URL | Nota |
|----------|-----|------|
| Frontend | http://localhost:5173 | Interfaccia utente |
| Backend API | http://localhost:5000 | Servizi REST |
| Swagger Docs | http://localhost:5000/swagger | Documentazione API |

---

## Credenziali Default

| Ruolo | Username | Password | Accesso |
|-------|----------|----------|---------|
| Admin | `admin` | `admin123` | Gestione completa sistema |
| Manager | `manager` | `manager123` | Monitoraggio team |
| Employee | `employee` | `employee123` | Timbratura personale |

**⚠️ IMPORTANTE: Cambiare password in produzione!**

---

## Comandi Rapidi

### Avvio Sistema

**Backend:**
```bash
cd BadgeSystem.API
dotnet run
```

**Frontend:**
```bash
cd badge-system-frontend
npm run dev
```

**Database (Prima Volta):**
```bash
cd BadgeSystem.API
dotnet ef database update
```

### Build Produzione

**Backend:**
```bash
dotnet publish -c Release -o ./publish
```

**Frontend:**
```bash
npm run build
# Output in: dist/
```

---

## Modalità Timbratura

| Modalità | Quando Usare | Device | Setup |
|----------|--------------|--------|-------|
| **Badge Virtuale** | Self-service al PC | Computer/Phone | Nessuno, già pronto |
| **Scanner QR** | Ingresso con tablet | Tablet/Phone + Camera | Vai su "Lettore" → QR |
| **Lettore NFC** | Badge fisico | Android + NFC | Vai su "Lettore" → NFC |

**Sistema Auto-Determina Entrata/Uscita**

---

## Struttura Menu per Ruolo

### Employee
- 🏠 Home (Dashboard)
- 📅 Storico
- 📷 Lettore

### Manager
- 🏠 Home (Dashboard)
- 👥 Team
- 📷 Lettore

### Admin
- 🏠 Home (Dashboard)
- 👤 Utenti
- 🏢 Reparti
- 🕐 Timbrature
- 📷 Lettore

---

## API Endpoints Principali

### Autenticazione
```
POST /api/auth/login
GET  /api/auth/me
```

### Timbrature
```
GET  /api/timeentries/my
POST /api/timeentries/scan
GET  /api/timeentries/worksessions/my
```

### Admin - Utenti
```
GET    /api/users
POST   /api/users
PUT    /api/users/{id}
DELETE /api/users/{id}
GET    /api/users/{id}/qr
```

### Admin - Reparti
```
GET    /api/departments
POST   /api/departments
PUT    /api/departments/{id}
DELETE /api/departments/{id}
```

---

## Files Configurazione

### Backend: `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=smarttimbra;User=root;Password=YOUR_PASSWORD;"
  },
  "Jwt": {
    "Secret": "YOUR_32_CHAR_SECRET_KEY_HERE",
    "ExpirationHours": 24
  }
}
```

### Frontend: `.env`
```env
VITE_API_BASE_URL=http://localhost:5000
```

---

## Troubleshooting Rapido

### Backend non parte
```bash
# Verifica MySQL sia attivo
mysql -u root -p

# Riapplica migrations
dotnet ef database update
```

### Frontend non si connette
1. Verifica backend sia running (http://localhost:5000)
2. Controlla `VITE_API_BASE_URL` in `.env`
3. Controlla console browser per errori CORS

### Scanner QR non funziona
1. Verifica permessi camera nel browser
2. Usa HTTPS o localhost
3. Prova fotocamera diversa (front/back)

### Scanner NFC non funziona
1. Verifica browser: solo Chrome Android
2. Verifica device ha chip NFC attivo
3. Controlla Android Settings → NFC abilitato

### Database errori
```bash
# Reset completo database (ATTENZIONE: cancella dati!)
dotnet ef database drop
dotnet ef database update
```

---

## Workflow Comune

### Setup Nuovo Dipendente (Admin)

1. Login come Admin
2. Vai su "Utenti" → "Nuovo Utente"
3. Compila form (nome, username, password, email, ruolo, reparto)
4. Salva
5. Clicca "Scarica Badge" → stampa e consegna
6. Comunica credenziali al dipendente

### Prima Timbratura Dipendente

**Opzione A - Badge Virtuale:**
1. Login con credenziali ricevute
2. Dashboard → "Timbra Entrata"
3. Fine

**Opzione B - Scanner QR:**
1. Tablet all'ingresso con SmartTimbra aperto su "Lettore"
2. Modalità QR attiva
3. Inquadra badge stampato
4. Fine

**Opzione C - NFC:**
1. Tablet Android all'ingresso su "Lettore" → NFC
2. Avvicina badge fisico
3. Fine

### Controllo Presenze Giornaliero (Manager)

1. Login come Manager
2. Dashboard mostra automaticamente:
   - Presenti oggi
   - Assenti
   - Timbrature recenti
3. Fine

### Export Mensile Timbrature (Admin)

1. Login come Admin
2. Vai su "Timbrature"
3. Imposta filtri:
   - Data Inizio: 01/MM/YYYY
   - Data Fine: 30/MM/YYYY
4. Clicca "Esporta CSV"
5. Apri con Excel
6. Fine

---

## Codici Errore Comuni

| Codice | Significato | Soluzione |
|--------|-------------|-----------|
| 401 | Non autenticato | Rifare login |
| 403 | Non autorizzato | Verifica ruolo utente |
| 404 | Risorsa non trovata | Verifica ID/URL |
| 409 | Duplicato | Badge code già esistente |
| 500 | Errore server | Controlla logs backend |

---

## Performance Tips

### Backend
- Connection string: `Pooling=true;Min Pool Size=5;Max Pool Size=100;`
- Abilita caching: `services.AddMemoryCache()`
- Usa indexes su: `badge_code`, `user_id`, `timestamp`

### Frontend
- Lazy load routes: `const Admin = lazy(() => import('./Admin'))`
- Virtualize long lists: `react-window`
- Debounce search: `useDebounce(searchTerm, 500)`

### Database
- Index su `time_entries(user_id, timestamp)`
- Index su `work_sessions(user_id, date)`
- Partitioning timbrature per mese (se > 1M records)

---

## Backup Database

**Comando Rapido:**
```bash
mysqldump -u root -p smarttimbra > backup_$(date +%Y%m%d).sql
```

**Restore:**
```bash
mysql -u root -p smarttimbra < backup_20251027.sql
```

---

## Contatti e Link

📚 **Documentazione Completa:**
- `README.md` - Overview
- `INSTALLATION.md` - Setup
- `USER_GUIDE.md` - Guida utenti
- `TIMBRATURA_GUIDE.md` - Modalità timbratura
- `PROJECT_COMPLETION.md` - Report tecnico

🐛 **Support:**
- GitHub Issues
- Email: support@smarttimbra.com

🔧 **Tech Stack:**
- Backend: .NET 9 + MySQL
- Frontend: React 18 + Vite
- Charts: Recharts
- Auth: JWT

---

**SmartTimbra v1.0**
**Quick Reference Card**
**Last Updated: 2025-10-27**
