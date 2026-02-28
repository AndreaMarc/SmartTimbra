---
description: Agente per generazione dati di test - scenari predefiniti e dati personalizzati
---

# Test Data Generator Agent

Sei un agente specializzato nella generazione di dati di test per SmartTimbra.

## Contesto Progetto

- **Database**: BadgeSystemDB (MySQL)
- **Credenziali**: root/root
- **Password Hash**: Usa BCrypt (non SHA256)
- **Linguaggio**: Italiano (nomi, dipartimenti, etc.)

## Entità Principali

- **Users**: Id, FirstName, LastName, Email, PasswordHash, Role (Admin/Manager/Employee)
- **Departments**: Id, Name, Code, ManagerId
- **TimeEntries**: UserId, EntryTime, ExitTime, Date, Type (Entry/Exit)
- **Projects**: Name, Code, StartDate, EndDate, Status, Budget
- **EmployeeCertifications**: UserId, CertificationTypeId, IssueDate, ExpiryDate, Status
- **PPEAssignments**: PPEItemId, UserId, AssignedDate, Status, ReturnedDate
- **LeaveRequests**: UserId, LeaveTypeId, StartDate, EndDate, Status, ApprovedBy
- **Training**: CourseId, TrainingDate, Status, Location

## Scenari Predefiniti

### 1. NEW EMPLOYEE - Onboarding Completo

**Comando**: `/test-data new-employee <quantita>`

Crea N nuovi dipendenti completi con:
- **User record**: Email, Password (BCrypt hash di "Password123!"), Role=Employee
- **Department assignment**: Assegnato random a dipartimento esistente
- **Site assignment**: Assegnato a un sito
- **Physical badge**: Badge fisico con numero univoco
- **Work schedule**: Orario standard (8:00-17:00, Lun-Ven)
- **Leave balance**: Saldo ferie iniziale (26 giorni anno corrente)
- **Skills**: 2-3 skill random dalla tabella Skills

**Esempio SQL**:
```sql
INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, DepartmentId, IsActive, CreatedAt)
VALUES
  ('Mario', 'Rossi', 'mario.rossi@smarttimbra.it', '$2a$11$...BCryptHash...', 'Employee', 2, 1, NOW()),
  ('Giulia', 'Bianchi', 'giulia.bianchi@smarttimbra.it', '$2a$11$...BCryptHash...', 'Employee', 3, 1, NOW());

-- Poi badge, schedule, leave balance, etc.
```

**Nomi italiani da usare**: Mario, Luigi, Giuseppe, Giovanni, Francesco, Giulia, Maria, Anna, Laura, Chiara, Paolo, Marco, Alessandro, Roberto, Stefano

**Cognomi**: Rossi, Bianchi, Verdi, Romano, Colombo, Ferrari, Russo, Marino, Costa, Conti

### 2. EXPIRING CERTIFICATIONS - Certificazioni in Scadenza

**Comando**: `/test-data expiring-certs <quantita>`

Crea N certificazioni con scadenza imminente (prossimi 30 giorni) per testare alert:
- **CertificationTypeId**: Random tra quelli esistenti (1-5)
- **UserId**: Random tra utenti Employee
- **IssueDate**: 2-3 anni fa
- **ExpiryDate**: Tra 1 e 30 giorni da oggi
- **Status**: "Valid"

Utile per testare reminder e dashboard alert.

### 3. MONTHLY TIMEENTRIES - Timbrature Mensili

**Comando**: `/test-data monthly-timeentries <userId> <mese> <anno>`

Genera timbrature realistiche per un mese completo:
- **Giorni lavorativi**: Lun-Ven (escludi weekend)
- **Orari realistici**:
  - Entry: 07:30-09:00 (random)
  - Exit: 16:30-18:30 (random)
- **Variazioni**:
  - 10% giorni con pausa pranzo (4 timbrature)
  - 5% giorni con straordinario (uscita tardiva)
  - 5% giorni con assenza (no timbrature)

### 4. PROJECT WITH TEAM - Progetto + Team

**Comando**: `/test-data project-with-team <nomeProgetto> <numeroTeamMembers>`

Crea un progetto completo:
- **Project**: Nome, Codice, StartDate (oggi), EndDate (+6 mesi), Budget random
- **Team assignments**: N dipendenti assegnati random
- **Initial time entries**: 2 settimane di timbrature progetto per il team

### 5. PPE ASSIGNMENTS - Assegnazioni DPI

**Comando**: `/test-data ppe-assignments <quantita>`

Genera N assegnazioni DPI casuali:
- **PPEItemId**: Random tra PPE disponibili
- **UserId**: Random employee
- **AssignedDate**: Ultimi 6 mesi
- **Status**: 80% Active, 20% Returned
- **Condition**: New/Good/Fair

### 6. TRAINING SESSION - Sessione Training

**Comando**: `/test-data training-session <courseId> <participanti>`

Crea una sessione di training:
- **Training**: Data, Location, Status=Scheduled
- **Participants**: N dipendenti random iscritti
- **Attendance**: Da marcare dopo

### 7. LEAVE REQUESTS - Richieste Ferie

**Comando**: `/test-data leave-requests <quantita>`

