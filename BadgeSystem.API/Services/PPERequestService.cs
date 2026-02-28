using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class PPERequestService
{
    private readonly ApplicationDbContext _context;
    private readonly PPENotificationService _notificationService;

    public PPERequestService(ApplicationDbContext context, PPENotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<List<PPERequestDto>> GetAllRequestsAsync(string? status = null, int? userId = null)
    {
        var query = _context.PPERequests
            .Include(r => r.User)
                .ThenInclude(u => u.Department)
            .Include(r => r.PPEType)
            .Include(r => r.ApprovedBy)
            .Include(r => r.FulfilledByAssignment)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status == status);

        if (userId.HasValue)
            query = query.Where(r => r.UserId == userId.Value);

        var requests = await query.OrderByDescending(r => r.RequestDate).ToListAsync();

        return requests.Select(MapRequestToDto).ToList();
    }

    public async Task<PPERequestDto?> GetRequestByIdAsync(int id)
    {
        var request = await _context.PPERequests
            .Include(r => r.User)
                .ThenInclude(u => u.Department)
            .Include(r => r.PPEType)
            .Include(r => r.ApprovedBy)
            .Include(r => r.FulfilledByAssignment)
            .FirstOrDefaultAsync(r => r.Id == id);

        return request == null ? null : MapRequestToDto(request);
    }

    public async Task<PPERequestDto?> GetRequestByTicketNumberAsync(string ticketNumber)
    {
        var request = await _context.PPERequests
            .Include(r => r.User)
                .ThenInclude(u => u.Department)
            .Include(r => r.PPEType)
            .Include(r => r.ApprovedBy)
            .Include(r => r.FulfilledByAssignment)
            .FirstOrDefaultAsync(r => r.TicketNumber == ticketNumber);

        return request == null ? null : MapRequestToDto(request);
    }

    public async Task<PPERequestDto> CreateRequestAsync(int userId, CreatePPERequestDto dto)
    {
        // Check if user already has an active request for the same type
        var existingActiveRequest = await _context.PPERequests
            .AnyAsync(r => r.UserId == userId &&
                          r.PPETypeId == dto.PPETypeId &&
                          r.Status == "Pending");

        if (existingActiveRequest)
            throw new InvalidOperationException("Hai già una richiesta pendente per questo tipo di DPI");

        // Check if user already has an active assignment for the same type
        var existingActiveAssignment = await _context.PPEAssignments
            .Include(a => a.PPEItem)
            .AnyAsync(a => a.UserId == userId &&
                          a.PPEItem.PPETypeId == dto.PPETypeId &&
                          a.Status == "Active");

        if (existingActiveAssignment)
            throw new InvalidOperationException("Hai già un DPI attivo di questo tipo assegnato");

        var request = new PPERequest
        {
            UserId = userId,
            PPETypeId = dto.PPETypeId,
            Size = dto.Size,
            Reason = dto.Reason,
            Notes = dto.Notes,
            Status = "Pending",
            TicketNumber = await GenerateTicketNumberAsync(),
            RequestDate = DateTime.UtcNow
        };

        _context.PPERequests.Add(request);
        await _context.SaveChangesAsync();

        // Create notification for managers
        var ppeType = await _context.PPETypes.FindAsync(dto.PPETypeId);
        var user = await _context.Users.FindAsync(userId);

        await _notificationService.CreateNotificationAsync(new CreatePPENotificationDto
        {
            Type = "RequestPending",
            UserId = null, // Broadcast to managers
            Message = $"Nuova richiesta DPI: {user?.FullName} ha richiesto {ppeType?.Name} (Ticket #{request.TicketNumber})",
            Priority = "Normal",
            PPERequestId = request.Id
        });

        return (await GetRequestByIdAsync(request.Id))!;
    }

    public async Task<PPERequestDto> ApproveRequestAsync(int requestId, int approvedByUserId, ApproveRejectPPERequestDto? dto = null)
    {
        var request = await _context.PPERequests
            .Include(r => r.User)
            .Include(r => r.PPEType)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
            throw new KeyNotFoundException("Richiesta non trovata");

        if (request.Status != "Pending")
            throw new InvalidOperationException("Solo le richieste in attesa possono essere approvate");

        request.Status = "Approved";
        request.ApprovedDate = DateTime.UtcNow;
        request.ApprovedByUserId = approvedByUserId;
        request.Notes = dto?.Notes ?? request.Notes;

        await _context.SaveChangesAsync();

        // Create notification for user
        await _notificationService.CreateNotificationAsync(new CreatePPENotificationDto
        {
            Type = "RequestApproved",
            UserId = request.UserId,
            Message = $"La tua richiesta di {request.PPEType.Name} (Ticket #{request.TicketNumber}) è stata approvata",
            Priority = "Normal",
            PPERequestId = request.Id
        });

        return (await GetRequestByIdAsync(requestId))!;
    }

    public async Task<PPERequestDto> RejectRequestAsync(int requestId, int rejectedByUserId, ApproveRejectPPERequestDto dto)
    {
        var request = await _context.PPERequests
            .Include(r => r.User)
            .Include(r => r.PPEType)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
            throw new KeyNotFoundException("Richiesta non trovata");

        if (request.Status != "Pending")
            throw new InvalidOperationException("Solo le richieste in attesa possono essere rifiutate");

        if (string.IsNullOrWhiteSpace(dto.RejectionReason))
            throw new ArgumentException("Il motivo del rifiuto è obbligatorio");

        request.Status = "Rejected";
        request.ApprovedDate = DateTime.UtcNow;
        request.ApprovedByUserId = rejectedByUserId;
        request.RejectionReason = dto.RejectionReason;
        request.Notes = dto.Notes ?? request.Notes;

        await _context.SaveChangesAsync();

        // Create notification for user
        await _notificationService.CreateNotificationAsync(new CreatePPENotificationDto
        {
            Type = "RequestRejected",
            UserId = request.UserId,
            Message = $"La tua richiesta di {request.PPEType.Name} (Ticket #{request.TicketNumber}) è stata rifiutata: {dto.RejectionReason}",
            Priority = "Normal",
            PPERequestId = request.Id
        });

        return (await GetRequestByIdAsync(requestId))!;
    }

    public async Task<PPERequestDto> FulfillRequestAsync(int requestId, FulfillPPERequestDto dto, int assignedByUserId)
    {
        var request = await _context.PPERequests
            .Include(r => r.User)
            .Include(r => r.PPEType)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
            throw new KeyNotFoundException("Richiesta non trovata");

        if (request.Status != "Approved")
            throw new InvalidOperationException("Solo le richieste approvate possono essere evase");

        // Check if item exists and is available
        var item = await _context.PPEItems
            .FirstOrDefaultAsync(i => i.Id == dto.PPEItemId && i.Status == "InStock");

        if (item == null)
            throw new InvalidOperationException("Articolo DPI non disponibile");

        if (item.PPETypeId != request.PPETypeId)
            throw new InvalidOperationException("L'articolo non corrisponde al tipo richiesto");

        // Create assignment
        var assignment = new PPEAssignment
        {
            PPEItemId = dto.PPEItemId,
            UserId = request.UserId,
            AssignedById = assignedByUserId,
            AssignedDate = DateTime.UtcNow,
            ConditionAtIssue = dto.ConditionAtIssue,
            Status = "Active",
            Notes = dto.Notes
        };

        _context.PPEAssignments.Add(assignment);

        // Update item status
        item.Status = "Assigned";

        // Update request
        request.Status = "Fulfilled";
        request.FulfilledDate = DateTime.UtcNow;
        request.FulfilledByAssignmentId = assignment.Id;

        await _context.SaveChangesAsync();

        // Create notification for user
        await _notificationService.CreateNotificationAsync(new CreatePPENotificationDto
        {
            Type = "RequestFulfilled",
            UserId = request.UserId,
            Message = $"La tua richiesta (Ticket #{request.TicketNumber}) è stata evasa. Il DPI {request.PPEType.Name} è stato assegnato",
            Priority = "Normal",
            PPERequestId = request.Id,
            PPEAssignmentId = assignment.Id
        });

        return (await GetRequestByIdAsync(requestId))!;
    }

    public async Task<PPERequestStatsDto> GetUserRequestStatsAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("Utente non trovato");

        var requests = await _context.PPERequests
            .Where(r => r.UserId == userId)
            .ToListAsync();

        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

        return new PPERequestStatsDto
        {
            UserId = userId,
            UserFullName = user.FullName,
            TotalRequests = requests.Count,
            ApprovedRequests = requests.Count(r => r.Status == "Approved" || r.Status == "Fulfilled"),
            RejectedRequests = requests.Count(r => r.Status == "Rejected"),
            PendingRequests = requests.Count(r => r.Status == "Pending"),
            LastRequestDate = requests.OrderByDescending(r => r.RequestDate).FirstOrDefault()?.RequestDate,
            RequestsLast30Days = requests.Count(r => r.RequestDate >= thirtyDaysAgo)
        };
    }

    public async Task<object> GetRequestStatisticsAsync()
    {
        var allRequests = await _context.PPERequests.ToListAsync();

        return new
        {
            totalRequests = allRequests.Count,
            pendingRequests = allRequests.Count(r => r.Status == "Pending"),
            approvedRequests = allRequests.Count(r => r.Status == "Approved"),
            fulfilledRequests = allRequests.Count(r => r.Status == "Fulfilled"),
            rejectedRequests = allRequests.Count(r => r.Status == "Rejected"),
            cancelledRequests = allRequests.Count(r => r.Status == "Cancelled")
        };
    }

    private async Task<string> GenerateTicketNumberAsync()
    {
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var prefix = $"PPE-{today}-";

        var lastTicket = await _context.PPERequests
            .Where(r => r.TicketNumber.StartsWith(prefix))
            .OrderByDescending(r => r.TicketNumber)
            .Select(r => r.TicketNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastTicket != null)
        {
            var numberPart = lastTicket.Substring(prefix.Length);
            if (int.TryParse(numberPart, out int currentNumber))
            {
                nextNumber = currentNumber + 1;
            }
        }

        return $"{prefix}{nextNumber:D5}";
    }

    private PPERequestDto MapRequestToDto(PPERequest request)
    {
        return new PPERequestDto
        {
            Id = request.Id,
            UserId = request.UserId,
            UserFullName = request.User?.FullName ?? "",
            DepartmentName = request.User?.Department?.Name,
            PPETypeId = request.PPETypeId,
            PPETypeName = request.PPEType?.Name ?? "",
            PPETypeCategory = request.PPEType?.Category ?? "",
            Size = request.Size,
            Reason = request.Reason,
            Status = request.Status,
            TicketNumber = request.TicketNumber,
            RequestDate = request.RequestDate,
            ApprovedDate = request.ApprovedDate,
            ApprovedByUserId = request.ApprovedByUserId,
            ApprovedByName = request.ApprovedBy?.FullName,
            RejectionReason = request.RejectionReason,
            FulfilledByAssignmentId = request.FulfilledByAssignmentId,
            FulfilledDate = request.FulfilledDate,
            Notes = request.Notes,
            DaysPending = request.Status == "Pending"
                ? (int)(DateTime.UtcNow - request.RequestDate).TotalDays
                : 0
        };
    }
}
