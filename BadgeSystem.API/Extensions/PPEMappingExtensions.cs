using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;

namespace BadgeSystem.API.Extensions;

/// <summary>
/// Extension methods for PPE entity to DTO mapping
/// Centralizes mapping logic to reduce code duplication
/// </summary>
public static class PPEMappingExtensions
{
    /// <summary>
    /// Maps PPERequest entity to PPERequestDto
    /// </summary>
    public static PPERequestDto ToDto(this PPERequest request)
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

    /// <summary>
    /// Maps PPERequestStatsDto for a user
    /// </summary>
    public static PPERequestStatsDto ToStatsDto(this User user, List<PPERequest> requests)
    {
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

        return new PPERequestStatsDto
        {
            UserId = user.Id,
            UserFullName = user.FullName,
            TotalRequests = requests.Count,
            ApprovedRequests = requests.Count(r => r.Status == "Approved" || r.Status == "Fulfilled"),
            RejectedRequests = requests.Count(r => r.Status == "Rejected"),
            PendingRequests = requests.Count(r => r.Status == "Pending"),
            LastRequestDate = requests.OrderByDescending(r => r.RequestDate).FirstOrDefault()?.RequestDate,
            RequestsLast30Days = requests.Count(r => r.RequestDate >= thirtyDaysAgo)
        };
    }

    /// <summary>
    /// Maps collection of PPERequest entities to DTOs
    /// </summary>
    public static List<PPERequestDto> ToDtoList(this IEnumerable<PPERequest> requests)
    {
        return requests.Select(r => r.ToDto()).ToList();
    }
}
