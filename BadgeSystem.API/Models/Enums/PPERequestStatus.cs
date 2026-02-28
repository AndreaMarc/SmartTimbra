namespace BadgeSystem.API.Models.Enums;

/// <summary>
/// PPE (Personal Protective Equipment) request status constants
/// These values must match exactly with frontend constants
/// </summary>
public static class PPERequestStatus
{
    /// <summary>
    /// Request is pending approval
    /// </summary>
    public const string Pending = "Pending";

    /// <summary>
    /// Request has been approved and awaiting fulfillment
    /// </summary>
    public const string Approved = "Approved";

    /// <summary>
    /// Request has been rejected
    /// </summary>
    public const string Rejected = "Rejected";

    /// <summary>
    /// Request has been fulfilled (PPE item delivered to user)
    /// </summary>
    public const string Fulfilled = "Fulfilled";

    /// <summary>
    /// Request has been cancelled by user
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
        Fulfilled,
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
