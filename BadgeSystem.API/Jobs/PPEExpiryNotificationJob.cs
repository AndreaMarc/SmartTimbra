using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BadgeSystem.API.Jobs;

public class PPEExpiryNotificationJob
{
    private readonly ApplicationDbContext _context;
    private readonly PPENotificationService _notificationService;
    private readonly EmailNotificationService _emailService;
    private readonly ILogger<PPEExpiryNotificationJob> _logger;

    public PPEExpiryNotificationJob(
        ApplicationDbContext context,
        PPENotificationService notificationService,
        EmailNotificationService emailService,
        ILogger<PPEExpiryNotificationJob> logger)
    {
        _context = context;
        _notificationService = notificationService;
        _emailService = emailService;
        _logger = logger;
    }

    /// <summary>
    /// Controlla DPI in scadenza e invia notifiche
    /// Eseguito daily alle 9:00
    /// </summary>
    public async Task CheckAndNotifyExpiringPPE()
    {
        _logger.LogInformation("Starting PPE expiry check job");

        try
        {
            var twoWeeksFromNow = DateTime.UtcNow.AddDays(14);

            // Trova assegnazioni con DPI che scadono nei prossimi 14 giorni
            var expiringAssignments = await _context.PPEAssignments
                .Include(a => a.PPEItem)
                    .ThenInclude(i => i.PPEType)
                .Include(a => a.User)
                .Where(a => a.Status == "Active" &&
                           a.PPEItem.ExpiryDate != null &&
                           a.PPEItem.ExpiryDate <= twoWeeksFromNow &&
                           a.PPEItem.ExpiryDate > DateTime.UtcNow)
                .ToListAsync();

            _logger.LogInformation($"Found {expiringAssignments.Count} expiring PPE assignments");

            int notificationsSent = 0;
            int emailsSent = 0;

            foreach (var assignment in expiringAssignments)
            {
                try
                {
                    var daysUntilExpiry = (assignment.PPEItem.ExpiryDate!.Value - DateTime.UtcNow).Days;

                    // Crea notifica per l'utente
                    await _notificationService.CreateNotificationAsync(
                        new CreatePPENotificationDto
                        {
                            Type = "ExpiryWarning",
                            UserId = assignment.UserId,
                            Message = $"Il tuo DPI {assignment.PPEItem.PPEType.Name} (codice: {assignment.PPEItem.SerialNumber}) scadrà tra {daysUntilExpiry} giorni (il {assignment.PPEItem.ExpiryDate.Value:dd/MM/yyyy}). Si prega di richiedere un nuovo DPI.",
                            Priority = daysUntilExpiry <= 7 ? "High" : "Normal",
                            PPEAssignmentId = assignment.Id,
                            PPEItemId = assignment.PPEItemId
                        });

                    notificationsSent++;

                    // Invia email solo per scadenze entro 7 giorni o esattamente a 14 giorni
                    if (daysUntilExpiry <= 7 || daysUntilExpiry == 14)
                    {
                        await _emailService.SendExpiryWarningEmailAsync(assignment);
                        emailsSent++;
                    }

                    _logger.LogInformation($"Expiry notification sent for assignment {assignment.Id} (User: {assignment.User.FullName}, Days: {daysUntilExpiry})");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error sending expiry notification for assignment {assignment.Id}");
                }
            }

            _logger.LogInformation($"PPE expiry check job completed. Notifications: {notificationsSent}, Emails: {emailsSent}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in PPE expiry check job");
            throw;
        }
    }
}
