using System.Net;
using System.Net.Mail;
using System.Text;
using BadgeSystem.API.Data;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BadgeSystem.API.Services;

public class EmailNotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(
        ApplicationDbContext context,
        IConfiguration configuration,
        ILogger<EmailNotificationService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Invia email di avviso scadenza DPI
    /// </summary>
    public async Task SendExpiryWarningEmailAsync(PPEAssignment assignment)
    {
        try
        {
            var user = await _context.Users.FindAsync(assignment.UserId);
            if (user == null || string.IsNullOrEmpty(user.Email))
            {
                _logger.LogWarning($"User {assignment.UserId} not found or has no email");
                return;
            }

            var item = await _context.PPEItems
                .Include(i => i.PPEType)
                .FirstOrDefaultAsync(i => i.Id == assignment.PPEItemId);

            if (item == null) return;

            var daysUntilExpiry = (item.ExpiryDate!.Value - DateTime.UtcNow).Days;

            var subject = "⚠️ Avviso Scadenza DPI - SmartTimbra";
            var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #f59e0b; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9fafb; padding: 20px; border: 1px solid #e5e7eb; }}
        .alert-box {{ background-color: #fef3c7; border-left: 4px solid #f59e0b; padding: 15px; margin: 20px 0; }}
        .details {{ background-color: white; padding: 15px; border-radius: 5px; margin: 15px 0; }}
        .footer {{ text-align: center; color: #6b7280; font-size: 12px; margin-top: 20px; }}
        .button {{ display: inline-block; padding: 10px 20px; background-color: #2563eb; color: white; text-decoration: none; border-radius: 5px; margin-top: 15px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Avviso Scadenza DPI</h1>
        </div>
        <div class='content'>
            <p>Gentile <strong>{user.FullName}</strong>,</p>

            <div class='alert-box'>
                <strong>⚠️ Il tuo Dispositivo di Protezione Individuale sta per scadere!</strong>
            </div>

            <p>Ti informiamo che il seguente DPI assegnato scadrà tra <strong>{daysUntilExpiry} giorni</strong>:</p>

            <div class='details'>
                <p><strong>Tipo DPI:</strong> {item.PPEType.Name}</p>
                <p><strong>Categoria:</strong> {item.PPEType.Category}</p>
                <p><strong>Codice Articolo:</strong> {item.SerialNumber}</p>
                <p><strong>Data Scadenza:</strong> {item.ExpiryDate.Value:dd/MM/yyyy}</p>
                <p><strong>Data Assegnazione:</strong> {assignment.AssignedDate:dd/MM/yyyy}</p>
            </div>

            <p><strong>Azione Richiesta:</strong></p>
            <ul>
                <li>Contatta il tuo responsabile per richiedere un nuovo DPI</li>
                <li>Oppure crea una nuova richiesta DPI sul sistema SmartTimbra</li>
            </ul>

            <a href='#' class='button'>Richiedi Nuovo DPI</a>

            <p style='margin-top: 20px; font-size: 12px; color: #6b7280;'>
                <strong>Nota:</strong> È obbligatorio sostituire il DPI prima della scadenza per garantire la tua sicurezza sul posto di lavoro.
            </p>
        </div>
        <div class='footer'>
            <p>Questo è un messaggio automatico generato da SmartTimbra.</p>
            <p>Si prega di non rispondere a questa email.</p>
        </div>
    </div>
</body>
</html>";

            await SendEmailAsync(user.Email, subject, body);

            // Invia copia a manager
            var managers = await GetManagerEmailsAsync();
            if (managers.Any())
            {
                var managerSubject = $"[Manager] Scadenza DPI - {user.FullName}";
                await SendBulkEmailAsync(managers, managerSubject, body);
            }

            _logger.LogInformation($"Expiry warning email sent to {user.Email} for PPE {item.SerialNumber}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending expiry warning email for assignment {assignment.Id}");
            throw;
        }
    }

    /// <summary>
    /// Invia email per notifiche richieste DPI
    /// </summary>
    public async Task SendRequestNotificationEmailAsync(PPERequest request, string notificationType)
    {
        try
        {
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null || string.IsNullOrEmpty(user.Email))
            {
                _logger.LogWarning($"User {request.UserId} not found or has no email");
                return;
            }

            var ppeType = await _context.PPETypes.FindAsync(request.PPETypeId);
            if (ppeType == null) return;

            string subject, body;

            switch (notificationType)
            {
                case "RequestPending":
                    // Email a manager
                    subject = $"📋 Nuova Richiesta DPI - {user.FullName}";
                    body = GenerateRequestPendingEmail(request, user, ppeType);
                    var managers = await GetManagerEmailsAsync();
                    await SendBulkEmailAsync(managers, subject, body);
                    break;

                case "RequestApproved":
                    subject = "✅ Richiesta DPI Approvata - SmartTimbra";
                    body = GenerateRequestApprovedEmail(request, user, ppeType);
                    await SendEmailAsync(user.Email, subject, body);
                    break;

                case "RequestRejected":
                    subject = "❌ Richiesta DPI Rifiutata - SmartTimbra";
                    body = GenerateRequestRejectedEmail(request, user, ppeType);
                    await SendEmailAsync(user.Email, subject, body);
                    break;

                case "RequestFulfilled":
                    subject = "✅ Richiesta DPI Evasa - SmartTimbra";
                    body = GenerateRequestFulfilledEmail(request, user, ppeType);
                    await SendEmailAsync(user.Email, subject, body);
                    break;
            }

            _logger.LogInformation($"Request notification email ({notificationType}) sent for request {request.TicketNumber}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending request notification email for request {request.Id}");
            throw;
        }
    }

    /// <summary>
    /// Invia email per alert scorte basse
    /// </summary>
    public async Task SendLowStockAlertEmailAsync(PPEInventory inventory)
    {
        try
        {
            var ppeType = await _context.PPETypes.FindAsync(inventory.PPETypeId);
            if (ppeType == null) return;

            var available = inventory.QuantityInStock - inventory.QuantityAssigned;
            var isUrgent = ppeType.MinimumStockLevel.HasValue && available <= ppeType.MinimumStockLevel.Value;

            var subject = isUrgent
                ? "🚨 URGENTE: Scorte DPI Critiche - SmartTimbra"
                : "⚠️ Alert: Scorte DPI da Riordinare - SmartTimbra";

            var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: {(isUrgent ? "#dc2626" : "#f59e0b")}; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9fafb; padding: 20px; border: 1px solid #e5e7eb; }}
        .alert-box {{ background-color: {(isUrgent ? "#fee2e2" : "#fef3c7")}; border-left: 4px solid {(isUrgent ? "#dc2626" : "#f59e0b")}; padding: 15px; margin: 20px 0; }}
        .details {{ background-color: white; padding: 15px; border-radius: 5px; margin: 15px 0; }}
        .footer {{ text-align: center; color: #6b7280; font-size: 12px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>{(isUrgent ? "🚨 SCORTE CRITICHE" : "⚠️ ALERT SCORTE")}</h1>
        </div>
        <div class='content'>
            <div class='alert-box'>
                <strong>{(isUrgent ? "ATTENZIONE: Le scorte sono scese sotto il livello minimo!" : "Le scorte hanno raggiunto il punto di riordino")}</strong>
            </div>

            <p>Il seguente articolo DPI richiede attenzione immediata:</p>

            <div class='details'>
                <p><strong>Tipo DPI:</strong> {ppeType.Name}</p>
                <p><strong>Categoria:</strong> {ppeType.Category}</p>
                {(string.IsNullOrEmpty(inventory.Size) ? "" : $"<p><strong>Taglia:</strong> {inventory.Size}</p>")}
                <hr style='margin: 15px 0; border: none; border-top: 1px solid #e5e7eb;' />
                <p><strong>Quantità in Magazzino:</strong> {inventory.QuantityInStock}</p>
                <p><strong>Quantità Assegnati:</strong> {inventory.QuantityAssigned}</p>
                <p><strong style='color: {(isUrgent ? "#dc2626" : "#f59e0b")};'>Quantità Disponibili:</strong> <strong>{available}</strong></p>
                <p><strong>Quantità in Ordine:</strong> {inventory.QuantityOnOrder}</p>
                <hr style='margin: 15px 0; border: none; border-top: 1px solid #e5e7eb;' />
                <p><strong>Soglia Minima:</strong> {ppeType.MinimumStockLevel ?? 0}</p>
                <p><strong>Punto di Riordino:</strong> {ppeType.ReorderPoint ?? 0}</p>
            </div>

            <p><strong>Azione Richiesta:</strong></p>
            <ul>
                <li>Verificare le scorte in magazzino</li>
                <li>Effettuare un nuovo ordine di approvvigionamento</li>
                <li>Aggiornare il sistema con la quantità ordinata</li>
            </ul>

            <p style='margin-top: 20px; font-size: 12px; color: #6b7280;'>
                <strong>Ultimo Controllo Scorte:</strong> {inventory.LastStockCheck:dd/MM/yyyy HH:mm}
            </p>
        </div>
        <div class='footer'>
            <p>Questo è un messaggio automatico generato da SmartTimbra.</p>
            <p>Si prega di non rispondere a questa email.</p>
        </div>
    </div>
</body>
</html>";

            var managers = await GetManagerEmailsAsync();
            await SendBulkEmailAsync(managers, subject, body);

            _logger.LogInformation($"Low stock alert email sent for {ppeType.Name} (Size: {inventory.Size ?? "N/A"})");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending low stock alert email for inventory {inventory.Id}");
            throw;
        }
    }

    /// <summary>
    /// Invia email per taglie form completato
    /// </summary>
    public async Task SendSizeFormCompletedEmailAsync(int userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return;

            var sizes = await _context.UserSizes
                .Include(s => s.PPEType)
                .Where(s => s.UserId == userId)
                .ToListAsync();

            var subject = $"📝 Taglie DPI Completate - {user.FullName}";

            var sizesHtml = new StringBuilder();
            foreach (var size in sizes)
            {
                sizesHtml.AppendLine($"<li><strong>{size.PPEType.Name}:</strong> {size.Size}</li>");
            }

            var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #10b981; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9fafb; padding: 20px; border: 1px solid #e5e7eb; }}
        .details {{ background-color: white; padding: 15px; border-radius: 5px; margin: 15px 0; }}
        .footer {{ text-align: center; color: #6b7280; font-size: 12px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📝 Taglie DPI Registrate</h1>
        </div>
        <div class='content'>
            <p>Il dipendente <strong>{user.FullName}</strong> (Badge: {user.BadgeCode}) ha completato la registrazione delle taglie DPI.</p>

            <div class='details'>
                <p><strong>Taglie Registrate:</strong></p>
                <ul>
                    {sizesHtml}
                </ul>
                <p style='margin-top: 15px;'><strong>Data Completamento:</strong> {user.SizeFormCompletedAt:dd/MM/yyyy HH:mm}</p>
            </div>

            <p>Le taglie sono ora disponibili nel sistema per future assegnazioni DPI.</p>
        </div>
        <div class='footer'>
            <p>Questo è un messaggio automatico generato da SmartTimbra.</p>
        </div>
    </div>
</body>
</html>";

            var managers = await GetManagerEmailsAsync();
            await SendBulkEmailAsync(managers, subject, body);

            _logger.LogInformation($"Size form completed email sent for user {user.FullName}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending size form completed email for user {userId}");
            throw;
        }
    }

    /// <summary>
    /// Invia email a lista di destinatari
    /// </summary>
    public async Task SendBulkEmailAsync(List<string> recipients, string subject, string body)
    {
        foreach (var recipient in recipients)
        {
            await SendEmailAsync(recipient, subject, body);
        }
    }

    #region Private Methods

    private async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
            var useSsl = bool.Parse(_configuration["EmailSettings:UseSsl"] ?? "true");
            var username = _configuration["EmailSettings:Username"];
            var password = _configuration["EmailSettings:Password"];
            var fromEmail = _configuration["EmailSettings:FromEmail"];
            var fromName = _configuration["EmailSettings:FromName"];

            // Verifica configurazione
            if (string.IsNullOrEmpty(smtpServer) || string.IsNullOrEmpty(username))
            {
                _logger.LogWarning("Email settings not configured. Skipping email send.");
                return;
            }

            using var client = new SmtpClient(smtpServer, smtpPort)
            {
                EnableSsl = useSsl,
                Credentials = new NetworkCredential(username, password)
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail ?? username, fromName ?? "SmartTimbra DPI System"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);

            _logger.LogInformation($"Email sent successfully to {toEmail}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send email to {toEmail}");
            // Non propaghiamo l'errore per evitare di bloccare il flusso principale
        }
    }

    private async Task<List<string>> GetManagerEmailsAsync()
    {
        return await _context.Users
            .Where(u => (u.Role == "Manager" || u.Role == "Admin") && !string.IsNullOrEmpty(u.Email))
            .Select(u => u.Email!)
            .ToListAsync();
    }

    private string GenerateRequestPendingEmail(PPERequest request, User user, PPEType ppeType)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #3b82f6; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9fafb; padding: 20px; border: 1px solid #e5e7eb; }}
        .ticket {{ background-color: #dbeafe; padding: 10px; text-align: center; font-size: 18px; font-weight: bold; margin: 15px 0; border-radius: 5px; }}
        .details {{ background-color: white; padding: 15px; border-radius: 5px; margin: 15px 0; }}
        .footer {{ text-align: center; color: #6b7280; font-size: 12px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📋 Nuova Richiesta DPI</h1>
        </div>
        <div class='content'>
            <div class='ticket'>
                TICKET: {request.TicketNumber}
            </div>

            <p>È stata ricevuta una nuova richiesta DPI che necessita di approvazione:</p>

            <div class='details'>
                <p><strong>Richiedente:</strong> {user.FullName} ({user.BadgeCode})</p>
                <p><strong>Tipo DPI:</strong> {ppeType.Name}</p>
                <p><strong>Categoria:</strong> {ppeType.Category}</p>
                {(string.IsNullOrEmpty(request.Size) ? "" : $"<p><strong>Taglia:</strong> {request.Size}</p>")}
                <p><strong>Motivo:</strong> {request.Reason}</p>
                {(string.IsNullOrEmpty(request.Notes) ? "" : $"<p><strong>Note:</strong> {request.Notes}</p>")}
                <p><strong>Data Richiesta:</strong> {request.RequestDate:dd/MM/yyyy HH:mm}</p>
            </div>

            <p><strong>Azione Richiesta:</strong> Accedi al sistema SmartTimbra per approvare o rifiutare la richiesta.</p>
        </div>
        <div class='footer'>
            <p>Questo è un messaggio automatico generato da SmartTimbra.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GenerateRequestApprovedEmail(PPERequest request, User user, PPEType ppeType)
    {
        var approvedBy = _context.Users.Find(request.ApprovedByUserId);

        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #10b981; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9fafb; padding: 20px; border: 1px solid #e5e7eb; }}
        .ticket {{ background-color: #d1fae5; padding: 10px; text-align: center; font-size: 18px; font-weight: bold; margin: 15px 0; border-radius: 5px; }}
        .details {{ background-color: white; padding: 15px; border-radius: 5px; margin: 15px 0; }}
        .footer {{ text-align: center; color: #6b7280; font-size: 12px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>✅ Richiesta DPI Approvata</h1>
        </div>
        <div class='content'>
            <p>Gentile <strong>{user.FullName}</strong>,</p>

            <div class='ticket'>
                TICKET: {request.TicketNumber}
            </div>

            <p>La tua richiesta DPI è stata <strong>APPROVATA</strong>!</p>

            <div class='details'>
                <p><strong>Tipo DPI:</strong> {ppeType.Name}</p>
                {(string.IsNullOrEmpty(request.Size) ? "" : $"<p><strong>Taglia:</strong> {request.Size}</p>")}
                <p><strong>Approvata da:</strong> {approvedBy?.FullName ?? "N/A"}</p>
                <p><strong>Data Approvazione:</strong> {request.ApprovedDate:dd/MM/yyyy HH:mm}</p>
            </div>

            <p>Il materiale sarà preparato e ti verrà notificato quando sarà pronto per il ritiro.</p>
        </div>
        <div class='footer'>
            <p>Questo è un messaggio automatico generato da SmartTimbra.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GenerateRequestRejectedEmail(PPERequest request, User user, PPEType ppeType)
    {
        var rejectedBy = _context.Users.Find(request.ApprovedByUserId);

        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #dc2626; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9fafb; padding: 20px; border: 1px solid #e5e7eb; }}
        .ticket {{ background-color: #fee2e2; padding: 10px; text-align: center; font-size: 18px; font-weight: bold; margin: 15px 0; border-radius: 5px; }}
        .details {{ background-color: white; padding: 15px; border-radius: 5px; margin: 15px 0; }}
        .footer {{ text-align: center; color: #6b7280; font-size: 12px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>❌ Richiesta DPI Rifiutata</h1>
        </div>
        <div class='content'>
            <p>Gentile <strong>{user.FullName}</strong>,</p>

            <div class='ticket'>
                TICKET: {request.TicketNumber}
            </div>

            <p>La tua richiesta DPI è stata <strong>RIFIUTATA</strong>.</p>

            <div class='details'>
                <p><strong>Tipo DPI:</strong> {ppeType.Name}</p>
                {(string.IsNullOrEmpty(request.Size) ? "" : $"<p><strong>Taglia:</strong> {request.Size}</p>")}
                <p><strong>Rifiutata da:</strong> {rejectedBy?.FullName ?? "N/A"}</p>
                <p><strong>Motivo Rifiuto:</strong> {request.RejectionReason ?? "Non specificato"}</p>
            </div>

            <p>Per ulteriori informazioni, si prega di contattare il proprio responsabile.</p>
        </div>
        <div class='footer'>
            <p>Questo è un messaggio automatico generato da SmartTimbra.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GenerateRequestFulfilledEmail(PPERequest request, User user, PPEType ppeType)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #10b981; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9fafb; padding: 20px; border: 1px solid #e5e7eb; }}
        .ticket {{ background-color: #d1fae5; padding: 10px; text-align: center; font-size: 18px; font-weight: bold; margin: 15px 0; border-radius: 5px; }}
        .details {{ background-color: white; padding: 15px; border-radius: 5px; margin: 15px 0; }}
        .footer {{ text-align: center; color: #6b7280; font-size: 12px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>✅ Richiesta DPI Evasa</h1>
        </div>
        <div class='content'>
            <p>Gentile <strong>{user.FullName}</strong>,</p>

            <div class='ticket'>
                TICKET: {request.TicketNumber}
            </div>

            <p>La tua richiesta DPI è stata <strong>EVASA</strong>!</p>

            <div class='details'>
                <p><strong>Tipo DPI:</strong> {ppeType.Name}</p>
                {(string.IsNullOrEmpty(request.Size) ? "" : $"<p><strong>Taglia:</strong> {request.Size}</p>")}
                <p><strong>Data Evasione:</strong> {request.FulfilledDate:dd/MM/yyyy HH:mm}</p>
            </div>

            <p>Il DPI è stato assegnato e registrato nel sistema. Puoi procedere al ritiro.</p>

            <p style='margin-top: 20px; font-size: 12px; color: #6b7280;'>
                <strong>Ricorda:</strong> È necessario confermare la ricezione del DPI nel sistema.
            </p>
        </div>
        <div class='footer'>
            <p>Questo è un messaggio automatico generato da SmartTimbra.</p>
        </div>
    </div>
</body>
</html>";
    }

    #endregion
}
