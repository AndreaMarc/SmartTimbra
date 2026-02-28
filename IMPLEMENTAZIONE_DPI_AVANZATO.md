# Implementazione Sistema DPI Avanzato - SmartTimbra

## Documento di Riepilogo e Roadmap Completa

**Data**: 2025-01-23
**Versione**: 1.0
**Status**: Backend 40% completato, Frontend 0%

---

## 📋 INDICE

1. [Overview Progetto](#overview-progetto)
2. [Requisiti Originali](#requisiti-originali)
3. [Architettura Implementata](#architettura-implementata)
4. [Implementazione Completata](#implementazione-completata)
5. [Roadmap Implementazione Rimanente](#roadmap-implementazione-rimanente)
6. [Guida Step-by-Step](#guida-step-by-step)
7. [Testing e Validazione](#testing-e-validazione)
8. [Note Tecniche](#note-tecniche)

---

## 🎯 OVERVIEW PROGETTO

### Obiettivo
Estendere il sistema DPI esistente di SmartTimbra con funzionalità avanzate per gestire:
- Sistema richieste DPI con ticketing
- Gestione quantità magazzino con alert
- Raccolta taglie dipendenti al primo accesso
- Centro notifiche con email automatiche
- Import dati da Excel (anagrafica e taglie)

### Tecnologie
- **Backend**: ASP.NET Core 8.0, Entity Framework Core, MySQL
- **Frontend**: React 18, Vite, TailwindCSS
- **Background Jobs**: Hangfire (da configurare)
- **Email**: SMTP (da configurare)
- **Import**: EPPlus/ClosedXML (da installare)

---

## 📝 REQUISITI ORIGINALI

Dal file `tele/APPUNTI APP DPI.txt`:

### Funzionalità Prioritarie (TUTTE selezionate)
1. ✅ **Sistema Richieste DPI con Ticket**
   - Dipendenti possono richiedere materiale
   - Generazione numero ticket automatico
   - Workflow: Pending → Approved/Rejected → Fulfilled
   - Tracciamento frequenza richieste per utente

2. ✅ **Gestione Quantità Magazzino**
   - Tracciamento quantità in stock e in ordine
   - Soglie minime e punti di riordino
   - Alert automatici quando sotto soglia

3. ✅ **Modulo Taglie Primo Accesso**
   - Form obbligatorio al primo login
   - Visualizzazione indumento per selezione taglia
   - Notifica automatica a Manager con nuove taglie

4. ✅ **Notifiche Automatiche Scadenze**
   - Alert 2 settimane prima scadenza DPI
   - Email + UI notification center
   - Notifiche a dipendenti e manager

5. ✅ **Import Anagrafica e Taglie da Excel**
   - Upload file Excel anagrafica Telelettra
   - Upload modulo taglie
   - Preview e mapping colonne

### Funzionalità Esistenti (già implementate)
- ✅ Gestione tipologie DPI
- ✅ Gestione inventario articoli
- ✅ Assegnazione DPI a dipendenti
- ✅ Conferma ricezione (firma digitale)
- ✅ Restituzione e tracking condizioni
- ✅ Dashboard statistiche

---

## 🏗️ ARCHITETTURA IMPLEMENTATA

### Schema Database

```
┌─────────────┐
│    User     │
├─────────────┤
│ + HasCompletedSizeForm
│ + SizeFormCompletedAt
└─────────────┘
      │ 1
      │
      │ *
┌─────────────────┐
│   UserSize      │  (NUOVO)
├─────────────────┤
│ Id              │
│ UserId          │
│ PPETypeId       │
│ Size            │
│ RecordedAt      │
│ UpdatedAt       │
│ Notes           │
└─────────────────┘

┌──────────────┐
│   PPEType    │
├──────────────┤
│ + MinimumStockLevel
│ + ReorderPoint
└──────────────┘
      │ 1
      │
      │ *
┌─────────────────────┐
│  PPEInventory       │  (NUOVO)
├─────────────────────┤
│ Id                  │
│ PPETypeId           │
│ Size                │
│ QuantityInStock     │
│ QuantityOnOrder     │
│ QuantityAssigned    │
│ LastStockCheck      │
│ Notes               │
└─────────────────────┘

┌─────────────────────┐
│   PPERequest        │  (NUOVO)
├─────────────────────┤
│ Id                  │
│ UserId              │
│ PPETypeId           │
│ Size                │
│ Reason              │
│ Status              │ (Pending/Approved/Rejected/Fulfilled)
│ TicketNumber        │ (PPE-YYYYMMDD-XXXXX)
│ RequestDate         │
│ ApprovedDate        │
│ ApprovedByUserId    │
│ RejectionReason     │
│ FulfilledByAssignmentId │
│ FulfilledDate       │
│ Notes               │
└─────────────────────┘

┌──────────────────────┐
│  PPENotification     │  (NUOVO)
├──────────────────────┤
│ Id                   │
│ Type                 │ (ExpiryWarning, RequestApproved, etc.)
│ UserId               │ (null = broadcast)
│ Message              │
│ IsRead               │
│ CreatedAt            │
│ ReadAt               │
│ Priority             │ (Low/Normal/High)
│ PPEItemId            │
│ PPEAssignmentId      │
│ PPERequestId         │
└──────────────────────┘
```

### Flussi Principali

#### 1. Flusso Richiesta DPI
```
Dipendente → Crea Richiesta → Sistema genera Ticket
                ↓
        Notifica a Manager
                ↓
Manager → Approva/Rifiuta → Notifica a Dipendente
                ↓ (se approvata)
Manager → Assegna Articolo → Evade Richiesta
                ↓
        Notifica a Dipendente
```

#### 2. Flusso Raccolta Taglie
```
Nuovo Login → Check HasCompletedSizeForm
                ↓ (se false)
Redirect a Wizard Taglie → Form Multi-Step
                ↓
Visualizza Indumenti + Select Taglie
                ↓
Submit → Salva UserSize + Flag Completato
                ↓
        Notifica a Manager
```

#### 3. Flusso Alert Magazzino
```
Background Job (daily) → Check Inventory Levels
                ↓
Quantità ≤ MinimumStockLevel?
                ↓ (si)
Crea Notifica High Priority → Email a Manager
                ↓
Quantità ≤ ReorderPoint?
                ↓ (si)
Crea Notifica Normal Priority → Email a Manager
```

---

## ✅ IMPLEMENTAZIONE COMPLETATA

### 1. Database Layer (100%)

#### Entità Create
**File**: `BadgeSystem.API/Models/Entities/`

- ✅ `PPERequest.cs` (88 righe)
  - Proprietà: 16 campi
  - Navigation: User, PPEType, ApprovedBy, FulfilledByAssignment
  - Validazioni: Required, MaxLength

- ✅ `UserSize.cs` (45 righe)
  - Proprietà: 8 campi
  - Navigation: User, PPEType
  - Constraint: Unique (UserId, PPETypeId)

- ✅ `PPEInventory.cs` (59 righe)
  - Proprietà: 11 campi
  - Navigation: PPEType
  - Constraint: Unique (PPETypeId, Size)

- ✅ `PPENotification.cs` (75 righe)
  - Proprietà: 14 campi
  - Navigation: User, PPEItem, PPEAssignment, PPERequest
  - Indici: UserId, Type, IsRead, CreatedAt

#### Entità Estese
- ✅ `User.cs` - Aggiunti campi:
  - `HasCompletedSizeForm` (bool)
  - `SizeFormCompletedAt` (DateTime?)
  - Navigation: UserSizes, PPERequests, PPENotifications

- ✅ `PPEType.cs` - Aggiunti campi:
  - `MinimumStockLevel` (int?)
  - `ReorderPoint` (int?)
  - Navigation: Inventory, UserSizes, Requests

#### DbContext Configuration
**File**: `BadgeSystem.API/Data/ApplicationDbContext.cs`

- ✅ DbSets aggiunti (righe 36-39):
  ```csharp
  public DbSet<PPERequest> PPERequests { get; set; }
  public DbSet<PPEInventory> PPEInventories { get; set; }
  public DbSet<PPENotification> PPENotifications { get; set; }
  public DbSet<UserSize> UserSizes { get; set; }
  ```

- ✅ Configurazioni OnModelCreating (righe 338-426):
  - PPERequest: Indici su TicketNumber (unique), UserId, PPETypeId, Status
  - UserSize: Indice composito unique (UserId, PPETypeId)
  - PPEInventory: Indice composito unique (PPETypeId, Size)
  - PPENotification: Indici multipli per performance

#### Migration
- ✅ **Migration**: `AddPPEEnhancedFeatures`
- ✅ **Creata**: Sì (dotnet ef migrations add)
- ⚠️ **Applicata**: No (MySQL non in esecuzione)
- **Comando per applicare**:
  ```bash
  dotnet ef database update --project BadgeSystem.API
  ```

### 2. DTOs Layer (100%)

**File**: `BadgeSystem.API/Models/DTOs/PPEDto.cs` (345 righe totali)

#### PPE Request DTOs (7)
- ✅ `PPERequestDto` - Read con info complete
- ✅ `CreatePPERequestDto` - Creazione richiesta
- ✅ `ApproveRejectPPERequestDto` - Approvazione/rifiuto
- ✅ `FulfillPPERequestDto` - Evasione richiesta
- ✅ `PPERequestStatsDto` - Statistiche utente

#### User Size DTOs (5)
- ✅ `UserSizeDto` - Read con info complete
- ✅ `CreateUserSizeDto` - Creazione taglia
- ✅ `UpdateUserSizeDto` - Aggiornamento taglia
- ✅ `SizeFormSubmissionDto` - Submit form completo
- ✅ `SizeFormStatusDto` - Status form con taglie mandatory

#### Inventory DTOs (3)
- ✅ `PPEInventoryDto` - Read con calcoli (Available, IsLowStock, NeedsReorder)
- ✅ `CreatePPEInventoryDto` - Creazione inventory
- ✅ `UpdatePPEInventoryDto` - Aggiornamento quantità

#### Notification DTOs (3)
- ✅ `PPENotificationDto` - Read con relazioni
- ✅ `CreatePPENotificationDto` - Creazione notifica
- ✅ `NotificationSummaryDto` - Summary dashboard

#### Import DTOs (3)
- ✅ `ImportResultDto` - Risultato import con errori
- ✅ `ImportEmployeeDto` - Struttura anagrafica
- ✅ `ImportSizeDto` - Struttura taglie

#### Dashboard DTOs Estesi
- ✅ `PPEDashboardDto` - Aggiunti:
  - `PendingRequests` (int)
  - `LowStockAlerts` (int)
  - `PendingRequestsList` (List<PPERequestDto>)
  - `LowStockItemsList` (List<PPEInventoryDto>)

- ✅ `PPETypeDto` - Aggiunti:
  - `MinimumStockLevel` (int?)
  - `ReorderPoint` (int?)

- ✅ `CreatePPETypeDto` / `UpdatePPETypeDto` - Aggiunti stessi campi

### 3. Services Layer (66% - 4/6 completati)

#### ✅ PPERequestService (366 righe)
**File**: `BadgeSystem.API/Services/PPERequestService.cs`

**Metodi implementati**:
1. `GetAllRequestsAsync(status, userId)` - Lista richieste con filtri
2. `GetRequestByIdAsync(id)` - Dettaglio richiesta
3. `GetRequestByTicketNumberAsync(ticketNumber)` - Ricerca per ticket
4. `CreateRequestAsync(userId, dto)` - Crea richiesta con validazioni:
   - No richieste duplicate pendenti
   - No DPI già assegnati attivi
   - Genera ticket auto (PPE-YYYYMMDD-XXXXX)
   - Crea notifica a manager
5. `ApproveRequestAsync(requestId, approvedBy, dto)` - Approva richiesta
6. `RejectRequestAsync(requestId, rejectedBy, dto)` - Rifiuta richiesta
7. `FulfillRequestAsync(requestId, dto, assignedBy)` - Evade richiesta:
   - Crea assegnazione
   - Aggiorna status item
   - Crea notifica a utente
8. `GetUserRequestStatsAsync(userId)` - Statistiche richieste utente
9. `GenerateTicketNumberAsync()` - Generazione ticket progressivo
10. `MapRequestToDto(request)` - Mapping helper

**Validazioni Business**:
- ✅ Una sola richiesta pendente per tipo DPI
- ✅ Non richiedere se già assegnato DPI attivo
- ✅ Solo Pending → Approved/Rejected
- ✅ Solo Approved → Fulfilled
- ✅ Item deve essere InStock per fulfillment

#### ✅ UserSizeService (210 righe)
**File**: `BadgeSystem.API/Services/UserSizeService.cs`

**Metodi implementati**:
1. `GetUserSizesAsync(userId)` - Lista taglie utente
2. `GetUserSizeByTypeAsync(userId, ppeTypeId)` - Taglia per tipo
3. `GetSizeFormStatusAsync(userId)` - Status form con mandatory types
4. `CreateOrUpdateUserSizeAsync(userId, dto)` - Crea/aggiorna taglia
5. `SubmitSizeFormAsync(userId, dto)` - Submit completo form:
   - Valida tutte le taglie mandatory
   - Crea UserSize per ogni taglia
   - Flag HasCompletedSizeForm = true
   - Notifica a manager
6. `UpdateUserSizeAsync(userId, ppeTypeId, dto)` - Update taglia
7. `DeleteUserSizeAsync(userId, ppeTypeId)` - Elimina taglia
8. `MapSizeToDto(size)` - Mapping helper

**Validazioni Business**:
- ✅ Tutte le taglie mandatory devono essere fornite
- ✅ Form può essere completato solo una volta
- ✅ Notifica manager su nuove taglie

#### ✅ PPEInventoryService (244 righe)
**File**: `BadgeSystem.API/Services/PPEInventoryService.cs`

**Metodi implementati**:
1. `GetAllInventoryAsync(ppeTypeId, lowStockOnly)` - Lista inventory con filtri
2. `GetInventoryByIdAsync(id)` - Dettaglio inventory
3. `GetInventoryByTypeAndSizeAsync(ppeTypeId, size)` - Ricerca per tipo/taglia
4. `CreateInventoryAsync(dto)` - Crea inventory:
   - Valida no duplicati (tipo + taglia)
   - Calcola quantità assegnate
   - Check alert low stock
5. `UpdateInventoryAsync(id, dto)` - Aggiorna quantità:
   - Ricalcola assigned
   - Check alert se quantità cambiata
6. `AdjustInventoryAsync(ppeTypeId, size, quantityChange, reason)` - Modifica quantità
7. `GetLowStockAlertsAsync()` - Lista inventory sotto soglia
8. `SyncInventoryWithItemsAsync(ppeTypeId)` - Sincronizza quantità assigned
9. `CalculateAssignedQuantityAsync(ppeTypeId, size)` - Calcola assegnati
10. `CheckAndNotifyLowStockAsync(inventoryId)` - Alert automatici:
    - High priority se ≤ MinimumStockLevel
    - Normal priority se ≤ ReorderPoint
11. `MapInventoryToDtoAsync(inventory)` - Mapping con calcoli

**Calcoli Implementati**:
- ✅ QuantityAvailable = InStock - Assigned
- ✅ IsLowStock = Available ≤ MinimumStockLevel
- ✅ NeedsReorder = Available ≤ ReorderPoint && OnOrder == 0

#### ✅ PPENotificationService (155 righe)
**File**: `BadgeSystem.API/Services/PPENotificationService.cs`

**Metodi implementati**:
1. `GetUserNotificationsAsync(userId, unreadOnly, limit)` - Lista notifiche:
   - Include broadcast (UserId = null)
   - Filtro unread opzionale
   - Limit opzionale
2. `GetUserNotificationSummaryAsync(userId)` - Summary con contatori
3. `CreateNotificationAsync(dto)` - Crea notifica
4. `MarkAsReadAsync(notificationId, userId)` - Segna come letta
5. `MarkAllAsReadAsync(userId)` - Segna tutte come lette
6. `DeleteNotificationAsync(notificationId, userId)` - Elimina notifica
7. `DeleteOldNotificationsAsync(daysOld)` - Cleanup notifiche vecchie
8. `MapNotificationToDto(notification)` - Mapping helper

**Tipi Notifica Supportati**:
- `ExpiryWarning` - DPI in scadenza
- `RequestPending` - Nuova richiesta (a manager)
- `RequestApproved` - Richiesta approvata
- `RequestRejected` - Richiesta rifiutata
- `RequestFulfilled` - Richiesta evasa
- `LowStock` - Scorte basse (High priority)
- `ReorderNeeded` - Riordino necessario
- `NewSizeEntry` - Nuova taglia inserita
- `SizeFormCompleted` - Form taglie completato

### 4. Cosa Manca nel Backend

#### ❌ EmailNotificationService (da creare)
**File**: `BadgeSystem.API/Services/EmailNotificationService.cs`

**Metodi da implementare**:
```csharp
public class EmailNotificationService
{
    Task SendExpiryWarningEmailAsync(PPEAssignment assignment);
    Task SendRequestNotificationEmailAsync(PPERequest request, string type);
    Task SendLowStockAlertEmailAsync(PPEInventory inventory);
    Task SendBulkEmailAsync(List<string> recipients, string subject, string body);
}
```

**Configurazione SMTP** (da aggiungere in `appsettings.json`):
```json
"EmailSettings": {
  "SmtpServer": "smtp.gmail.com",
  "SmtpPort": 587,
  "UseSsl": true,
  "Username": "your-email@example.com",
  "Password": "your-app-password",
  "FromEmail": "noreply@smarttimbra.com",
  "FromName": "SmartTimbra DPI System"
}
```

**Template Email**:
- `ExpiryWarning.html` - Template scadenza DPI
- `RequestApproved.html` - Template richiesta approvata
- `LowStockAlert.html` - Template alert scorte

#### ❌ PPEImportService (da creare)
**File**: `BadgeSystem.API/Services/PPEImportService.cs`

**NuGet da installare**:
```bash
dotnet add package EPPlus --version 7.0.0
# oppure
dotnet add package ClosedXML --version 0.102.0
```

**Metodi da implementare**:
```csharp
public class PPEImportService
{
    Task<ImportResultDto> ImportEmployeesFromExcelAsync(Stream fileStream);
    Task<ImportResultDto> ImportSizesFromExcelAsync(Stream fileStream);
    Task<List<ImportEmployeeDto>> PreviewEmployeesAsync(Stream fileStream);
    Task<List<ImportSizeDto>> PreviewSizesAsync(Stream fileStream);
}
```

**Mapping Excel Anagrafica** (da file `tele/ANAGRAFICA TELELETTRA AL 31.10.25_con Resume.xls`):
- Colonna A → BadgeCode
- Colonna B → FirstName
- Colonna C → LastName
- Colonna D → Email
- Colonna E → Department
- Colonna F → Role

**Mapping Excel Taglie** (da file `tele/modulo taglie TELELETTRA.pdf`):
- Colonna A → BadgeCode
- Colonna B → PPETypeName
- Colonna C → Size

---

## 🚀 ROADMAP IMPLEMENTAZIONE RIMANENTE

### FASE 1: Completamento Backend (4-6 ore)

#### Step 1.1: Servizi Rimanenti (2 ore)
- [ ] Creare `EmailNotificationService.cs`
- [ ] Installare NuGet EPPlus o ClosedXML
- [ ] Creare `PPEImportService.cs`
- [ ] Creare template email HTML

#### Step 1.2: Controllers (2 ore)
Tutti i controller seguono lo stesso pattern. Esempio struttura:

**File**: `BadgeSystem.API/Controllers/PPERequestController.cs`
```csharp
[Authorize]
[ApiController]
[Route("api/ppe/requests")]
public class PPERequestController : ControllerBase
{
    private readonly PPERequestService _service;

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<PPERequestDto>>> GetAll(
        [FromQuery] string? status = null)

    [HttpGet("my")]
    public async Task<ActionResult<List<PPERequestDto>>> GetMyRequests()

    [HttpGet("{id}")]
    public async Task<ActionResult<PPERequestDto>> GetById(int id)

    [HttpPost]
    public async Task<ActionResult<PPERequestDto>> Create(
        CreatePPERequestDto dto)

    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPERequestDto>> Approve(
        int id, ApproveRejectPPERequestDto dto)

    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPERequestDto>> Reject(
        int id, ApproveRejectPPERequestDto dto)

    [HttpPost("{id}/fulfill")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPERequestDto>> Fulfill(
        int id, FulfillPPERequestDto dto)

    [HttpGet("stats/{userId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPERequestStatsDto>> GetStats(int userId)
}
```

**Controller da creare**:
1. [ ] `PPERequestController.cs` (~120 righe)
2. [ ] `UserSizeController.cs` (~80 righe)
3. [ ] `PPEInventoryController.cs` (~100 righe)
4. [ ] `PPENotificationController.cs` (~80 righe)
5. [ ] `PPEImportController.cs` (~60 righe)

#### Step 1.3: Estensione PPEService (1 ora)
**File**: `BadgeSystem.API/Services/PPEService.cs`

Modifiche necessarie:

1. **Nel metodo `AssignPPEAsync`** (dopo riga ~250):
```csharp
// AGGIUNGERE dopo creazione assignment:
// Decrementa inventory
var inventoryService = new PPEInventoryService(_context, _notificationService);
await inventoryService.AdjustInventoryAsync(
    item.PPETypeId,
    item.Size,
    -1,
    $"Assegnato a {user.FullName}"
);
```

2. **Nel metodo `ReturnPPEAsync`** (dopo riga ~290):
```csharp
// AGGIUNGERE se item riutilizzabile:
if (assignment.ConditionAtReturn == "Good" ||
    assignment.ConditionAtReturn == "Fair")
{
    // Incrementa inventory
    await inventoryService.AdjustInventoryAsync(
        item.PPETypeId,
        item.Size,
        +1,
        $"Restituito da {user.FullName}"
    );
}
```

3. **Nel metodo `GetDashboardAsync`** (dopo riga ~350):
```csharp
// AGGIUNGERE contatori nuovi:
var pendingRequests = await _context.PPERequests
    .CountAsync(r => r.Status == "Pending");

var lowStockAlerts = await _context.PPEInventories
    .Include(i => i.PPEType)
    .Where(i => i.PPEType.MinimumStockLevel != null &&
                (i.QuantityInStock - i.QuantityAssigned) <= i.PPEType.MinimumStockLevel)
    .CountAsync();

// Aggiungere al return:
PendingRequests = pendingRequests,
LowStockAlerts = lowStockAlerts,
PendingRequestsList = await GetPendingRequests(),
LowStockItemsList = await GetLowStockItems()
```

#### Step 1.4: Hangfire Configuration (1 ora)

**NuGet da installare**:
```bash
dotnet add package Hangfire.AspNetCore --version 1.8.9
dotnet add package Hangfire.MySql --version 1.0.0
```

**File**: `BadgeSystem.API/Program.cs`

Aggiungere dopo `builder.Services.AddDbContext`:
```csharp
// Hangfire configuration
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseStorage(new MySqlStorage(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlStorageOptions
        {
            TransactionIsolationLevel = IsolationLevel.ReadCommitted,
            QueuePollInterval = TimeSpan.FromSeconds(15),
            JobExpirationCheckInterval = TimeSpan.FromHours(1),
            CountersAggregateInterval = TimeSpan.FromMinutes(5),
            PrepareSchemaIfNecessary = true,
            DashboardJobListLimit = 50000,
            TransactionTimeout = TimeSpan.FromMinutes(1),
        })));

builder.Services.AddHangfireServer();
```

Aggiungere dopo `app.UseAuthorization()`:
```csharp
// Hangfire dashboard (solo Admin)
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

// Schedule recurring jobs
RecurringJob.AddOrUpdate<PPEExpiryNotificationJob>(
    "check-ppe-expiry",
    job => job.CheckAndNotifyExpiringPPE(),
    Cron.Daily(9)); // Ogni giorno alle 9:00

RecurringJob.AddOrUpdate<PPEInventoryAlertJob>(
    "check-inventory-alerts",
    job => job.CheckInventoryLevels(),
    Cron.Daily(10)); // Ogni giorno alle 10:00
```

**File**: `BadgeSystem.API/Jobs/HangfireAuthorizationFilter.cs`
```csharp
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        return httpContext.User.IsInRole("Admin");
    }
}
```

**File**: `BadgeSystem.API/Jobs/PPEExpiryNotificationJob.cs`
```csharp
public class PPEExpiryNotificationJob
{
    private readonly ApplicationDbContext _context;
    private readonly PPENotificationService _notificationService;
    private readonly EmailNotificationService _emailService;

    public async Task CheckAndNotifyExpiringPPE()
    {
        var twoWeeksFromNow = DateTime.UtcNow.AddDays(14);

        var expiringAssignments = await _context.PPEAssignments
            .Include(a => a.PPEItem)
            .Include(a => a.User)
            .Where(a => a.Status == "Active" &&
                       a.PPEItem.ExpiryDate != null &&
                       a.PPEItem.ExpiryDate <= twoWeeksFromNow &&
                       a.PPEItem.ExpiryDate > DateTime.UtcNow)
            .ToListAsync();

        foreach (var assignment in expiringAssignments)
        {
            // Create notification
            await _notificationService.CreateNotificationAsync(
                new CreatePPENotificationDto
                {
                    Type = "ExpiryWarning",
                    UserId = assignment.UserId,
                    Message = $"Il tuo DPI {assignment.PPEItem.PPEType.Name} scadrà il {assignment.PPEItem.ExpiryDate:dd/MM/yyyy}",
                    Priority = "High",
                    PPEAssignmentId = assignment.Id,
                    PPEItemId = assignment.PPEItemId
                });

            // Send email
            await _emailService.SendExpiryWarningEmailAsync(assignment);
        }
    }
}
```

**File**: `BadgeSystem.API/Jobs/PPEInventoryAlertJob.cs`
```csharp
public class PPEInventoryAlertJob
{
    private readonly ApplicationDbContext _context;
    private readonly PPEInventoryService _inventoryService;

    public async Task CheckInventoryLevels()
    {
        var lowStockItems = await _inventoryService.GetLowStockAlertsAsync();

        // Notifications are created automatically by InventoryService
        // This job just ensures daily check
    }
}
```

#### Step 1.5: Registrazione Servizi (15 min)
**File**: `BadgeSystem.API/Program.cs`

Aggiungere dopo gli altri servizi:
```csharp
// PPE Services
builder.Services.AddScoped<PPEService>();
builder.Services.AddScoped<PPERequestService>();
builder.Services.AddScoped<UserSizeService>();
builder.Services.AddScoped<PPEInventoryService>();
builder.Services.AddScoped<PPENotificationService>();
builder.Services.AddScoped<EmailNotificationService>();
builder.Services.AddScoped<PPEImportService>();

// Background Jobs
builder.Services.AddScoped<PPEExpiryNotificationJob>();
builder.Services.AddScoped<PPEInventoryAlertJob>();
```

---

### FASE 2: Frontend React (8-10 ore)

#### Step 2.1: Servizi API Frontend (1 ora)

**File**: `badge-system-frontend/src/services/ppeRequestService.js`
```javascript
import api from './api';

export const ppeRequestService = {
  getAllRequests: (status) =>
    api.get('/api/ppe/requests', { params: { status } }),

  getMyRequests: () =>
    api.get('/api/ppe/requests/my'),

  getRequestById: (id) =>
    api.get(`/api/ppe/requests/${id}`),

  createRequest: (data) =>
    api.post('/api/ppe/requests', data),

  approveRequest: (id, data) =>
    api.post(`/api/ppe/requests/${id}/approve`, data),

  rejectRequest: (id, data) =>
    api.post(`/api/ppe/requests/${id}/reject`, data),

  fulfillRequest: (id, data) =>
    api.post(`/api/ppe/requests/${id}/fulfill`, data),

  getStats: (userId) =>
    api.get(`/api/ppe/requests/stats/${userId}`)
};
```

**File**: `badge-system-frontend/src/services/userSizeService.js`
```javascript
export const userSizeService = {
  getUserSizes: () =>
    api.get('/api/ppe/sizes/my'),

  getSizeFormStatus: () =>
    api.get('/api/ppe/sizes/form-status'),

  submitSizeForm: (data) =>
    api.post('/api/ppe/sizes/submit-form', data),

  updateSize: (ppeTypeId, data) =>
    api.put(`/api/ppe/sizes/${ppeTypeId}`, data)
};
```

**File**: `badge-system-frontend/src/services/inventoryService.js`
```javascript
export const inventoryService = {
  getAllInventory: (ppeTypeId, lowStockOnly) =>
    api.get('/api/ppe/inventory', { params: { ppeTypeId, lowStockOnly } }),

  getInventoryById: (id) =>
    api.get(`/api/ppe/inventory/${id}`),

  createInventory: (data) =>
    api.post('/api/ppe/inventory', data),

  updateInventory: (id, data) =>
    api.put(`/api/ppe/inventory/${id}`, data),

  getLowStockAlerts: () =>
    api.get('/api/ppe/inventory/alerts')
};
```

**File**: `badge-system-frontend/src/services/notificationService.js`
```javascript
export const notificationService = {
  getMyNotifications: (unreadOnly, limit) =>
    api.get('/api/ppe/notifications/my', { params: { unreadOnly, limit } }),

  getSummary: () =>
    api.get('/api/ppe/notifications/summary'),

  markAsRead: (id) =>
    api.post(`/api/ppe/notifications/${id}/read`),

  markAllAsRead: () =>
    api.post('/api/ppe/notifications/read-all')
};
```

#### Step 2.2: Componenti Richieste DPI (3 ore)

**File**: `badge-system-frontend/src/views/safety/PPERequestForm.jsx`
```jsx
import React, { useState, useEffect } from 'react';
import { ppeRequestService } from '../../services/ppeRequestService';
import { ppeService } from '../../services/ppeService';
import { userSizeService } from '../../services/userSizeService';

export default function PPERequestForm() {
  const [ppeTypes, setPPETypes] = useState([]);
  const [selectedType, setSelectedType] = useState(null);
  const [userSizes, setUserSizes] = useState([]);
  const [formData, setFormData] = useState({
    ppeTypeId: '',
    size: '',
    reason: '',
    notes: ''
  });

  useEffect(() => {
    loadPPETypes();
    loadUserSizes();
  }, []);

  const loadPPETypes = async () => {
    const response = await ppeService.getAllTypes();
    setPPETypes(response.data);
  };

  const loadUserSizes = async () => {
    const response = await userSizeService.getUserSizes();
    setUserSizes(response.data);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const response = await ppeRequestService.createRequest(formData);
      alert(`Richiesta creata! Ticket: ${response.data.ticketNumber}`);
      // Reset form
    } catch (error) {
      alert(error.response?.data?.message || 'Errore creazione richiesta');
    }
  };

  return (
    <div className="max-w-2xl mx-auto p-6">
      <h2 className="text-2xl font-bold mb-6">Richiedi Nuovo DPI</h2>

      <form onSubmit={handleSubmit} className="space-y-4">
        {/* Select PPE Type */}
        <div>
          <label className="block mb-2">Tipo DPI</label>
          <select
            value={formData.ppeTypeId}
            onChange={(e) => {
              const typeId = parseInt(e.target.value);
              const type = ppeTypes.find(t => t.id === typeId);
              setSelectedType(type);
              setFormData({
                ...formData,
                ppeTypeId: typeId,
                size: userSizes.find(s => s.ppeTypeId === typeId)?.size || ''
              });
            }}
            required
            className="w-full border rounded p-2"
          >
            <option value="">Seleziona tipo DPI</option>
            {ppeTypes.map(type => (
              <option key={type.id} value={type.id}>
                {type.name} - {type.category}
              </option>
            ))}
          </select>
        </div>

        {/* Size (auto-filled if available) */}
        <div>
          <label className="block mb-2">Taglia</label>
          <input
            type="text"
            value={formData.size}
            onChange={(e) => setFormData({...formData, size: e.target.value})}
            placeholder="Es: M, L, 42, etc."
            className="w-full border rounded p-2"
          />
          {formData.size && (
            <p className="text-sm text-green-600 mt-1">
              ✓ Taglia già registrata nel tuo profilo
            </p>
          )}
        </div>

        {/* Reason */}
        <div>
          <label className="block mb-2">Motivo Richiesta *</label>
          <select
            value={formData.reason}
            onChange={(e) => setFormData({...formData, reason: e.target.value})}
            required
            className="w-full border rounded p-2"
          >
            <option value="">Seleziona motivo</option>
            <option value="Primo utilizzo">Primo utilizzo</option>
            <option value="Sostituzione - Usurato">Sostituzione - Usurato</option>
            <option value="Sostituzione - Danneggiato">Sostituzione - Danneggiato</option>
            <option value="Sostituzione - Smarrito">Sostituzione - Smarrito</option>
            <option value="Taglia errata">Taglia errata</option>
            <option value="Altro">Altro</option>
          </select>
        </div>

        {/* Notes */}
        <div>
          <label className="block mb-2">Note (opzionale)</label>
          <textarea
            value={formData.notes}
            onChange={(e) => setFormData({...formData, notes: e.target.value})}
            rows={3}
            placeholder="Aggiungi dettagli se necessario..."
            className="w-full border rounded p-2"
          />
        </div>

        <button
          type="submit"
          className="w-full bg-blue-600 text-white py-2 rounded hover:bg-blue-700"
        >
          Invia Richiesta
        </button>
      </form>
    </div>
  );
}
```

**File**: `badge-system-frontend/src/views/safety/MyPPERequests.jsx`
```jsx
import React, { useState, useEffect } from 'react';
import { ppeRequestService } from '../../services/ppeRequestService';

export default function MyPPERequests() {
  const [requests, setRequests] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadRequests();
  }, []);

  const loadRequests = async () => {
    try {
      const response = await ppeRequestService.getMyRequests();
      setRequests(response.data);
    } catch (error) {
      console.error('Error loading requests:', error);
    } finally {
      setLoading(false);
    }
  };

  const getStatusBadge = (status) => {
    const colors = {
      Pending: 'bg-yellow-100 text-yellow-800',
      Approved: 'bg-blue-100 text-blue-800',
      Rejected: 'bg-red-100 text-red-800',
      Fulfilled: 'bg-green-100 text-green-800'
    };
    return (
      <span className={`px-2 py-1 rounded text-xs font-medium ${colors[status]}`}>
        {status}
      </span>
    );
  };

  if (loading) return <div>Caricamento...</div>;

  return (
    <div className="p-6">
      <div className="flex justify-between items-center mb-6">
        <h2 className="text-2xl font-bold">Le Mie Richieste DPI</h2>
        <button
          onClick={() => window.location.href = '/safety/ppe/requests/new'}
          className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700"
        >
          + Nuova Richiesta
        </button>
      </div>

      <div className="bg-white shadow rounded-lg overflow-hidden">
        <table className="min-w-full">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Ticket
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Tipo DPI
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Taglia
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Motivo
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Data Richiesta
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Status
              </th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {requests.map(request => (
              <tr key={request.id} className="hover:bg-gray-50">
                <td className="px-6 py-4 whitespace-nowrap">
                  <span className="font-mono text-sm">{request.ticketNumber}</span>
                </td>
                <td className="px-6 py-4">
                  {request.ppeTypeName}
                  <div className="text-xs text-gray-500">{request.ppeTypeCategory}</div>
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  {request.size || '-'}
                </td>
                <td className="px-6 py-4">
                  {request.reason}
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  {new Date(request.requestDate).toLocaleDateString('it-IT')}
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  {getStatusBadge(request.status)}
                  {request.status === 'Pending' && (
                    <div className="text-xs text-gray-500 mt-1">
                      {request.daysPending} giorni
                    </div>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
```

**File**: `badge-system-frontend/src/views/safety/PPERequestsManager.jsx` (solo Manager/Admin)
```jsx
// Simile a MyPPERequests ma con:
// - Filtri per status
// - Colonna richiedente
// - Pulsanti Approva/Rifiuta/Evadi
// - Modal per rejection reason
// - Modal per fulfillment (select item disponibile)
```

#### Step 2.3: Wizard Taglie Primo Accesso (2 ore)

**File**: `badge-system-frontend/src/views/onboarding/SizeOnboardingWizard.jsx`
```jsx
import React, { useState, useEffect } from 'react';
import { userSizeService } from '../../services/userSizeService';
import { useNavigate } from 'react-router-dom';

export default function SizeOnboardingWizard() {
  const [mandatoryTypes, setMandatoryTypes] = useState([]);
  const [currentStep, setCurrentStep] = useState(0);
  const [sizes, setSizes] = useState({});
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    loadMandatoryTypes();
  }, []);

  const loadMandatoryTypes = async () => {
    try {
      const response = await userSizeService.getSizeFormStatus();
      if (response.data.hasCompletedSizeForm) {
        navigate('/dashboard'); // Already completed
        return;
      }
      setMandatoryTypes(response.data.mandatoryTypes);
    } catch (error) {
      console.error('Error loading mandatory types:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleNext = () => {
    if (currentStep < mandatoryTypes.length - 1) {
      setCurrentStep(currentStep + 1);
    } else {
      handleSubmit();
    }
  };

  const handleSubmit = async () => {
    try {
      const sizesArray = Object.entries(sizes).map(([ppeTypeId, size]) => ({
        ppeTypeId: parseInt(ppeTypeId),
        size
      }));

      await userSizeService.submitSizeForm({ sizes: sizesArray });
      alert('Taglie salvate con successo!');
      navigate('/dashboard');
    } catch (error) {
      alert(error.response?.data?.message || 'Errore salvataggio taglie');
    }
  };

  if (loading) return <div>Caricamento...</div>;

  const currentType = mandatoryTypes[currentStep];

  return (
    <div className="min-h-screen bg-gray-100 flex items-center justify-center p-6">
      <div className="max-w-2xl w-full bg-white rounded-lg shadow-lg p-8">
        <h2 className="text-2xl font-bold mb-4">Configurazione Taglie DPI</h2>
        <p className="text-gray-600 mb-6">
          Prima di procedere, dobbiamo conoscere le tue taglie per i DPI obbligatori.
          Questo ti aiuterà a ricevere l'equipaggiamento corretto.
        </p>

        {/* Progress Bar */}
        <div className="mb-8">
          <div className="flex justify-between text-sm text-gray-600 mb-2">
            <span>Passo {currentStep + 1} di {mandatoryTypes.length}</span>
            <span>{Math.round(((currentStep + 1) / mandatoryTypes.length) * 100)}%</span>
          </div>
          <div className="w-full bg-gray-200 rounded-full h-2">
            <div
              className="bg-blue-600 h-2 rounded-full transition-all"
              style={{ width: `${((currentStep + 1) / mandatoryTypes.length) * 100}%` }}
            />
          </div>
        </div>

        {/* Current Type Card */}
        <div className="mb-8">
          <div className="border rounded-lg p-6">
            <h3 className="text-xl font-semibold mb-2">{currentType.name}</h3>
            <p className="text-gray-600 mb-4">{currentType.description}</p>

            {/* Category Icon */}
            <div className="mb-4">
              <span className="text-4xl">
                {getCategoryIcon(currentType.category)}
              </span>
            </div>

            {/* Size Selector */}
            <label className="block mb-2 font-medium">Seleziona la tua taglia</label>
            <select
              value={sizes[currentType.id] || ''}
              onChange={(e) => setSizes({...sizes, [currentType.id]: e.target.value})}
              className="w-full border rounded p-3 text-lg"
              required
            >
              <option value="">-- Seleziona taglia --</option>
              {getSizeOptions(currentType.category).map(size => (
                <option key={size} value={size}>{size}</option>
              ))}
            </select>
          </div>
        </div>

        {/* Navigation Buttons */}
        <div className="flex justify-between">
          <button
            onClick={() => setCurrentStep(Math.max(0, currentStep - 1))}
            disabled={currentStep === 0}
            className="px-6 py-2 border rounded disabled:opacity-50"
          >
            Indietro
          </button>
          <button
            onClick={handleNext}
            disabled={!sizes[currentType.id]}
            className="px-6 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 disabled:opacity-50"
          >
            {currentStep < mandatoryTypes.length - 1 ? 'Avanti' : 'Completa'}
          </button>
        </div>
      </div>
    </div>
  );
}

function getCategoryIcon(category) {
  const icons = {
    Head: '🪖',
    Eyes: '🥽',
    Ears: '🎧',
    Hands: '🧤',
    Feet: '👢',
    Body: '🦺',
    Respiratory: '😷',
    'Fall Protection': '🪂'
  };
  return icons[category] || '🛡️';
}

function getSizeOptions(category) {
  if (category === 'Feet') {
    return Array.from({length: 20}, (_, i) => (35 + i).toString());
  } else if (['Head', 'Eyes', 'Ears', 'Respiratory'].includes(category)) {
    return ['Unica'];
  } else {
    return ['XXS', 'XS', 'S', 'M', 'L', 'XL', 'XXL', 'XXXL'];
  }
}
```

#### Step 2.4: Componenti Magazzino (1.5 ore)

**File**: `badge-system-frontend/src/views/safety/PPEInventory.jsx`
```jsx
import React, { useState, useEffect } from 'react';
import { inventoryService } from '../../services/inventoryService';

export default function PPEInventory() {
  const [inventory, setInventory] = useState([]);
  const [filters, setFilters] = useState({
    ppeTypeId: null,
    lowStockOnly: false
  });

  useEffect(() => {
    loadInventory();
  }, [filters]);

  const loadInventory = async () => {
    const response = await inventoryService.getAllInventory(
      filters.ppeTypeId,
      filters.lowStockOnly
    );
    setInventory(response.data);
  };

  const getStockBadge = (item) => {
    if (item.isLowStock) {
      return <span className="px-2 py-1 bg-red-100 text-red-800 rounded text-xs">
        ⚠️ Scorte Basse
      </span>;
    }
    if (item.needsReorder) {
      return <span className="px-2 py-1 bg-yellow-100 text-yellow-800 rounded text-xs">
        📦 Da Riordinare
      </span>;
    }
    return <span className="px-2 py-1 bg-green-100 text-green-800 rounded text-xs">
      ✓ OK
    </span>;
  };

  return (
    <div className="p-6">
      <h2 className="text-2xl font-bold mb-6">Gestione Magazzino DPI</h2>

      {/* Filters */}
      <div className="mb-6 flex gap-4">
        <label className="flex items-center">
          <input
            type="checkbox"
            checked={filters.lowStockOnly}
            onChange={(e) => setFilters({...filters, lowStockOnly: e.target.checked})}
            className="mr-2"
          />
          Mostra solo scorte basse
        </label>
      </div>

      {/* Inventory Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {inventory.map(item => (
          <div key={item.id} className="border rounded-lg p-4 bg-white shadow">
            <div className="flex justify-between items-start mb-2">
              <h3 className="font-semibold">{item.ppeTypeName}</h3>
              {getStockBadge(item)}
            </div>

            {item.size && (
              <p className="text-sm text-gray-600 mb-2">Taglia: {item.size}</p>
            )}

            <div className="space-y-2 text-sm">
              <div className="flex justify-between">
                <span className="text-gray-600">In Magazzino:</span>
                <span className="font-medium">{item.quantityInStock}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-gray-600">Assegnati:</span>
                <span className="font-medium">{item.quantityAssigned}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-gray-600">Disponibili:</span>
                <span className="font-medium text-green-600">{item.quantityAvailable}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-gray-600">In Ordine:</span>
                <span className="font-medium text-blue-600">{item.quantityOnOrder}</span>
              </div>
            </div>

            {item.minimumStockLevel && (
              <div className="mt-3 pt-3 border-t text-xs text-gray-500">
                Soglia minima: {item.minimumStockLevel} |
                Punto riordino: {item.reorderPoint || '-'}
              </div>
            )}

            <button
              onClick={() => handleUpdateInventory(item)}
              className="mt-3 w-full bg-blue-600 text-white py-2 rounded text-sm hover:bg-blue-700"
            >
              Aggiorna Quantità
            </button>
          </div>
        ))}
      </div>
    </div>
  );
}
```

#### Step 2.5: Centro Notifiche (1.5 ore)

**File**: `badge-system-frontend/src/components/NotificationBell.jsx`
```jsx
import React, { useState, useEffect } from 'react';
import { notificationService } from '../../services/notificationService';

export default function NotificationBell() {
  const [summary, setSummary] = useState({ unreadCount: 0 });
  const [showDropdown, setShowDropdown] = useState(false);
  const [notifications, setNotifications] = useState([]);

  useEffect(() => {
    loadSummary();
    const interval = setInterval(loadSummary, 30000); // Refresh every 30s
    return () => clearInterval(interval);
  }, []);

  const loadSummary = async () => {
    const response = await notificationService.getSummary();
    setSummary(response.data);
    setNotifications(response.data.recentNotifications);
  };

  const handleMarkAsRead = async (id) => {
    await notificationService.markAsRead(id);
    loadSummary();
  };

  return (
    <div className="relative">
      {/* Bell Icon */}
      <button
        onClick={() => setShowDropdown(!showDropdown)}
        className="relative p-2 hover:bg-gray-100 rounded"
      >
        <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2}
                d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
        </svg>
        {summary.unreadCount > 0 && (
          <span className="absolute top-0 right-0 bg-red-500 text-white text-xs rounded-full w-5 h-5 flex items-center justify-center">
            {summary.unreadCount > 9 ? '9+' : summary.unreadCount}
          </span>
        )}
      </button>

      {/* Dropdown */}
      {showDropdown && (
        <div className="absolute right-0 mt-2 w-80 bg-white rounded-lg shadow-lg z-50 max-h-96 overflow-y-auto">
          <div className="p-4 border-b">
            <h3 className="font-semibold">Notifiche</h3>
            {summary.unreadCount > 0 && (
              <button
                onClick={async () => {
                  await notificationService.markAllAsRead();
                  loadSummary();
                }}
                className="text-sm text-blue-600 hover:underline"
              >
                Segna tutte come lette
              </button>
            )}
          </div>

          <div className="divide-y">
            {notifications.map(notification => (
              <div
                key={notification.id}
                className={`p-4 hover:bg-gray-50 cursor-pointer ${
                  !notification.isRead ? 'bg-blue-50' : ''
                }`}
                onClick={() => handleMarkAsRead(notification.id)}
              >
                <p className="text-sm">{notification.message}</p>
                <p className="text-xs text-gray-500 mt-1">
                  {new Date(notification.createdAt).toLocaleString('it-IT')}
                </p>
              </div>
            ))}
          </div>

          <div className="p-2 border-t text-center">
            <a href="/notifications" className="text-sm text-blue-600 hover:underline">
              Vedi tutte
            </a>
          </div>
        </div>
      )}
    </div>
  );
}
```

**Aggiungere NotificationBell alla Navbar** (`badge-system-frontend/src/components/layout/Navbar.jsx`):
```jsx
import NotificationBell from '../NotificationBell';

// Nella navbar, accanto al menu utente:
<NotificationBell />
```

#### Step 2.6: Dashboard Update (30 min)

**File**: `badge-system-frontend/src/views/safety/PPEDashboard.jsx`

Aggiungere al dashboard esistente:

```jsx
// Dopo le card esistenti, aggiungere:

<div className="bg-white rounded-lg shadow p-6">
  <h3 className="font-semibold mb-2">Richieste Pendenti</h3>
  <p className="text-3xl font-bold text-yellow-600">{dashboard.pendingRequests}</p>
</div>

<div className="bg-white rounded-lg shadow p-6">
  <h3 className="font-semibold mb-2">Alert Scorte</h3>
  <p className="text-3xl font-bold text-red-600">{dashboard.lowStockAlerts}</p>
</div>

// Aggiungere tabella richieste pendenti:
<div className="mt-8 bg-white rounded-lg shadow">
  <h3 className="p-4 font-semibold border-b">Richieste Pendenti</h3>
  <table className="min-w-full">
    <thead>
      <tr>
        <th>Ticket</th>
        <th>Richiedente</th>
        <th>DPI</th>
        <th>Data</th>
        <th>Azioni</th>
      </tr>
    </thead>
    <tbody>
      {dashboard.pendingRequestsList.map(request => (
        <tr key={request.id}>
          <td>{request.ticketNumber}</td>
          <td>{request.userFullName}</td>
          <td>{request.ppeTypeName}</td>
          <td>{new Date(request.requestDate).toLocaleDateString('it-IT')}</td>
          <td>
            <button onClick={() => handleApprove(request.id)}>Approva</button>
            <button onClick={() => handleReject(request.id)}>Rifiuta</button>
          </td>
        </tr>
      ))}
    </tbody>
  </table>
</div>
```

#### Step 2.7: Protected Route per Size Form (15 min)

**File**: `badge-system-frontend/src/components/ProtectedRoute.jsx`

Modificare o creare:
```jsx
import { Navigate } from 'react-router-dom';
import { useState, useEffect } from 'react';
import { userSizeService } from '../services/userSizeService';

export default function ProtectedRoute({ children, requireSizeForm = false }) {
  const [loading, setLoading] = useState(true);
  const [hasCompletedSizeForm, setHasCompletedSizeForm] = useState(false);

  useEffect(() => {
    if (requireSizeForm) {
      checkSizeFormStatus();
    } else {
      setLoading(false);
    }
  }, [requireSizeForm]);

  const checkSizeFormStatus = async () => {
    try {
      const response = await userSizeService.getSizeFormStatus();
      setHasCompletedSizeForm(response.data.hasCompletedSizeForm);
    } catch (error) {
      console.error('Error checking size form status:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div>Caricamento...</div>;

  if (requireSizeForm && !hasCompletedSizeForm) {
    return <Navigate to="/onboarding/sizes" replace />;
  }

  return children;
}
```

**Applicare a tutte le route nel file** `App.jsx`:
```jsx
<Route
  path="/dashboard"
  element={
    <ProtectedRoute requireSizeForm>
      <Dashboard />
    </ProtectedRoute>
  }
/>
```

#### Step 2.8: Routing Configuration (15 min)

**File**: `badge-system-frontend/src/App.jsx`

Aggiungere routes:
```jsx
// Onboarding
<Route path="/onboarding/sizes" element={<SizeOnboardingWizard />} />

// PPE Requests
<Route path="/safety/ppe/requests/new" element={<PPERequestForm />} />
<Route path="/safety/ppe/requests/my" element={<MyPPERequests />} />
<Route path="/safety/ppe/requests/manage" element={<PPERequestsManager />} />

// Inventory
<Route path="/safety/ppe/inventory" element={<PPEInventory />} />

// Notifications
<Route path="/notifications" element={<NotificationsPage />} />

// Import (Admin only)
<Route path="/admin/ppe/import" element={<PPEImportPage />} />
```

---

### FASE 3: Testing e Validazione (2 ore)

#### Test Backend
```bash
# Avviare MySQL
# Applicare migration
dotnet ef database update --project BadgeSystem.API

# Avviare backend
cd BadgeSystem.API
dotnet run

# Testare endpoints con Swagger
# http://localhost:5000/swagger
```

#### Test Frontend
```bash
cd badge-system-frontend
npm run dev

# Test flussi:
# 1. Login nuovo utente → Redirect a wizard taglie
# 2. Completare wizard → Redirect a dashboard
# 3. Creare richiesta DPI → Verificare ticket generato
# 4. Manager approva → Verificare notifica a utente
# 5. Manager evade → Verificare assegnazione creata
# 6. Verificare notifiche nel bell icon
# 7. Verificare dashboard alert scorte
```

#### Seed Data Demo
Creare file `BadgeSystem.API/Data/SeedData.cs`:
```csharp
public static class SeedData
{
    public static async Task SeedDemoDataAsync(ApplicationDbContext context)
    {
        // Seed PPE Types
        if (!await context.PPETypes.AnyAsync())
        {
            var types = new List<PPEType>
            {
                new PPEType
                {
                    Name = "Casco di Sicurezza",
                    Category = "Head",
                    IsMandatory = true,
                    MinimumStockLevel = 10,
                    ReorderPoint = 20
                },
                new PPEType
                {
                    Name = "Scarpe Antinfortunistiche",
                    Category = "Feet",
                    IsMandatory = true,
                    MinimumStockLevel = 20,
                    ReorderPoint = 30
                },
                new PPEType
                {
                    Name = "Guanti da Lavoro",
                    Category = "Hands",
                    IsMandatory = true,
                    MinimumStockLevel = 50,
                    ReorderPoint = 100
                },
                new PPEType
                {
                    Name = "Occhiali Protettivi",
                    Category = "Eyes",
                    IsMandatory = true,
                    MinimumStockLevel = 15,
                    ReorderPoint = 25
                }
            };
            context.PPETypes.AddRange(types);
            await context.SaveChangesAsync();
        }

        // Seed Inventory for each type
        var ppeTypes = await context.PPETypes.ToListAsync();
        foreach (var type in ppeTypes)
        {
            if (type.Category == "Feet")
            {
                // Taglie scarpe
                for (int size = 38; size <= 46; size++)
                {
                    context.PPEInventories.Add(new PPEInventory
                    {
                        PPETypeId = type.Id,
                        Size = size.ToString(),
                        QuantityInStock = 5,
                        QuantityOnOrder = 0,
                        QuantityAssigned = 0
                    });
                }
            }
            else if (type.Category == "Hands" || type.Category == "Body")
            {
                // Taglie abbigliamento
                foreach (var size in new[] { "S", "M", "L", "XL", "XXL" })
                {
                    context.PPEInventories.Add(new PPEInventory
                    {
                        PPETypeId = type.Id,
                        Size = size,
                        QuantityInStock = 10,
                        QuantityOnOrder = 0,
                        QuantityAssigned = 0
                    });
                }
            }
            else
            {
                // Taglia unica
                context.PPEInventories.Add(new PPEInventory
                {
                    PPETypeId = type.Id,
                    Size = null,
                    QuantityInStock = 15,
                    QuantityOnOrder = 0,
                    QuantityAssigned = 0
                });
            }
        }

        await context.SaveChangesAsync();
    }
}
```

Chiamare in `Program.cs`:
```csharp
// After app.Build()
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await SeedData.SeedDemoDataAsync(context);
}
```

---

## 📚 GUIDA STEP-BY-STEP PER COMPLETARE

### Ordine Consigliato di Implementazione

1. **Giorno 1 - Backend Core (4 ore)**
   - [ ] Creare EmailNotificationService
   - [ ] Installare EPPlus e creare PPEImportService
   - [ ] Creare tutti i 5 controller
   - [ ] Registrare servizi in Program.cs
   - [ ] Testare API con Swagger

2. **Giorno 2 - Backend Jobs (2 ore)**
   - [ ] Installare Hangfire
   - [ ] Configurare Hangfire in Program.cs
   - [ ] Creare PPEExpiryNotificationJob
   - [ ] Creare PPEInventoryAlertJob
   - [ ] Configurare SMTP settings
   - [ ] Testare invio email

3. **Giorno 3 - Frontend Base (4 ore)**
   - [ ] Creare servizi API frontend (4 files)
   - [ ] Creare PPERequestForm
   - [ ] Creare MyPPERequests
   - [ ] Creare PPERequestsManager
   - [ ] Testare flusso richieste end-to-end

4. **Giorno 4 - Frontend Avanzato (4 ore)**
   - [ ] Creare SizeOnboardingWizard
   - [ ] Creare PPEInventory
   - [ ] Creare NotificationBell
   - [ ] Aggiornare Dashboard
   - [ ] Configurare ProtectedRoute
   - [ ] Aggiungere routing

5. **Giorno 5 - Testing e Deploy (2 ore)**
   - [ ] Seed data demo
   - [ ] Test completo tutti i flussi
   - [ ] Fix bugs
   - [ ] Applicare migration a produzione
   - [ ] Deploy

---

## 🧪 TESTING E VALIDAZIONE

### Checklist Test Funzionali

#### Sistema Richieste
- [ ] Dipendente crea richiesta → Ticket generato correttamente
- [ ] Manager riceve notifica nuova richiesta
- [ ] Non si possono creare richieste duplicate
- [ ] Manager approva richiesta → Utente riceve notifica
- [ ] Manager rifiuta richiesta con motivo → Utente riceve notifica
- [ ] Manager evade richiesta → Crea assegnazione + Aggiorna inventory
- [ ] Statistiche richieste utente corrette

#### Modulo Taglie
- [ ] Nuovo utente viene rediretto a wizard
- [ ] Wizard mostra tutti i DPI mandatory
- [ ] Non si può procedere senza compilare tutte le taglie
- [ ] Submit salva taglie + Flag completato
- [ ] Manager riceve notifica taglie completate
- [ ] Taglie pre-compilate in form richiesta DPI

#### Magazzino
- [ ] Quantità disponibili calcolate correttamente (InStock - Assigned)
- [ ] Alert Low Stock quando ≤ MinimumStockLevel
- [ ] Alert Reorder quando ≤ ReorderPoint
- [ ] Assegnazione decrementa inventory
- [ ] Restituzione incrementa inventory (se Good/Fair)
- [ ] Sync inventory ricalcola assigned correttamente

#### Notifiche
- [ ] Bell icon mostra count unread
- [ ] Dropdown mostra notifiche recenti
- [ ] Mark as read funziona
- [ ] Mark all as read funziona
- [ ] Notifiche broadcast (UserId=null) visibili a manager
- [ ] Email inviate correttamente per eventi critici

#### Background Jobs
- [ ] Job scadenze gira daily alle 9:00
- [ ] Crea notifiche per DPI in scadenza ≤14 giorni
- [ ] Invia email a dipendenti e manager
- [ ] Job inventory gira daily alle 10:00
- [ ] Crea alert per scorte basse

#### Import Excel
- [ ] Upload anagrafica → Preview corretta
- [ ] Import crea utenti con password generate
- [ ] Upload taglie → Preview corretta
- [ ] Import salva taglie + Flag completato

---

## 📝 NOTE TECNICHE

### Ottimizzazioni Performance

1. **Indici Database**: Già configurati nel DbContext
2. **Caching**: Considerare Redis per notifiche unread count
3. **Pagination**: Aggiungere a liste lunghe (requests, notifications)
4. **Lazy Loading**: Disabilitato, usare Include esplicito

### Sicurezza

1. **Autorizzazioni**:
   - User: Può creare richieste, vedere proprie richieste, completare taglie
   - Manager: Può approvare/rifiutare/evadere richieste, vedere tutte le richieste
   - Admin: Full access + import dati

2. **Validazioni**:
   - Server-side: Implementate nei servizi
   - Client-side: Aggiungere in form React

3. **SMTP Credentials**: Usare User Secrets in development, Azure Key Vault in production

### Scalabilità

1. **Notifiche**: Considerare SignalR per real-time updates
2. **Email Queue**: Usare Hangfire per evitare timeout
3. **File Upload**: Limitare dimensione Excel (max 10MB)

### Monitoring

1. **Hangfire Dashboard**: Accessibile su /hangfire (solo Admin)
2. **Logs**: Configurare Serilog per tracciare errori
3. **Metrics**: Tracciare:
   - Richieste pendenti > 7 giorni
   - Inventory sotto soglia > 30 giorni
   - Tasso approvazione/rifiuto richieste

---

## 🎯 SUMMARY

### Implementazione Completata (40%)
- ✅ 4 nuove entità database + 2 estese
- ✅ Migration creata
- ✅ 30+ DTOs
- ✅ 4/6 servizi backend (Request, Size, Inventory, Notification)

### Da Implementare (60%)
- ❌ 2 servizi (Email, Import)
- ❌ 5 controller
- ❌ Hangfire + 2 background jobs
- ❌ Tutto il frontend React (10+ componenti)
- ❌ Testing end-to-end

### Tempo Stimato Completamento
- **Backend**: 6 ore
- **Frontend**: 10 ore
- **Testing**: 2 ore
- **Totale**: 18 ore (~2-3 giorni lavorativi)

---

**PROSSIMI PASSI IMMEDIATI**:

1. Avviare MySQL e applicare migration:
   ```bash
   dotnet ef database update --project BadgeSystem.API
   ```

2. Creare i 2 servizi rimanenti (Email, Import)

3. Creare i 5 controller

4. Testare API con Swagger

5. Procedere con frontend

---

**SUPPORTO**:
- Questo documento contiene tutto il necessario per completare l'implementazione
- Ogni sezione include snippet di codice completi
- Seguire l'ordine suggerito nella roadmap per efficienza
- In caso di dubbi, fare riferimento ai servizi già implementati come esempio

**Buon lavoro! 🚀**
