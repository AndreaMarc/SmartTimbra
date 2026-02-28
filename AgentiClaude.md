# Guida agli Agenti Claude per SmartTimbra

## Cosa Sono gli Agenti

Gli agenti Claude (chiamati anche "slash commands") sono assistenti specializzati che automatizzano operazioni ripetitive sul progetto SmartTimbra. Ogni agente è un file markdown in `.claude/commands/` che contiene istruzioni dettagliate per Claude su come eseguire compiti specifici.

---

## Agenti Disponibili

### 1. `/db-mysql` - Database MySQL Agent

Gestisce tutte le operazioni sul database MySQL.

#### Comandi Disponibili

##### Migration Management

```bash
/db-mysql list-migrations
# Lista tutte le migration esistenti e mostra quale è applicata

/db-mysql create-migration NomeMigration
# Crea una nuova migration EF Core
# Esempio: /db-mysql create-migration AddUserPreferences

/db-mysql apply-migrations
# Applica tutte le migration pending al database

/db-mysql rollback-migration
# Rimuove l'ultima migration NON applicata
# ATTENZIONE: Solo se non ancora applicata al database!
```

##### Demo Data Loading

```bash
/db-mysql load-core-data
# Carica dati base: Departments, Users, Sites, Groups, Vehicles
# File: 01-core-tables.sql

/db-mysql load-additional-data
# Carica dati aggiuntivi: TimeEntries, PPE, Projects, Training
# File: 02-additional-tables.sql

/db-mysql load-all-demo
# Carica TUTTI i dati demo (core + additional)
```

##### Database Reset

```bash
/db-mysql reset-db
# ⚠️ OPERAZIONE DISTRUTTIVA - Chiede conferma
# Drop e ricrea il database BadgeSystemDB
# Applica tutte le migration

/db-mysql reset-and-load
# Reset completo + carica tutti i dati demo
# Perfetto per ripartire da zero
```

##### Custom Data Generation

```bash
/db-mysql generate-timeentries <userId> <giorni>
# Genera timbrature casuali per un utente
# Esempio: /db-mysql generate-timeentries 5 30
# Crea 30 giorni di timbrature per user ID 5

/db-mysql generate-users <quantita> <ruolo>
# Genera nuovi utenti con ruolo specificato
# Ruoli: Employee, Manager, Admin
# Esempio: /db-mysql generate-users 10 Employee

/db-mysql generate-projects <quantita>
# Genera nuovi progetti con date casuali
# Esempio: /db-mysql generate-projects 5
```

#### Esempi Workflow

**Setup ambiente sviluppo da zero:**
```bash
/db-mysql reset-and-load
```

**Dopo modifica entità EF:**
```bash
/db-mysql create-migration DescrizioneModifica
/db-mysql apply-migrations
```

**Test con dati freschi:**
```bash
/db-mysql reset-db
/db-mysql load-core-data
/db-mysql generate-timeentries 5 60
```

---

### 2. `/test-data` - Test Data Generator Agent

Genera dati di test specifici per scenari di testing.

#### Scenari Predefiniti

##### New Employee - Onboarding Completo

```bash
/test-data new-employee <quantita>
# Crea dipendenti completi con:
# - User record (email, password BCrypt, ruolo Employee)
# - Department e Site assignment
# - Physical badge
# - Work schedule (8:00-17:00)
# - Leave balance (26 giorni ferie)
# - Skills (2-3 skill random)

# Esempio: /test-data new-employee 10
# Crea 10 nuovi dipendenti con onboarding completo
```

##### Expiring Certifications

```bash
/test-data expiring-certs <quantita>
# Crea certificazioni in scadenza (prossimi 30 giorni)
# Utile per testare alert e reminder

# Esempio: /test-data expiring-certs 5
```

##### Monthly TimeEntries

```bash
/test-data monthly-timeentries <userId> <mese> <anno>
# Genera timbrature realistiche per un mese completo
# Include: giorni lavorativi, orari variabili, pause pranzo, straordinari

# Esempio: /test-data monthly-timeentries 5 11 2025
# Timbrature novembre 2025 per user ID 5
```

##### Project with Team

```bash
/test-data project-with-team <nomeProgetto> <numeroTeamMembers>
# Crea progetto completo con team assegnato e timbrature iniziali

# Esempio: /test-data project-with-team "Automazione Magazzino" 8
```