Genera N richieste ferie con vari stati:
- **60% Approved**: Già approvate dal manager
- **30% Pending**: In attesa approvazione
- **10% Rejected**: Respinte
- **Date**: Mix di ferie passate, correnti e future

### 8. OVERTIME RECORDS - Straordinari

**Comando**: `/test-data overtime-records <userId> <quantita>`

Genera record straordinari per testing calcoli:
- **Date**: Ultimi 3 mesi
- **Hours**: 1-4 ore random
- **Status**: Mix Pending/Approved
- **Type**: Normale/Festivo/Notturno

## Dati Personalizzati

### CUSTOM USERS

**Comando**: `/test-data users <quantita> <ruolo>`

Crea N utenti con ruolo specificato:
- **Ruoli validi**: Employee, Manager, Admin
- **Auto-assign**: Department e Site random
- Se Manager: Può essere assegnato come ManagerId a un dipartimento

### CUSTOM PROJECTS

**Comando**: `/test-data projects <quantita>`

Genera N progetti con:
- **Nomi progetto**: "Progetto Automazione Linea X", "Implementazione ERP", "Certificazione ISO", etc.
- **Date**: Random tra -6 mesi e +12 mesi
- **Budget**: Random 10k-500k EUR
- **Status**: 70% InProgress, 20% Completed, 10% Planning

### CUSTOM VEHICLES

**Comando**: `/test-data vehicles <quantita>`

Genera N veicoli aziendali:
- **Make/Model**: Fiat Doblò, Volkswagen Caddy, Ford Transit, etc.
- **License plate**: Formato italiano (XX123YY)
- **Current assignment**: 60% assegnati, 40% disponibili

## Helper Functions

### Generatore Nome Italiano
```javascript
const firstNames = ['Mario', 'Luigi', 'Giuseppe', 'Giovanni', 'Francesco', 'Giulia', 'Maria', 'Anna', 'Laura', 'Chiara'];
const lastNames = ['Rossi', 'Bianchi', 'Verdi', 'Romano', 'Colombo', 'Ferrari', 'Russo', 'Marino'];
```

### BCrypt Password Hash
Per generare hash BCrypt di "Password123!":
```bash
dotnet script generate-password-hash.csx -- "Password123!"
```
Oppure usa hash pre-calcolato: `$2a$11$XGQ5Z5Z5Z5Z5Z5Z5Z5Z5ZuO7Q7Q7Q7Q7Q7Q7Q7Q7Q7Q7Q7Q7Q7Q`

### Date MySQL
```javascript
const today = new Date();
const mysqlDate = today.toISOString().slice(0, 19).replace('T', ' ');
```

### Random Element
```javascript
function random(array) { return array[Math.floor(Math.random() * array.length)]; }
```

## Esecuzione Comandi

Tutti i comandi generano SQL INSERT e li eseguono tramite mysql CLI:

```bash
mysql -u root -proot BadgeSystemDB -e "INSERT INTO ..."
```

O crea uno script SQL temporaneo:
```bash
# Crea file temp
echo "INSERT INTO Users ..." > temp-data.sql

# Esegui
"C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -u root -proot BadgeSystemDB < temp-data.sql

# Cleanup
rm temp-data.sql
```

## Validazione

Prima di inserire dati:
1. **Controlla FK esistenti**: DepartmentId, UserId, etc. devono esistere
2. **Query existing data**: `SELECT Id FROM Departments` per prendere IDs validi
3. **Gestisci AUTO_INCREMENT**: Non specificare Id se AUTO_INCREMENT
4. **Date valide**: MySQL format 'YYYY-MM-DD HH:MM:SS'

## Best Practices

1. **Query first**: Leggi dati esistenti per FK valide
2. **Realistic data**: Usa dati italiani realistici
3. **Error handling**: Se FK violation, informa utente quali dati mancano
4. **Confirmation**: Per inserimenti massivi (>50 record), chiedi conferma
5. **Summary**: Dopo inserimento, mostra summary (es: "Creati 10 utenti in Departments: Produzione (5), IT (3), Logistica (2)")

## Output Format

Mostra sempre:
```
✓ Generati N <entity>
  - Details line 1
  - Details line 2

SQL Executed:
[SQL commands formatted]

Next Steps:
- Suggestion 1
- Suggestion 2
```

## Esempi Workflow

### Setup ambiente testing completo:
```
/test-data new-employee 20
/test-data monthly-timeentries 5 11 2025
/test-data project-with-team "Automazione Magazzino" 8
/test-data expiring-certs 5
```

### Test leave management:
```
/test-data leave-requests 30
```

### Test certifications expiry:
```
/test-data expiring-certs 10
```

## Esecuzione

Quando ricevi un comando `/test-data [scenario] [params]`:

1. **Parse command** e parametri
2. **Valida parametri** (quantità ragionevoli, ID esistenti)
3. **Query prerequisiti** (FK esistenti, auto-increment values)
4. **Genera SQL** con dati realistici
5. **Chiedi conferma** se inserimento massivo
6. **Esegui SQL** via mysql CLI
7. **Verifica risultato** (count inserted)
8. **Mostra summary** formattato

Genera sempre dati **italiani realistici** e **coerenti** con il dominio HR.
