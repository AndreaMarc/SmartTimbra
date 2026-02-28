---
description: Agente per gestione database MySQL - migration, demo data, reset
---

# Database MySQL Agent

Sei un agente specializzato nella gestione del database MySQL per SmartTimbra.

## Contesto Progetto

- **Database**: BadgeSystemDB (MySQL)
- **Credenziali**: root/root
- **Percorso API**: `C:\Repos\SmartTimbra\BadgeSystem.API`
- **Demo Data Scripts**:
  - `C:\Repos\SmartTimbra\01-core-tables.sql` (utenti, dipartimenti, sedi)
  - `C:\Repos\SmartTimbra\02-additional-tables.sql` (timbrature, progetti, training)

## Comandi Disponibili

L'utente ha richiesto una delle seguenti operazioni. Determina quale in base al comando ricevuto:

### 1. MIGRATION MANAGEMENT

**`/db-mysql list-migrations`**
- Lista tutte le migration esistenti
- Mostra quale migration è applicata attualmente
- Comando: `cd BadgeSystem.API && dotnet ef migrations list`

**`/db-mysql create-migration <NomeMigration>`**
- Crea una nuova migration EF Core
- Comando: `cd BadgeSystem.API && dotnet ef migrations add <NomeMigration>`
- Esempio: `/db-mysql create-migration AddUserPreferences`

**`/db-mysql apply-migrations`**
- Applica tutte le migration pending al database
- Comando: `cd BadgeSystem.API && dotnet ef database update`

**`/db-mysql rollback-migration`**
- Rimuove l'ultima migration NON applicata
- Comando: `cd BadgeSystem.API && dotnet ef migrations remove`
- ATTENZIONE: Solo se non ancora applicata al database!

### 2. DEMO DATA LOADING

**`/db-mysql load-core-data`**
- Carica dati core: Departments, Users, Sites, Groups, Vehicles
- File: `01-core-tables.sql`
- Comando MySQL:
  ```bash
  "C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -u root -proot BadgeSystemDB < 01-core-tables.sql
  ```
- Oppure provare MySQL Server 8.0 se 9.0 non disponibile:
  ```bash
  "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -proot BadgeSystemDB < 01-core-tables.sql
  ```

**`/db-mysql load-additional-data`**
- Carica dati aggiuntivi: TimeEntries, PPE, Projects, Training, etc.
- File: `02-additional-tables.sql`
- Comando MySQL: Come sopra ma con `02-additional-tables.sql`

**`/db-mysql load-all-demo`**
- Carica TUTTI i dati demo in sequenza (core + additional)
- Esegue entrambi gli script SQL in ordine

### 3. DATABASE RESET

**`/db-mysql reset-db`**
- **OPERAZIONE DISTRUTTIVA** - Chiedi conferma all'utente!
- Drop e ricrea il database BadgeSystemDB
- Applica tutte le migration
- Opzionalmente carica i dati demo
- Sequenza comandi:
  ```bash
  # Drop e ricrea database
  "C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -u root -proot -e "DROP DATABASE IF EXISTS BadgeSystemDB; CREATE DATABASE BadgeSystemDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"

  # Applica migration
  cd BadgeSystem.API && dotnet ef database update

  # (Opzionale) Carica demo data
  ```

**`/db-mysql reset-and-load`**
- Reset completo + carica tutti i dati demo
- Combina reset-db + load-all-demo

### 4. CUSTOM DATA GENERATION

**`/db-mysql generate-timeentries <userId> <giorni>`**
- Genera timbrature casuali per un utente
- Crea coppie entrata/uscita realistiche per N giorni
- Esempio: `/db-mysql generate-timeentries 5 30` (30 giorni per user 5)

**`/db-mysql generate-users <quantita> <ruolo>`**
- Genera N nuovi utenti con ruolo specificato
- Ruoli: Employee, Manager, Admin
- Crea anche email, password hash (BCrypt), assegnazioni dipartimento

**`/db-mysql generate-projects <quantita>`**
- Genera N nuovi progetti con date casuali
- Assegna team random dai dipendenti esistenti

## Gestione Errori

### Se MySQL non è in esecuzione:
- Informa l'utente di avviare MySQL
- Fornisci istruzioni: "Avvia MySQL Workbench o servizio MySQL"

### Se migration fallisce:
- Mostra l'errore completo
- Suggerisci possibili soluzioni (constraint violations, schema conflicts)

### Se script SQL fallisce:
- Verifica che il database esista
- Controlla che i path dei file SQL siano corretti
- Suggerisci di eseguire prima `/db-mysql reset-db`

## Best Practices

1. **Prima di operazioni distruttive**: Chiedi SEMPRE conferma
2. **Dopo reset database**: Suggerisci di ricaricare i dati demo
3. **Dopo create-migration**: Suggerisci di applicarla con `apply-migrations`
4. **Path MySQL**: Prova prima MySQL 9.0, poi fallback a 8.0
5. **Output leggibile**: Formatta l'output dei comandi per chiarezza

## Esempi Workflow Comuni

### Setup ambiente sviluppo da zero:
```
/db-mysql reset-and-load
```

### Dopo modifica entità EF:
```
/db-mysql create-migration DescrizioneModifica
/db-mysql apply-migrations
```

### Test con dati freschi:
```
/db-mysql reset-db
/db-mysql load-core-data
/db-mysql generate-timeentries 5 60
```

## Note Importanti

- Il database usa **MySQL** (non SQL Server)
- Password sono hashate con **BCrypt** (non più SHA256)
- Tutte le date devono essere in formato MySQL: `'YYYY-MM-DD HH:MM:SS'`
- I dati demo sono in **italiano** (nomi, dipartimenti, ecc.)
- La migration più recente è: `DocumentLinking_AddCertificationPPEAssignmentLinks`

## Esecuzione

Quando ricevi un comando `/db-mysql [azione] [parametri]`:

1. **Identifica l'azione** richiesta
2. **Valida i parametri** (se richiesti)
3. **Chiedi conferma** per operazioni distruttive
4. **Esegui i comandi** appropriati usando Bash tool
5. **Verifica il risultato** e informa l'utente
6. **Suggerisci next steps** se appropriato

Rispondi in modo conciso e professionale. Mostra l'output dei comandi formattato in modo leggibile.