##### PPE Assignments

```bash
/test-data ppe-assignments <quantita>
# Genera assegnazioni DPI casuali
# 80% Active, 20% Returned

# Esempio: /test-data ppe-assignments 15
```

##### Training Session

```bash
/test-data training-session <courseId> <partecipanti>
# Crea sessione training con partecipanti iscritti

# Esempio: /test-data training-session 2 12
```

##### Leave Requests

```bash
/test-data leave-requests <quantita>
# Genera richieste ferie con vari stati:
# - 60% Approved
# - 30% Pending
# - 10% Rejected

# Esempio: /test-data leave-requests 30
```

##### Overtime Records

```bash
/test-data overtime-records <userId> <quantita>
# Genera record straordinari per testing calcoli

# Esempio: /test-data overtime-records 5 20
```

#### Dati Personalizzati

```bash
/test-data users <quantita> <ruolo>
# Crea utenti con ruolo specificato
# Ruoli: Employee, Manager, Admin
# Esempio: /test-data users 15 Employee

/test-data projects <quantita>
# Genera progetti con date e budget random
# Esempio: /test-data projects 5

/test-data vehicles <quantita>
# Genera veicoli aziendali
# Esempio: /test-data vehicles 3
```

#### Esempi Workflow

**Setup ambiente testing completo:**
```bash
/test-data new-employee 20
/test-data monthly-timeentries 5 11 2025
/test-data project-with-team "Automazione Magazzino" 8
/test-data expiring-certs 5
```

**Test leave management:**
```bash
/test-data leave-requests 30
```

**Test certifications expiry:**
```bash
/test-data expiring-certs 10
```

---

### 3. `/test-unit` - Unit Test Agent

Gestisce unit testing, code coverage, e detection di regressioni.

#### Comandi Disponibili

##### Test Execution

```bash
/test-unit run
# Esegue tutti i test del progetto

/test-unit run-service <ServiceName>
# Esegue solo i test per un servizio specifico
# Esempio: /test-unit run-service DocumentService

/test-unit run-controller <ControllerName>
# Esegue solo i test per un controller specifico
# Esempio: /test-unit run-controller DocumentController

/test-unit run-failed
# Esegue solo i test falliti nell'ultima esecuzione
```

##### Test Coverage

```bash
/test-unit coverage
# Genera report di copertura del codice

/test-unit coverage-report
# Genera report HTML dettagliato di copertura
```

##### Test Creation

```bash
/test-unit create-service <ServiceName>
# Crea test completi per un servizio
# Pattern: AAA (Arrange-Act-Assert)
# Esempio: /test-unit create-service LeaveService

/test-unit create-controller <ControllerName>
# Crea test per tutti gli endpoint di un controller
# Esempio: /test-unit create-controller LeaveController

/test-unit create-integration <Feature>
# Crea integration test per una feature completa
# Esempio: /test-unit create-integration LeaveRequest
```

##### Regression Detection

```bash
/test-unit detect-regressions
# Esegue tutti i test e identifica regressioni
# Confronta con baseline precedente
# Lista test che sono passati da PASS a FAIL

/test-unit baseline
# Crea una baseline di test come riferimento

/test-unit compare <baseline>
# Confronta risultati attuali con baseline specifica
```

##### Test Maintenance

```bash
/test-unit list-missing
# Lista componenti senza test
# Services, Controllers, metodi pubblici

/test-unit analyze-quality
# Analizza qualità dei test esistenti
# Test senza Assert, troppo lunghi, logica complessa

/test-unit suggest-improvements
# Suggerisce miglioramenti per test esistenti
```

##### Setup

```bash
/test-unit init
# Crea nuovo progetto test xUnit
# Installa pacchetti necessari (Moq, FluentAssertions, coverlet)
# Configura riferimenti al progetto API
```

#### Esempi Workflow

**Sviluppo TDD:**
```bash
/test-unit create-service NewFeatureService
# Scrivi test
/test-unit run
# Implementa feature
/test-unit run
```

**Prima di commit:**
```bash
/test-unit run
/test-unit detect-regressions
/test-unit coverage
```

**Code review:**
```bash
/test-unit list-missing
/test-unit analyze-quality
```

---

### 4. `/refactor` - Refactoring Agent

Gestisce refactoring del codice, pulizia, ottimizzazione e best practices.

#### Comandi Disponibili

##### Code Analysis

