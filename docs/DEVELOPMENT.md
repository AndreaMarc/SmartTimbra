# SmartTimbra - Development Guide

> **Guida completa per sviluppatori** - Pattern architetturali, coding standards e best practices

---

## 📋 Indice

1. [Panoramica Architettura](#panoramica-architettura)
2. [Backend Standards](#backend-standards)
3. [Frontend Standards](#frontend-standards)
4. [Coerenza FE-BE](#coerenza-fe-be)
5. [Testing](#testing)
6. [Deployment](#deployment)

---

## Panoramica Architettura

### Stack Tecnologico

**Backend (.NET 9.0)**
- **Framework**: ASP.NET Core Web API
- **Database**: MySQL/MariaDB (192.168.200.187)
- **ORM**: Entity Framework Core 9.0
- **Authentication**: JWT Bearer tokens
- **Testing**: xUnit (250+ unit tests)

**Frontend (React 18)**
- **Framework**: React 18 con Hooks
- **Build Tool**: Vite 7.2.2
- **Styling**: Tailwind CSS
- **State Management**: React Context API + Custom Hooks
- **Routing**: React Router v6

### Struttura Directory

```
SmartTimbra/
├── BadgeSystem.API/              # Backend ASP.NET Core
│   ├── Controllers/              # API Controllers
│   │   ├── Base/                 # BaseApiController
│   │   └── *.cs                  # Feature controllers
│   ├── Services/                 # Business logic
│   ├── Models/
│   │   ├── Entities/             # Database entities
│   │   ├── DTOs/                 # Data Transfer Objects
│   │   ├── Enums/                # Status constants
│   │   └── Requests/             # Request models
│   └── Data/                     # DbContext
│
├── badge-system-frontend/        # Frontend React
│   └── src/
│       ├── components/           # React components
│       │   ├── ui/               # Riusabili (Modal, ConfirmDialog, etc.)
│       │   └── ...               # Feature components
│       ├── views/                # Page components
│       ├── services/             # API services
│       │   └── api/              # API endpoints modules
│       ├── hooks/                # Custom React hooks
│       ├── context/              # React Context providers
│       ├── constants/            # Status constants, routes
│       └── utils/                # Utility functions
│
└── docs/                         # Documentation
```

---

## Backend Standards

### 1. Controller Pattern

#### ✅ Pattern Standard

**TUTTI i controller DEVONO**:
1. Estendere `BaseApiController`
2. Usare il metodo `ExecuteAsync` per gestione errori centralizzata
3. Avere commenti XML in **inglese**
4. Usare helper di autorizzazione (`EnsureIsAdmin`, `EnsureCanAccessUser`)

**Esempio completo**:

```csharp
using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/users")]
public class UsersController : BaseApiController
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Gets all users (Admin only)
    /// </summary>
    /// <returns>List of all users</returns>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<UserDto>>> GetAllUsers()
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _userService.GetAllUsersAsync());
    }

    /// <summary>
    /// Gets a specific user by ID
    /// Users can access their own data, Admin/Manager can access all
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUserById(int id)
    {
        EnsureCanAccessUser(id);
        return await ExecuteAsync(async () =>
        {
            var user = await _userService.GetUserByIdAsync(id);
            return user ?? throw new KeyNotFoundException($"User with ID {id} not found");
        });
    }

    /// <summary>
    /// Creates a new user (Admin only)
    /// </summary>
    /// <param name="request">User creation data</param>
    /// <returns>Created user</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var user = await _userService.CreateUserAsync(request);
            if (user == null)
                throw new InvalidOperationException("Username or email already exists");
            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }, true);
    }
}
```

#### BaseApiController - Helper Disponibili

```csharp
// Proprietà utente corrente
protected User CurrentUser              // Utente autenticato
protected int CurrentUserId             // ID utente corrente
protected int? CurrentUserDepartmentId  // Dipartimento utente

// Check ruoli
protected bool IsAdmin                  // True se Admin
protected bool IsManager                // True se Manager
protected bool IsEmployee               // True se Employee
protected bool IsAdminOrManager         // True se Admin O Manager

// Validazione autorizzazioni
protected void EnsureIsAdmin()          // Lancia eccezione se non Admin
protected void EnsureIsAdminOrManager() // Lancia eccezione se non Admin/Manager
protected void EnsureCanAccessUser(int userId)      // Valida accesso utente
protected void EnsureCanAccessDepartment(int? deptId) // Valida accesso dipartimento

// Gestione errori centralizzata
protected async Task<ActionResult<T>> ExecuteAsync<T>(Func<Task<T>> action)
protected async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action, bool _)
protected async Task<ActionResult> ExecuteAsync(Func<Task> action)
```

### 2. Service Pattern

#### ✅ Pattern Standard

```csharp
using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class PPERequestService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PPERequestService> _logger;

    public PPERequestService(ApplicationDbContext context, ILogger<PPERequestService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Gets all PPE requests with optional status filter
    /// </summary>
    public async Task<List<PPERequestDto>> GetAllRequestsAsync(string? status = null, int? userId = null)
    {
        var query = _context.PPERequests
            .Include(r => r.User)
            .Include(r => r.PPEType)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status == status);

        if (userId.HasValue)
            query = query.Where(r => r.UserId == userId.Value);

        var requests = await query
            .OrderByDescending(r => r.RequestDate)
            .ToListAsync();

        return requests.Select(MapRequestToDto).ToList();
    }

    /// <summary>
    /// Creates a new PPE request
    /// </summary>
    public async Task<PPERequestDto> CreateRequestAsync(int userId, CreatePPERequestDto dto)
    {
        // BUSINESS RULE: Check for existing active request
        var existingActiveRequest = await _context.PPERequests
            .AnyAsync(r => r.UserId == userId &&
                          r.PPETypeId == dto.PPETypeId &&
                          r.Status == PPERequestStatus.Pending);

        if (existingActiveRequest)
            throw new InvalidOperationException("User already has a pending request for this PPE type");

        var request = new PPERequest
        {
            UserId = userId,
            PPETypeId = dto.PPETypeId,
            Size = dto.Size,
            Reason = dto.Reason,
            Status = PPERequestStatus.Pending,
            RequestDate = DateTime.UtcNow
        };

        _context.PPERequests.Add(request);
        await _context.SaveChangesAsync();

        return (await GetRequestByIdAsync(request.Id))!;
    }

    private PPERequestDto MapRequestToDto(PPERequest request)
    {
        return new PPERequestDto
        {
            Id = request.Id,
            UserId = request.UserId,
            UserFullName = request.User?.FullName ?? "",
            // ... mapping
        };
    }
}
```

### 3. Gestione Errori

#### Eccezioni da usare

```csharp
// ❌ NOT FOUND
throw new KeyNotFoundException($"User with ID {id} not found");

// ❌ VALIDATION ERROR
throw new ArgumentException("Email is required");

// ❌ BUSINESS RULE VIOLATION
throw new InvalidOperationException("Only pending requests can be approved");

// ❌ UNAUTHORIZED
throw new UnauthorizedAccessException("Only Admin can modify roles");
```

**BaseApiController converte automaticamente**:
- `KeyNotFoundException` → `404 NotFound`
- `ArgumentException` → `400 BadRequest`
- `InvalidOperationException` → `400 BadRequest`
- `UnauthorizedAccessException` → `401 Unauthorized`
- Altre eccezioni → `500 Internal Server Error`

### 4. Status Constants

#### ✅ Usare sempre gli Enum

```csharp
using BadgeSystem.API.Models.Enums;

// ✅ CORRETTO
request.Status = PPERequestStatus.Approved;

// ❌ SBAGLIATO - No magic strings
request.Status = "Approved";

// Validazione
if (PPERequestStatus.IsValid(status))
{
    // ...
}
```

#### Enum Disponibili

- `PPERequestStatus`: Pending, Approved, Rejected, Fulfilled, Cancelled
- `LeaveRequestStatus`: Pending, Approved, Rejected, Cancelled

---

## Frontend Standards

### 1. Component Pattern

#### ✅ Functional Components con Hooks

```javascript
import { useState, useEffect } from 'react';
import { useApiData } from '../../hooks';
import ppeRequestsApi from '../../services/api/ppeRequests';
import { LoadingSpinner, ErrorMessage } from '../../components/ui';
import { PPE_REQUEST_STATUS } from '../../constants';

/**
 * PPE Requests Dashboard Component
 * Displays and manages PPE requests for Admin/Manager users
 */
const PPERequestsDashboard = () => {
  const { user } = useAuth();
  const [filterStatus, setFilterStatus] = useState('');

  // ✅ Usa useApiData per fetching dati
  const {
    data: requests,
    loading,
    error,
    refetch: loadRequests
  } = useApiData(
    () => user.role === 'Admin' || user.role === 'Manager'
      ? ppeRequestsApi.getAllRequests(filterStatus || null)
      : ppeRequestsApi.getMyRequests(),
    [filterStatus], // Dependencies per re-fetch
    { errorMessage: 'Impossibile caricare le richieste PPE' }
  );

  // ✅ Gestione errori con useNotification (NO alert/prompt nativi!)
  const { showSuccess, showError } = useNotification();

  const handleApprove = async (id) => {
    try {
      // NOTE: Approval requires Admin/Manager role (checked by backend)
      // Backend validates request status is 'Pending'
      await ppeRequestsApi.approveRequest(id, { notes: 'Approvato' });
      showSuccess('Richiesta approvata con successo');
      loadRequests();
    } catch (err) {
      showError(`Errore: ${err.message}`);
    }
  };

  // ✅ Early returns per loading/error
  if (loading) return <LoadingSpinner />;
  if (error) return <ErrorMessage message={error} />;

  return (
    <div className="p-6">
      <h1 className="text-2xl font-bold mb-6">Richieste DPI</h1>

      {/* Filters */}
      <div className="mb-4">
        <select
          value={filterStatus}
          onChange={(e) => setFilterStatus(e.target.value)}
          className="border rounded px-3 py-2"
        >
          <option value="">Tutti gli stati</option>
          <option value={PPE_REQUEST_STATUS.PENDING}>In Attesa</option>
          <option value={PPE_REQUEST_STATUS.APPROVED}>Approvato</option>
          <option value={PPE_REQUEST_STATUS.REJECTED}>Rifiutato</option>
        </select>
      </div>

      {/* Requests list */}
      <div className="space-y-4">
        {requests.map(request => (
          <RequestCard
            key={request.id}
            request={request}
            onApprove={handleApprove}
          />
        ))}
      </div>
    </div>
  );
};

export default PPERequestsDashboard;
```

### 2. Custom Hooks

#### useApiData - Fetching Dati Standardizzato

```javascript
import { useApiData } from '../hooks';
import myApi from '../services/api/myApi';

// ✅ PATTERN STANDARD
const { data, loading, error, refetch, setData } = useApiData(
  () => myApi.getData(params),
  [params], // Dependencies
  {
    loadOnMount: true,  // Default: true
    errorMessage: 'Custom error message'
  }
);

// Refresh manuale
<button onClick={refetch}>Ricarica</button>
```

#### useNotification - Feedback Utente

```javascript
import { useNotification } from '../hooks';

const { successMessage, errorMessage, showSuccess, showError, clearMessages } = useNotification();

// ✅ Mostra successo
showSuccess('Operazione completata!');

// ✅ Mostra errore
showError('Errore durante l\'operazione');

// Display in UI
{successMessage && <div className="alert-success">{successMessage}</div>}
{errorMessage && <div className="alert-error">{errorMessage}</div>}
```

### 3. API Service Pattern

#### ✅ Pattern Standard

```javascript
import api from '../api';

/**
 * PPE Requests API Service
 * Handles all API calls related to PPE request management
 *
 * @module services/api/ppeRequests
 */
const ppeRequestsApi = {
  /**
   * Get all PPE requests with optional status filter (Admin/Manager only)
   *
   * @async
   * @param {string|null} status - Optional status filter (Pending, Approved, etc.)
   * @returns {Promise<Array<Object>>} Array of PPE request objects
   * @throws {Error} If user is not authorized or request fails
   *
   * @example
   * const requests = await ppeRequestsApi.getAllRequests('Pending');
   */
  getAllRequests: async (status = null) => {
    const params = status ? { status } : {};
    const response = await api.get('/ppe/requests', { params });
    return response.data;
  },

  // ... altri metodi con JSDoc completo
};

export default ppeRequestsApi;
```

### 4. ConfirmDialog Usage

#### ✅ NO alert/confirm nativi!

```javascript
import { useState } from 'react';
import { ConfirmDialog } from '../components/ui';

const MyComponent = () => {
  const [showConfirm, setShowConfirm] = useState(false);
  const [selectedId, setSelectedId] = useState(null);

  const handleDeleteClick = (id) => {
    setSelectedId(id);
    setShowConfirm(true);
  };

  const confirmDelete = async () => {
    await api.deleteItem(selectedId);
    setShowConfirm(false);
  };

  return (
    <>
      <button onClick={() => handleDeleteClick(123)}>
        Elimina
      </button>

      <ConfirmDialog
        isOpen={showConfirm}
        onClose={() => setShowConfirm(false)}
        onConfirm={confirmDelete}
        title="Conferma eliminazione"
        message="Sei sicuro di voler eliminare questo elemento?"
        variant="danger"
      />
    </>
  );
};
```

#### Con input personalizzato (es. motivo rifiuto)

```javascript
const [showRejectDialog, setShowRejectDialog] = useState(false);
const [rejectReason, setRejectReason] = useState('');

<ConfirmDialog
  isOpen={showRejectDialog}
  onClose={() => {
    setShowRejectDialog(false);
    setRejectReason('');
  }}
  onConfirm={async () => {
    await api.rejectRequest(id, { rejectionReason: rejectReason });
    setShowRejectDialog(false);
  }}
  title="Rifiuta Richiesta"
  message="Inserisci il motivo del rifiuto:"
  variant="warning"
>
  <textarea
    value={rejectReason}
    onChange={(e) => setRejectReason(e.target.value)}
    className="w-full p-2 border rounded-lg"
    rows={3}
    placeholder="Motivo..."
    required
  />
</ConfirmDialog>
```

---

## Coerenza FE-BE

### 1. Status Values

#### ✅ SEMPRE PascalCase

**Backend**:
```csharp
using BadgeSystem.API.Models.Enums;

request.Status = PPERequestStatus.Pending;  // ✅
request.Status = "pending";                 // ❌ NO lowercase
```

**Frontend**:
```javascript
import { PPE_REQUEST_STATUS } from '../constants';

if (request.status === PPE_REQUEST_STATUS.PENDING) {  // ✅
  // ...
}

if (request.status === 'pending') {  // ❌ NO lowercase
  // ...
}
```

### 2. Response Format

**Backend restituisce sempre dato diretto**:
```csharp
return Ok(requests);  // Response: Array o Object diretto
```

**Frontend usa Axios che wrappa in response.data**:
```javascript
const response = await api.get('/ppe/requests');
return response.data;  // Estrae il dato dall'Axios wrapper
```

### 3. Error Handling

**Backend**:
```csharp
throw new KeyNotFoundException("User not found");
```

**Frontend riceve**:
```javascript
catch (err) {
  // err.response.data = { message: "User not found" }
  console.error(err.response?.data?.message || err.message);
}
```

---

## Testing

### Backend - Unit Tests

```bash
cd BadgeSystem.API.Tests
dotnet test --verbosity normal
```

**Obiettivo**: 100% test passano (attualmente 250/250)

### Frontend - Build Check

```bash
cd badge-system-frontend
npm run build
```

**Deve completare senza errori**

---

## Deployment

### Backend

```bash
cd BadgeSystem.API
dotnet build --configuration Release
dotnet publish --configuration Release --output ./publish
```

### Frontend

```bash
cd badge-system-frontend
npm run build
# Output in dist/
```

---

## Checklist Pre-Commit

- [ ] Backend: Tutti i test unit passano (250/250)
- [ ] Frontend: Build production senza errori
- [ ] Nessun `alert()` o `prompt()` nativo aggiunto
- [ ] Status values in PascalCase
- [ ] Controller usano `ExecuteAsync`
- [ ] Commenti XML (backend) o JSDoc (frontend) presenti
- [ ] Nessun breaking change nelle API
- [ ] Pattern consistente con questa guida

---

## 📚 Risorse Aggiuntive

- **API Documentation**: (TODO: Swagger/OpenAPI)
- **Architecture Decision Records**: `docs/ADR/`
- **Piano Refactoring**: `.claude/plans/greedy-wibbling-lobster.md`

---

**Ultimo aggiornamento**: Dicembre 2025
**Versione**: 1.0.0
