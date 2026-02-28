namespace BadgeSystem.API.Models.Enums;

/// <summary>
/// Leave request status constants
/// These values must match exactly with frontend constants
/// </summary>
public static class LeaveRequestStatus
{
    /// <summary>
    /// Request is pending approval
    /// </summary>
    public const string Pending = "Pending";

    /// <summary>
    /// Request has been approved
    /// </summary>
    public const string Approved = "Approved";

    /// <summary>
    /// Request has been rejected
    /// </summary>
    public const string Rejected = "Rejected";

    /// <summary>
    /// Request has been cancelled
    /// </summary>
    public const string Cancelled = "Cancelled";

    /// <summary>
    /// Gets all valid status values
    /// </summary>
    public static readonly string[] AllStatuses =
    {
        Pending,
        Approved,
        Rejected,
        Cancelled
    };

    /// <summary>
    /// Validates if a status string is valid
    /// </summary>
    public static bool IsValid(string status)
    {
        return AllStatuses.Contains(status);
    }
}