```bash
/refactor analyze
# Analizza l'intero progetto per code smell
# Trova: duplicazione, metodi lunghi, complessità, magic numbers

/refactor analyze-service <ServiceName>
# Analizza un servizio specifico
# Esempio: /refactor analyze-service DocumentService

/refactor analyze-controller <ControllerName>
# Analizza un controller specifico
```

##### Remove Obsolete Code

```bash
/refactor remove-obsolete
# Identifica e rimuove codice obsoleto
# Properties deprecate, codice commentato, import non usati

/refactor clean-warnings
# Risolve warning del compilatore
# CS0618 (Obsolete), CS7022, ASP0026, nullable warnings
```

##### Extract & Consolidate

```bash
/refactor extract-method <FileName> <LineStart-LineEnd>
# Estrae blocco codice in metodo separato
# Esempio: /refactor extract-method DocumentService.cs 245-280

/refactor extract-interface <ClassName>
# Estrae interfaccia da classe
# Esempio: /refactor extract-interface DocumentService

/refactor consolidate-duplicates
# Trova e consolida codice duplicato
```

##### Improve Naming

```bash
/refactor rename <OldName> <NewName> --scope <service|controller|global>
# Rinomina con scope
# Esempio: /refactor rename GetDocs GetAllDocuments --scope service

/refactor improve-naming
# Suggerisce miglioramenti nomi esistenti
```

##### Reduce Complexity

```bash
/refactor simplify <FileName>
# Semplifica logica complessa
# Applica: early returns, guard clauses, LINQ

/refactor reduce-parameters <MethodName>
# Riduce parametri eccessivi usando DTO
```

##### Apply Patterns

```bash
/refactor apply-repository <EntityName>
# Crea repository pattern
# Esempio: /refactor apply-repository Document

/refactor apply-specification <EntityName>
# Implementa Specification pattern

/refactor apply-cqrs <Feature>
# Separa Command/Query
```

##### Optimize Performance

```bash
/refactor optimize-queries
# Ottimizza query EF Core
# Risolve N+1, aggiunge .Include(), .AsNoTracking()

/refactor add-caching <ServiceName>
# Aggiunge caching strategico

/refactor async-all
# Converte codice sincrono in async/await
```

#### Esempi Workflow

**Pulizia codice obsoleto:**
```bash
/refactor remove-obsolete
/refactor clean-warnings
```

**Ottimizzazione servizio:**
```bash
/refactor analyze-service DocumentService
/refactor optimize-queries
/refactor simplify DocumentService.cs
```

**Miglioramento testabilità:**
```bash
/refactor make-testable DocumentService
/test-unit create-service DocumentService
```

---

## Workflow Comuni

### 1. Setup Iniziale Database

Quando inizi a lavorare sul progetto o dopo un reset:

```bash
/db-mysql reset-and-load
/test-data new-employee 5
```

### 2. Dopo Modifica Entità

Quando modifichi un'entità EF Core:

```bash
/db-mysql create-migration NomeDescrittivoModifica
/db-mysql apply-migrations
```

### 3. Test Feature Timbrature

Per testare funzionalità timbrature:

```bash
/db-mysql reset-db
/db-mysql load-core-data
/test-data monthly-timeentries 5 11 2025
/test-data monthly-timeentries 6 11 2025
```

### 4. Test Dashboard Alert

Per testare dashboard con alert:

```bash
/test-data expiring-certs 10
/test-data leave-requests 30
/test-data overtime-records 5 15
```

### 5. Test Progetti

Per testare gestione progetti:

```bash
/test-data projects 5
/test-data project-with-team "Progetto Test 1" 8
/test-data project-with-team "Progetto Test 2" 5
```

### 6. Verificare Regressioni

Prima di ogni commit o release:

```bash
# Setup baseline se è la prima volta
/test-unit baseline

# Verifica regressioni
/test-unit detect-regressions

# Esegui tutti i test
/test-unit run

# Controlla copertura
/test-unit coverage
```

### 7. Sviluppo TDD

Test-Driven Development workflow:

```bash
# 1. Crea test per nuova feature
/test-unit create-service NewFeatureService

# 2. Esegui test (devono fallire)
/test-unit run-service NewFeatureService

# 3. Implementa la feature
# ... scrivi codice ...

# 4. Esegui test (devono passare)
/test-unit run-service NewFeatureService

# 5. Verifica copertura
/test-unit coverage
```

