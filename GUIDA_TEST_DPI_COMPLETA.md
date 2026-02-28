# 🧪 GUIDA COMPLETA AI TEST - Sistema DPI SmartTimbra

**Data**: 30 Gennaio 2025
**Versione**: 1.0
**Autore**: Sistema SmartTimbra

---

## 📋 INDICE

1. [Preparazione Ambiente](#1-preparazione-ambiente)
2. [Inserimento Dati Demo](#2-inserimento-dati-demo)
3. [Test Funzionalità - Scenario Completo](#3-test-funzionalità)
4. [Checklist Verifiche](#4-checklist-verifiche)
5. [Troubleshooting](#5-troubleshooting)

---

## 1. PREPARAZIONE AMBIENTE

### 1.1 Verifica Prerequisiti

```bash
# Verifica MySQL in esecuzione
# Apri Task Manager (Ctrl+Shift+Esc) e cerca "mysqld.exe"
# OPPURE apri un prompt e digita:
sc query MySQL80

# Se non è in esecuzione, avvialo:
net start MySQL80
# OPPURE
net start MySQL90
```

### 1.2 Avvia Backend

```bash
# Apri terminale nella cartella del progetto
cd C:\Projects\SmartTimbra\BadgeSystem.API

# Avvia il backend
dotnet run

# Dovresti vedere:
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: http://localhost:5000
#       Now listening on: https://localhost:5001
```

**⚠️ LASCIA QUESTO TERMINALE APERTO**

### 1.3 Avvia Frontend

```bash
# Apri un NUOVO terminale
cd C:\Projects\SmartTimbra\badge-system-frontend

# Avvia il frontend
npm run dev

# Dovresti vedere:
# VITE v5.x.x  ready in xxx ms
# ➜  Local:   http://localhost:5173/
```

**⚠️ LASCIA ANCHE QUESTO TERMINALE APERTO**

### 1.4 Verifica Accesso

1. Apri browser: http://localhost:5173
2. Dovresti vedere la pagina di login
3. Testa login con credenziali admin:
   - Username: `admin` o `admin@test.com`
   - Password: `Admin123!`

---

## 2. INSERIMENTO DATI DEMO

### 2.1 Connetti al Database

**Opzione A - MySQL Workbench:**
1. Apri MySQL Workbench
2. Connetti al server (localhost:3306)
3. User: `root`, Password: `root`
4. Seleziona database `BadgeSystemDB`

**Opzione B - Prompt MySQL:**
```bash
# Trova il percorso di mysql.exe
# MySQL 8.0:
"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -proot

# MySQL 9.0:
"C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -u root -proot

# Seleziona il database
USE BadgeSystemDB;
```

### 2.2 Esegui Script Dati Demo

```sql
-- Apri il file ppe-demo-data-complete.sql
-- Copia tutto il contenuto e incollalo nel query editor
-- Esegui lo script completo

-- OPPURE da terminale:
"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -proot BadgeSystemDB < C:\Projects\SmartTimbra\ppe-demo-data-complete.sql
```

### 2.3 Verifica Inserimento

```sql
-- Verifica conteggi
SELECT 'Tipi DPI' as Tabella, COUNT(*) as Record FROM PPETypes
UNION ALL
SELECT 'Inventario', COUNT(*) FROM PPEInventories
UNION ALL
SELECT 'Articoli DPI', COUNT(*) FROM PPEItems
UNION ALL
SELECT 'Richieste', COUNT(*) FROM PPERequests
UNION ALL
SELECT 'Assegnazioni', COUNT(*) FROM PPEAssignments
UNION ALL
SELECT 'Notifiche', COUNT(*) FROM PPENotifications;

-- Risultato atteso:
-- Tipi DPI: 10
-- Inventario: 30+
-- Articoli DPI: 25+
-- Richieste: 6+
-- Assegnazioni: 9+
-- Notifiche: 10+
```

---

## 3. TEST FUNZIONALITÀ - SCENARIO COMPLETO

### 🎯 SCENARIO 1: COMPILAZIONE TAGLIE AL PRIMO ACCESSO

**Obiettivo**: Verificare che un nuovo utente sia obbligato a compilare le taglie

**Step:**

1. **Crea un nuovo utente senza taglie**
   ```sql
   -- In MySQL
   INSERT INTO Users (BadgeCode, FirstName, LastName, Email, PasswordHash, Role, IsActive, CreatedAt, HasCompletedSizeForm)
   VALUES ('TEST001', 'Mario', 'Rossi', 'mario.rossi@test.com', '$2a$11$AbCdEfGhIjKlMnOpQrStUv', 'Employee', 1, NOW(), 0);
   ```

2. **Login con nuovo utente**
   - Vai a: http://localhost:5173/login
   - Username: `TEST001`
   - Password: `TEST001` (uguale al badge code)
   - Clicca "Login"

3. **✅ VERIFICA**: Dovresti essere reindirizzato automaticamente al form taglie
   - URL: http://localhost:5173/safety/ppe/sizes
   - Visualizzi lista tipi DPI obbligatori (*)

4. **Compila il form taglie**
   - Casco di Sicurezza: (non richiede taglia)
   - Scarpe Antinfortunistiche: `42`
   - Guanti da Lavoro: `M`
   - Occhiali Protettivi: (non richiede taglia)
   - Gilet Alta Visibilità: `L`

5. **Salva taglie**
   - Clicca "Salva Taglie"
   - ✅ Messaggio: "Taglie salvate con successo!"

6. **✅ VERIFICA nel database**:
   ```sql
   -- Controlla che le taglie siano state salvate
   SELECT u.FullName, u.HasCompletedSizeForm, u.SizeFormCompletedAt,
          pt.Name, us.Size
   FROM Users u
   LEFT JOIN UserSizes us ON u.Id = us.UserId
   LEFT JOIN PPETypes pt ON us.PPETypeId = pt.Id
   WHERE u.BadgeCode = 'TEST001';
   ```

7. **✅ VERIFICA notifica manager**:
   ```sql
   -- Controlla che sia stata creata notifica per manager
   SELECT * FROM PPENotifications
   WHERE Type = 'SizeFormCompleted'
   AND Message LIKE '%Mario Rossi%'
   ORDER BY CreatedAt DESC LIMIT 1;
   ```

---

### 🎯 SCENARIO 2: RICHIESTA NUOVO DPI CON MOTIVO

**Obiettivo**: Creare una richiesta DPI con generazione automatica ticket

**Step:**

1. **Login come dipendente**
   - Username: `mario.rossi@test.com` (o il nuovo utente creato)
   - Password: `TEST001`

2. **Vai alla sezione DPI**
   - Menu: Safety → PPE → Richiedi DPI
   - URL: http://localhost:5173/safety/ppe/requests/new
   - (Se non esiste, usa: Safety → PPE Dashboard e cerca pulsante "Richiedi DPI")

3. **Compila form richiesta**
   - Tipo DPI: `Guanti da Lavoro`
   - ✅ VERIFICA: La taglia dovrebbe essere auto-compilata con `M` (quella salvata prima)
   - Quantità: `1`
   - Urgenza: `Media - Serve entro qualche giorno`
   - Motivazione: `I miei guanti attuali sono consumati e presentano buchi. Necessito di un paio nuovo per lavorare in sicurezza.`

4. **Invia richiesta**
   - Clicca "Invia Richiesta"
   - ✅ Messaggio: "Richiesta inviata con successo!"

5. **✅ VERIFICA numero ticket generato**:
   ```sql
   -- Controlla ultima richiesta creata
   SELECT TicketNumber, Status, Reason, RequestDate, Size
   FROM PPERequests
   WHERE UserId = (SELECT Id FROM Users WHERE BadgeCode = 'TEST001')
   ORDER BY RequestDate DESC LIMIT 1;

   -- Il TicketNumber dovrebbe essere formato: PPE-20250130-00004 (o successivo)
   ```

6. **✅ VERIFICA notifica a manager**:
   ```sql
   -- Controlla notifica broadcast ai manager
   SELECT Type, Message, Priority, CreatedAt
   FROM PPENotifications
   WHERE Type = 'RequestPending'
   AND UserId IS NULL  -- broadcast
   ORDER BY CreatedAt DESC LIMIT 1;
   ```

7. **Visualizza le tue richieste**
   - Menu: Safety → PPE → Le Mie Richieste
   - ✅ VERIFICA: Vedi la richiesta appena creata con:
     - Ticket number
     - Status: "Pending" (badge giallo)
     - Tipo DPI: Guanti da Lavoro
     - Taglia: M
     - Motivo
     - Data richiesta

---

### 🎯 SCENARIO 3: APPROVAZIONE RICHIESTA DA MANAGER

**Obiettivo**: Manager approva/rifiuta richieste DPI

**Step:**

1. **Logout e Login come Admin/Manager**
   - Logout dall'utente corrente
   - Login: `admin` / `Admin123!`

2. **Vai al dashboard richieste**
   - Menu: Safety → PPE → Gestione Richieste
   - URL: http://localhost:5173/safety/ppe/requests/manage
   - (Oppure: Safety → PPE Dashboard → sezione "Richieste Pendenti")

3. **✅ VERIFICA lista richieste pendenti**
   - Dovresti vedere almeno 3-4 richieste in stato "Pending"
   - Inclusa la richiesta creata da Mario Rossi

4. **Approva una richiesta**
   - Trova la richiesta di Mario Rossi (Guanti da Lavoro)
   - Clicca "Approva" o icona ✅
   - Nel popup:
     - Note (opzionale): `Approvato. Disponibile in magazzino.`
   - Conferma

5. **✅ VERIFICA approvazione nel database**:
   ```sql
   SELECT TicketNumber, Status, ApprovedDate, ApprovedByUserId,
          (SELECT FullName FROM Users WHERE Id = ApprovedByUserId) as ApprovatoDa
   FROM PPERequests
   WHERE TicketNumber LIKE 'PPE-20250130-%'
   AND Status = 'Approved';
   ```

6. **Rifiuta una richiesta**
   - Trova una richiesta pendente
   - Clicca "Rifiuta" o icona ❌
   - Nel popup:
     - Motivo rifiuto (OBBLIGATORIO): `DPI già assegnato attivo. Verifica il tuo profilo prima di richiederne uno nuovo.`
   - Conferma

7. **✅ VERIFICA notifica all'utente**:
   ```sql
   -- Logout da admin e login come Mario Rossi
   -- Vai al bell icon in alto a destra
   -- Dovresti vedere notifica: "La tua richiesta (Ticket #PPE-...) è stata approvata"
   ```

---

### 🎯 SCENARIO 4: EVASIONE RICHIESTA E ASSEGNAZIONE DPI

**Obiettivo**: Evadere richiesta approvata assegnando un articolo DPI

**Step:**

1. **Login come Admin/Manager**

2. **Vai alla richiesta approvata**
   - Safety → PPE → Gestione Richieste
   - Filtra per stato: "Approved"
   - Trova la richiesta di Mario Rossi (Guanti da Lavoro, taglia M)

3. **Evadi la richiesta**
   - Clicca "Evadi" o icona 📦
   - Nel popup:
     - **Select Articolo DPI**: Scegli un articolo disponibile
       - Cerca: Guanti M in stock
       - Esempio: `GLOVE-001 - Ansell HyFlex 11-801 (M)`
     - Condizione: `New`
     - Note: `Consegnato in data odierna. Richiedere conferma ricezione.`
   - Conferma "Evadi Richiesta"

4. **✅ VERIFICA nel database**:
   ```sql
   -- La richiesta dovrebbe essere Fulfilled
   SELECT r.TicketNumber, r.Status, r.FulfilledDate,
          r.FulfilledByAssignmentId,
          a.PPEItemId, i.SerialNumber, i.Status as ItemStatus
   FROM PPERequests r
   LEFT JOIN PPEAssignments a ON r.FulfilledByAssignmentId = a.Id
   LEFT JOIN PPEItems i ON a.PPEItemId = i.Id
   WHERE r.TicketNumber LIKE 'PPE-20250130-%'
   AND r.Status = 'Fulfilled';

   -- Verifica che:
   -- 1. Request.Status = 'Fulfilled'
   -- 2. FulfilledByAssignmentId non è NULL
   -- 3. PPEItem.Status = 'Assigned'
   ```

5. **✅ VERIFICA assegnazione creata**:
   ```sql
   SELECT a.Id, a.PPEItemId, i.SerialNumber,
          u.FullName as AssegnatoA,
          a.AssignedDate, a.Status, a.IsAcknowledged
   FROM PPEAssignments a
   JOIN PPEItems i ON a.PPEItemId = i.Id
   JOIN Users u ON a.UserId = u.Id
   WHERE u.BadgeCode = 'TEST001'
   ORDER BY a.AssignedDate DESC LIMIT 1;
   ```

6. **✅ VERIFICA inventory aggiornato**:
   ```sql
   -- La quantità assegnata dovrebbe essere incrementata
   SELECT pt.Name, pi.Size,
          pi.QuantityInStock,
          pi.QuantityAssigned,
          (pi.QuantityInStock - pi.QuantityAssigned) as Disponibili
   FROM PPEInventories pi
   JOIN PPETypes pt ON pi.PPETypeId = pt.Id
   WHERE pt.Name = 'Guanti da Lavoro' AND pi.Size = 'M';
   ```

---

### 🎯 SCENARIO 5: CONFERMA RICEZIONE DPI DA DIPENDENTE

**Obiettivo**: Dipendente conferma di aver ricevuto il DPI

**Step:**

1. **Login come Mario Rossi**
   - Username: `mario.rossi@test.com`
   - Password: `TEST001`

2. **Visualizza DPI assegnati**
   - Menu: Safety → PPE → I Miei DPI
   - URL: http://localhost:5173/safety/ppe/my-assignments
   - (Oppure: Profile → I Miei DPI)

3. **✅ VERIFICA lista assegnazioni**
   - Dovresti vedere l'assegnazione di Guanti da Lavoro
   - Status: "Active"
   - Condizione: "New"
   - ⚠️ Se `IsAcknowledged = false`, c'è un badge "In attesa conferma"

4. **Conferma ricezione**
   - Trova l'assegnazione
   - Clicca "Conferma Ricezione" o icona ✓
   - Nel popup:
     - Verifica dettagli articolo
     - Opzionale: aggiungi nota
   - Conferma

5. **✅ VERIFICA nel database**:
   ```sql
   SELECT a.Id, i.SerialNumber, a.IsAcknowledged, a.AcknowledgedAt
   FROM PPEAssignments a
   JOIN PPEItems i ON a.PPEItemId = i.Id
   WHERE a.UserId = (SELECT Id FROM Users WHERE BadgeCode = 'TEST001')
   AND a.Status = 'Active'
   ORDER BY a.AssignedDate DESC LIMIT 1;

   -- IsAcknowledged dovrebbe essere = 1
   -- AcknowledgedAt dovrebbe avere timestamp
   ```

---

### 🎯 SCENARIO 6: GESTIONE INVENTARIO DA MASTER

**Obiettivo**: Manager aggiorna quantità in magazzino e in ordine

**Step:**

1. **Login come Admin/Manager**

2. **Vai al dashboard inventario**
   - Menu: Safety → PPE → Inventario
   - URL: http://localhost:5173/safety/ppe/inventory

3. **✅ VERIFICA dashboard**
   - Dovresti vedere tabella con:
     - Tipo DPI
     - Taglia
     - Quantità Totale
     - Disponibili
     - Assegnate
     - In Ordine
     - Stato (🔴/🟡/🟢)

4. **✅ VERIFICA alert scorte basse**
   - In alto nella pagina dovrebbe esserci sezione "Allerte Scorte Basse"
   - Dovresti vedere almeno 2-3 alert:
     - Guanti XXL (sotto soglia)
     - Scarpe 46 (sotto soglia)

5. **Filtra solo scorte basse**
   - Attiva checkbox "Solo scorte basse"
   - ✅ VERIFICA: La tabella mostra solo items con stato 🔴 o 🟡

6. **Aggiungi quantità in stock**
   - Trova: Guanti da Lavoro - XXL (scorte basse)
   - Clicca "Aggiorna Quantità" o icona ✏️
   - Nel form:
     - Quantità in Magazzino: `50` (aggiungi 42 alla quantità attuale 8)
     - Quantità in Ordine: `0`
     - Note: `Ricevuto nuovo lotto fornitore Ansell`
   - Salva

7. **✅ VERIFICA aggiornamento**:
   ```sql
   SELECT pt.Name, pi.Size, pi.QuantityInStock, pi.QuantityOnOrder,
          pi.LastStockCheck, pi.Notes
   FROM PPEInventories pi
   JOIN PPETypes pt ON pi.PPETypeId = pt.Id
   WHERE pt.Name = 'Guanti da Lavoro' AND pi.Size = 'XXL';

   -- QuantityInStock dovrebbe essere 50
   -- LastStockCheck dovrebbe essere NOW()
   ```

8. **Metti quantità in ordine**
   - Trova: Scarpe Antinfortunistiche - 46
   - Aggiorna quantità:
     - Quantità in Magazzino: `7` (lascia invariata)
     - Quantità in Ordine: `30` (ordine presso fornitore)
     - Note: `Ordine #ORD-2025-001 presso Diadora - consegna prevista 10/02/2025`
   - Salva

9. **✅ VERIFICA**:
   - Lo stato dovrebbe cambiare da 🔴 CRITICO a 🟡 ATTENZIONE
   - Quantità in ordine: 30

---

### 🎯 SCENARIO 7: NOTIFICHE SCADENZA DPI

**Obiettivo**: Verificare sistema notifiche scadenze 2 settimane prima

**Step:**

1. **Verifica DPI in scadenza creati**
   ```sql
   -- Vedi DPI che scadono a breve
   SELECT i.Id, i.SerialNumber, pt.Name, i.ExpiryDate,
          DATEDIFF(i.ExpiryDate, NOW()) as GiorniAllaScadenza,
          a.UserId, u.FullName
   FROM PPEItems i
   JOIN PPETypes pt ON i.PPETypeId = pt.Id
   LEFT JOIN PPEAssignments a ON i.Id = a.PPEItemId AND a.Status = 'Active'
   LEFT JOIN Users u ON a.UserId = u.Id
   WHERE i.ExpiryDate IS NOT NULL
   AND i.ExpiryDate BETWEEN NOW() AND DATE_ADD(NOW(), INTERVAL 30 DAY)
   ORDER BY i.ExpiryDate;
   ```

2. **Esegui manualmente il job scadenze** (simulazione)
   ```sql
   -- Crea notifiche per DPI in scadenza
   INSERT INTO PPENotifications (Type, UserId, Message, IsRead, CreatedAt, Priority, PPEItemId, PPEAssignmentId)
   SELECT
       'ExpiryWarning',
       a.UserId,
       CONCAT('Il tuo DPI ', pt.Name, ' (codice: ', i.SerialNumber, ') scadrà tra ',
              DATEDIFF(i.ExpiryDate, NOW()), ' giorni (il ', DATE_FORMAT(i.ExpiryDate, '%d/%m/%Y'), '). Si prega di richiedere un nuovo DPI.'),
       0,
       NOW(),
       CASE WHEN DATEDIFF(i.ExpiryDate, NOW()) <= 7 THEN 'High' ELSE 'Normal' END,
       i.Id,
       a.Id
   FROM PPEItems i
   JOIN PPETypes pt ON i.PPETypeId = pt.Id
   JOIN PPEAssignments a ON i.Id = a.PPEItemId
   WHERE a.Status = 'Active'
   AND i.ExpiryDate IS NOT NULL
   AND i.ExpiryDate BETWEEN NOW() AND DATE_ADD(NOW(), INTERVAL 14 DAY)
   AND NOT EXISTS (
       SELECT 1 FROM PPENotifications n
       WHERE n.PPEItemId = i.Id
       AND n.Type = 'ExpiryWarning'
       AND n.CreatedAt > DATE_SUB(NOW(), INTERVAL 7 DAY)
   );
   ```

3. **Login come utente con DPI in scadenza**
   - Cerca utente con DPI in scadenza nel database
   - Login con quell'utente

4. **✅ VERIFICA bell icon**
   - In alto a destra, il bell icon 🔔 dovrebbe mostrare:
     - Badge rosso con numero notifiche non lette
     - Es: 🔔 (2)

5. **Apri pannello notifiche**
   - Clicca sul bell icon
   - ✅ VERIFICA dropdown con:
     - Titolo "Notifiche"
     - Lista notifiche recenti
     - Notifiche non lette evidenziate (sfondo blu)
     - Notifica scadenza con icona ⚠️ e priority High (se mancano ≤7 giorni)

6. **Segna notifica come letta**
   - Clicca sulla notifica
   - ✅ VERIFICA:
     - Background cambia (non più evidenziato)
     - Contatore badge diminuisce

7. **Vai alla pagina notifiche completa**
   - Clicca "Vedi tutte" in fondo al dropdown
   - URL: http://localhost:5173/notifications
   - ✅ VERIFICA: Lista completa di tutte le notifiche

---

### 🎯 SCENARIO 8: TRACCIAMENTO STATISTICHE RICHIESTE UTENTE

**Obiettivo**: Verificare tracciamento frequenza richieste

**Step:**

1. **Login come Admin/Manager**

2. **Vai alla lista utenti o dipendenti**
   - Menu: Admin → Users
   - Oppure: Safety → PPE → Statistiche Richieste

3. **Visualizza statistiche di un utente**
   - Cerca utente "Mario Rossi" (o TEST001)
   - Clicca "Vedi Statistiche Richieste" o icona 📊

4. **✅ VERIFICA dashboard statistiche**
   - Dovresti vedere:
     - **Totale Richieste**: numero totale
     - **Approvate**: numero e percentuale
     - **Rifiutate**: numero e percentuale
     - **In Attesa**: numero
     - **Ultima Richiesta**: data
     - **Richieste Ultimi 30 Giorni**: conteggio

5. **✅ VERIFICA via API** (opzionale - per developer)
   - Apri: http://localhost:5000/swagger
   - Cerca endpoint: `GET /api/ppe/requests/stats/{userId}`
   - Clicca "Try it out"
   - UserId: `ID di Mario Rossi` (cerca nel DB)
   - Execute
   - ✅ VERIFICA risposta JSON con tutti i campi

6. **Verifica nel database**:
   ```sql
   -- Query che replica la logica del backend
   SELECT
       u.Id,
       u.FullName,
       COUNT(r.Id) as TotaleRichieste,
       SUM(CASE WHEN r.Status IN ('Approved', 'Fulfilled') THEN 1 ELSE 0 END) as Approvate,
       SUM(CASE WHEN r.Status = 'Rejected' THEN 1 ELSE 0 END) as Rifiutate,
       SUM(CASE WHEN r.Status = 'Pending' THEN 1 ELSE 0 END) as InAttesa,
       MAX(r.RequestDate) as UltimaRichiesta,
       SUM(CASE WHEN r.RequestDate >= DATE_SUB(NOW(), INTERVAL 30 DAY) THEN 1 ELSE 0 END) as RichiesteUltimi30Giorni
   FROM Users u
   LEFT JOIN PPERequests r ON u.Id = r.UserId
   WHERE u.BadgeCode = 'TEST001'
   GROUP BY u.Id, u.FullName;
   ```

---

### 🎯 SCENARIO 9: IMPORT TAGLIE DA EXCEL

**Obiettivo**: Importare taglie in blocco da file Excel

**Step:**

1. **Prepara file Excel**
   - **Opzione A - Scarica template**:
     - Login come Admin
     - Safety → PPE → Import → Taglie
     - Clicca "📥 Scarica Template"
     - Salva file `Template_Taglie_DPI_YYYYMMDD.xlsx`

   - **Opzione B - Crea manualmente**:
     - Crea nuovo file Excel
     - Prima riga (intestazioni): `BadgeCode | PPETypeName | Size`
     - Esempi dati:
       ```
       TEST001 | Casco di Sicurezza | Unica
       TEST001 | Scarpe Antinfortunistiche | 42
       admin | Guanti da Lavoro | L
       admin | Gilet Alta Visibilità | XL
       ```

2. **Vai alla pagina import**
   - Menu: Safety → PPE → Import Taglie
   - URL: http://localhost:5173/safety/ppe/import/sizes

3. **Carica file**
   - Clicca area "Clicca per selezionare un file Excel"
   - Seleziona il file preparato
   - ✅ VERIFICA: Nome file e dimensione visualizzati

4. **Visualizza anteprima**
   - Clicca "Visualizza Anteprima"
   - Attendi caricamento
   - ✅ VERIFICA: Tabella con preview delle prime righe
     - Badge Code
     - Tipo DPI
     - Taglia

5. **Conferma import**
   - Clicca "Conferma Import"
   - Attendi elaborazione
   - ✅ VERIFICA: Schermata risultati con:
     - ✅ X importati con successo
     - ❌ Y errori (se ci sono)
     - 📊 Totale righe processate
     - Lista errori (se presenti)

6. **✅ VERIFICA nel database**:
   ```sql
   -- Controlla taglie importate
   SELECT u.BadgeCode, u.FullName, pt.Name as TipoDPI, us.Size, us.RecordedAt
   FROM UserSizes us
   JOIN Users u ON us.UserId = u.Id
   JOIN PPETypes pt ON us.PPETypeId = pt.Id
   WHERE u.BadgeCode IN ('TEST001', 'admin')
   ORDER BY u.BadgeCode, pt.Name;
   ```

7. **Testa gestione errori**
   - Modifica Excel con dati errati:
     - Badge inesistente: `NONESISTE | Casco | Unica`
     - Tipo DPI errato: `TEST001 | DPI Fantasma | M`
   - Ricarica e importa
   - ✅ VERIFICA:
     - Sezione errori mostra i problemi
     - Es: "Riga 5: Utente con badge NONESISTE non trovato"
     - Es: "Riga 6: Tipo DPI 'DPI Fantasma' non trovato"

---

### 🎯 SCENARIO 10: DASHBOARD COMPLETO

**Obiettivo**: Verificare tutte le metriche nel dashboard

**Step:**

1. **Login come Admin/Manager**

2. **Vai al dashboard DPI principale**
   - Menu: Safety → PPE → Dashboard
   - URL: http://localhost:5173/safety/ppe/dashboard

3. **✅ VERIFICA card metriche principali**
   - **Totale Tipi DPI**: 10
   - **Totale Articoli**: 25+
   - **DPI Assegnati**: conteggio items con status "Assigned"
   - **DPI Disponibili**: conteggio items con status "InStock"
   - **Richieste Pendenti**: numero richieste in attesa
   - **Alert Scorte**: numero inventory sotto soglia

4. **✅ VERIFICA grafico distribuzione per categoria**
   - Grafico a torta o barre
   - Categorie: Head, Feet, Hands, Eyes, Body, etc.
   - Totali per categoria

5. **✅ VERIFICA tabella richieste pendenti**
   - Colonne: Ticket, Richiedente, Tipo DPI, Taglia, Data, Azioni
   - Pulsanti: Approva, Rifiuta
   - Click su riga → dettaglio richiesta

6. **✅ VERIFICA tabella alert scorte**
   - Colonne: Tipo DPI, Taglia, Disponibili, Soglia, Stato
   - Evidenziazione rossa per items critici
   - Link "Vai a Inventario" per gestire

7. **✅ VERIFICA grafici scorte**
   - Grafico andamento scorte (se implementato)
   - Grafico top DPI più richiesti

---

## 4. CHECKLIST VERIFICHE

### ✅ Funzionalità Implementate

Usa questa checklist per verificare sistematicamente:

| # | Funzionalità | Testato | Funziona | Note |
|---|-------------|---------|----------|------|
| 1 | Form taglie primo accesso obbligatorio | ☐ | ☐ | |
| 2 | Visualizzazione indumenti in form taglie | ☐ | ☐ | |
| 3 | Notifica automatica a manager per nuove taglie | ☐ | ☐ | |
| 4 | Creazione richiesta DPI con motivo | ☐ | ☐ | |
| 5 | Generazione ticket progressivo (PPE-YYYYMMDD-XXXXX) | ☐ | ☐ | |
| 6 | Taglia auto-compilata da UserSize | ☐ | ☐ | |
| 7 | Approvazione richiesta da manager | ☐ | ☐ | |
| 8 | Rifiuto richiesta con motivo obbligatorio | ☐ | ☐ | |
| 9 | Evasione richiesta con assegnazione articolo | ☐ | ☐ | |
| 10 | Aggiornamento inventory dopo assegnazione | ☐ | ☐ | |
| 11 | Conferma ricezione DPI da dipendente | ☐ | ☐ | |
| 12 | Gestione quantità in magazzino da master | ☐ | ☐ | |
| 13 | Gestione quantità in ordine da master | ☐ | ☐ | |
| 14 | Alert automatici scorte basse (≤ MinimumStockLevel) | ☐ | ☐ | |
| 15 | Alert riordino (≤ ReorderPoint) | ☐ | ☐ | |
| 16 | Notifiche scadenza 2 settimane prima | ☐ | ☐ | |
| 17 | Bell icon con contatore notifiche | ☐ | ☐ | |
| 18 | Pannello notifiche con mark as read | ☐ | ☐ | |
| 19 | Statistiche richieste per utente | ☐ | ☐ | |
| 20 | Tracciamento frequenza richieste | ☐ | ☐ | |
| 21 | Import taglie da Excel con preview | ☐ | ☐ | |
| 22 | Template Excel scaricabile | ☐ | ☐ | |
| 23 | Gestione errori import con report | ☐ | ☐ | |
| 24 | Dashboard completo con metriche | ☐ | ☐ | |
| 25 | Filtri su inventario (scorte basse only) | ☐ | ☐ | |

### 📊 Metriche Attese Dopo Test

Dopo aver completato tutti gli scenari, dovresti avere:

```sql
-- Esegui questa query per verificare i risultati dei test
SELECT 'RIEPILOGO TEST' as Sezione, '' as Valore
UNION ALL
SELECT 'Utenti con taglie completate', COUNT(*) FROM Users WHERE HasCompletedSizeForm = 1
UNION ALL
SELECT 'Totale taglie registrate', COUNT(*) FROM UserSizes
UNION ALL
SELECT 'Richieste totali', COUNT(*) FROM PPERequests
UNION ALL
SELECT 'Richieste Pending', COUNT(*) FROM PPERequests WHERE Status = 'Pending'
UNION ALL
SELECT 'Richieste Approved', COUNT(*) FROM PPERequests WHERE Status = 'Approved'
UNION ALL
SELECT 'Richieste Fulfilled', COUNT(*) FROM PPERequests WHERE Status = 'Fulfilled'
UNION ALL
SELECT 'Richieste Rejected', COUNT(*) FROM PPERequests WHERE Status = 'Rejected'
UNION ALL
SELECT 'Assegnazioni attive', COUNT(*) FROM PPEAssignments WHERE Status = 'Active'
UNION ALL
SELECT 'DPI con conferma ricezione', COUNT(*) FROM PPEAssignments WHERE IsAcknowledged = 1
UNION ALL
SELECT 'Notifiche totali', COUNT(*) FROM PPENotifications
UNION ALL
SELECT 'Notifiche non lette', COUNT(*) FROM PPENotifications WHERE IsRead = 0
UNION ALL
SELECT 'Alert scorte basse', COUNT(*) FROM PPEInventories pi
    JOIN PPETypes pt ON pi.PPETypeId = pt.Id
    WHERE (pi.QuantityInStock - pi.QuantityAssigned) <= pt.MinimumStockLevel;
```

---

## 5. TROUBLESHOOTING

### ❌ Problema: Backend non si avvia

**Sintomo**: Errore all'avvio di `dotnet run`

**Soluzioni**:

1. **Verifica MySQL in esecuzione**:
   ```bash
   sc query MySQL80
   # Se stopped:
   net start MySQL80
   ```

2. **Verifica connection string**:
   - Apri: `BadgeSystem.API/appsettings.json`
   - Controlla: `"DefaultConnection": "Server=localhost;Database=BadgeSystemDB;User=root;Password=root;"`

3. **Ricostruisci progetto**:
   ```bash
   cd BadgeSystem.API
   dotnet clean
   dotnet build
   dotnet run
   ```

---

### ❌ Problema: Frontend non carica dati

**Sintomo**: Pagine vuote o errori "Network Error"

**Soluzioni**:

1. **Verifica backend in esecuzione**:
   - Apri: http://localhost:5000/swagger
   - Dovresti vedere la documentazione API

2. **Verifica variabile ambiente frontend**:
   - File: `badge-system-frontend/.env` o `.env.local`
   - Contenuto: `VITE_API_URL=http://localhost:5000/api`

3. **Controlla console browser**:
   - F12 → Console
   - Cerca errori CORS o 401/403

4. **Riavvia frontend**:
   ```bash
   # Ctrl+C nel terminale frontend
   npm run dev
   ```

---

### ❌ Problema: Dati demo non inseriti

**Sintomo**: Tabelle vuote dopo esecuzione script

**Soluzioni**:

1. **Verifica database selezionato**:
   ```sql
   SELECT DATABASE();
   -- Dovrebbe essere: BadgeSystemDB
   ```

2. **Esegui script passo-passo**:
   - Copia sezione per sezione (es: solo INSERT PPETypes)
   - Esegui e verifica errori
   - Controlla vincoli foreign key

3. **Reset completo**:
   ```sql
   -- ATTENZIONE: Elimina tutti i dati!
   DROP DATABASE BadgeSystemDB;
   CREATE DATABASE BadgeSystemDB;
   USE BadgeSystemDB;
   -- Poi esegui migration:
   ```
   ```bash
   cd BadgeSystem.API
   dotnet ef database update
   # Poi riesegui script demo
   ```

---

### ❌ Problema: Login fallisce

**Sintomo**: "Invalid credentials" o errore login

**Soluzioni**:

1. **Verifica utente esiste**:
   ```sql
   SELECT Id, BadgeCode, Email, Role, IsActive
   FROM Users
   WHERE BadgeCode = 'TEST001' OR Email = 'mario.rossi@test.com';
   ```

2. **Reset password utente**:
   ```sql
   -- Password: TEST001 (hash BCrypt)
   UPDATE Users
   SET PasswordHash = '$2a$11$AbCdEfGhIjKlMnOpQrStUvWxYz12345678901234567890123456'
   WHERE BadgeCode = 'TEST001';
   ```

3. **Usa admin**:
   - Username: `admin`
   - Password: `Admin123!`

---

### ❌ Problema: Import Excel fallisce

**Sintomo**: Errori durante upload o preview

**Soluzioni**:

1. **Verifica formato file**:
   - Solo `.xlsx` o `.xls`
   - Massimo 10MB

2. **Verifica intestazioni**:
   - Prima riga deve contenere esattamente: `BadgeCode | PPETypeName | Size`
   - (Oppure varianti italiane/inglesi supportate)

3. **Verifica dati**:
   - BadgeCode deve esistere nel DB
   - PPETypeName deve corrispondere esattamente (case-sensitive)

4. **Controlla log backend**:
   - Nel terminale backend cerca errori dettagliati
   - Cerca righe con "Error during import"

---

### ❌ Problema: Notifiche non appaiono

**Sintomo**: Bell icon senza badge, nessuna notifica

**Soluzioni**:

1. **Verifica notifiche nel DB**:
   ```sql
   SELECT COUNT(*) FROM PPENotifications WHERE IsRead = 0;
   -- Se > 0, ci sono notifiche
   ```

2. **Verifica userId corretto**:
   ```sql
   -- Le notifiche broadcast hanno UserId = NULL
   SELECT Type, UserId, Message, IsRead
   FROM PPENotifications
   WHERE UserId IS NULL OR UserId = <TUO_USER_ID>
   ORDER BY CreatedAt DESC LIMIT 10;
   ```

3. **Ricarica pagina**:
   - F5 o Ctrl+Shift+R (hard refresh)

4. **Verifica chiamata API**:
   - F12 → Network
   - Cerca: `/api/ppe/notifications/summary`
   - Controlla risposta

---

## 🎉 CONCLUSIONE

Se hai completato tutti gli scenari e le verifiche della checklist, hai testato con successo tutte le funzionalità del sistema DPI SmartTimbra!

### Prossimi Passi:

1. **Testing Produzione**: Ripeti i test in ambiente di produzione
2. **User Acceptance Testing (UAT)**: Fai testare agli utenti finali
3. **Documentazione Utente**: Crea manuale per dipendenti e manager
4. **Training**: Forma gli utenti chiave
5. **Go Live**: Pianifica il rilascio in produzione

---

**📞 Supporto**: In caso di problemi non risolti, controlla i log di backend e frontend per dettagli aggiuntivi.

**📚 Documentazione**: Consulta `IMPLEMENTAZIONE_DPI_AVANZATO.md` per dettagli tecnici implementazione.