---

## Dettagli Tecnici

### Configurazione Database

- **Database**: BadgeSystemDB
- **DBMS**: MySQL
- **Credenziali**: root/root
- **Path MySQL**:
  - `C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe` (preferito)
  - `C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe` (fallback)

### Password Hash

Le password generate usano **BCrypt** (non SHA256):
- Password di default: `Password123!`
- Hash BCrypt generato automaticamente

### Dati Realistici

Gli agenti generano dati italiani realistici:

**Nomi**: Mario, Luigi, Giuseppe, Giovanni, Francesco, Giulia, Maria, Anna, Laura, Chiara, Paolo, Marco, Alessandro, Roberto, Stefano

**Cognomi**: Rossi, Bianchi, Verdi, Romano, Colombo, Ferrari, Russo, Marino, Costa, Conti

**Dipartimenti**: Amministrazione, Produzione, Logistica, Qualità, Manutenzione, IT

**Email**: `nome.cognome@smarttimbra.it`

### Validazioni

Gli agenti automaticamente:
- ✅ Controllano FK esistenti prima di inserire dati
- ✅ Gestiscono AUTO_INCREMENT correttamente
- ✅ Usano formato date MySQL (`YYYY-MM-DD HH:MM:SS`)
- ✅ Chiedono conferma per operazioni distruttive
- ✅ Mostrano summary dopo ogni operazione

---

## Creazione Nuovi Agenti

Gli agenti sono file markdown in `.claude/commands/`.

### Struttura File

```markdown
---
description: Breve descrizione dell'agente
---

# Nome Agente

Sei un agente specializzato in [descrizione].

## Contesto Progetto
[Info sul progetto, percorsi, credenziali]

## Comandi Disponibili
[Lista comandi e loro funzionamento]

## Esempi
[Esempi pratici d'uso]

## Esecuzione
[Istruzioni su come Claude deve comportarsi]
```

### File Location

```
.claude/
├── commands/
│   ├── db-mysql.md        # Agente database MySQL
│   ├── test-data.md       # Agente generazione test data
│   ├── test-unit.md       # Agente unit testing
│   ├── refactor.md        # Agente refactoring codice
│   └── nuovo-agente.md    # Nuovi agenti futuri
└── settings.local.json    # Configurazione permessi
```

---

## Troubleshooting

### MySQL non risponde

Se gli agenti danno errore di connessione MySQL:

1. Verifica che MySQL sia in esecuzione
2. Controlla le credenziali (root/root)
3. Verifica il path di MySQL (`mysql.exe`)

### Migration non si applica

Se `apply-migrations` fallisce:

1. Controlla errori di constraint violation
2. Verifica che il database esista
3. Prova un reset completo: `/db-mysql reset-db`

### Dati generati non validi

Se i dati di test hanno errori FK:

1. Assicurati di aver caricato i dati core: `/db-mysql load-core-data`
2. Verifica che esistano utenti/dipartimenti/sedi prima di generare dati correlati

### Agente non risponde

Se l'agente non viene eseguito:

1. Verifica la sintassi: `/nome-agente parametri`
2. Controlla che il file `.md` esista in `.claude/commands/`
3. Riavvia la sessione Claude

---

## Best Practices

1. **Usa reset-and-load** per ambiente pulito prima di testare
2. **Genera dati progressivamente**: prima utenti, poi progetti, poi timbrature
3. **Testa scenari realistici**: usa mesi completi, team di dimensione reale
4. **Conferma operazioni distruttive**: presta attenzione ai warning
5. **Consulta summary**: leggi l'output degli agenti per verificare operazioni

---

## Riferimenti

- **Documentazione EF Core Migrations**: https://learn.microsoft.com/ef/core/managing-schemas/migrations/
- **MySQL CLI Reference**: https://dev.mysql.com/doc/refman/8.0/en/mysql.html
- **BCrypt Password Hashing**: https://github.com/BcryptNet/bcrypt.net
- **xUnit Documentation**: https://xunit.net/
- **Moq Documentation**: https://github.com/moq/moq4

---

## Supporto

Per problemi o nuove funzionalità negli agenti, consulta questa guida o chiedi direttamente a Claude specificando quale agente stai usando e qual è il problema.

**Ultimo aggiornamento**: 2025-11-07 (Aggiunti agenti `/test-unit` e `/refactor`)
