using System.Text;
using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;

namespace BadgeSystem.API.Services;

public class PPEImportService
{
    private readonly ApplicationDbContext _context;
    private readonly UserSizeService _userSizeService;
    private readonly ILogger<PPEImportService> _logger;

    public PPEImportService(
        ApplicationDbContext context,
        UserSizeService userSizeService,
        ILogger<PPEImportService> logger)
    {
        _context = context;
        _userSizeService = userSizeService;
        _logger = logger;

        // Configurazione licenza EPPlus (non commerciale)
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    /// <summary>
    /// Importa dipendenti da file Excel
    /// </summary>
    public async Task<ImportResultDto> ImportEmployeesFromExcelAsync(Stream fileStream)
    {
        var result = new ImportResultDto
        {
            TotalRows = 0,
            SuccessfulImports = 0,
            FailedImports = 0,
            Success = false,
            Errors = new List<string>()
        };

        try
        {
            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();

            if (worksheet == null)
            {
                result.Errors.Add("Il file Excel non contiene fogli di lavoro.");
                return result;
            }

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            if (rowCount <= 1)
            {
                result.Errors.Add("Il file Excel non contiene dati (solo intestazione).");
                return result;
            }

            // Verifica intestazioni (prima riga)
            var headers = new List<string>();
            for (int col = 1; col <= worksheet.Dimension.Columns; col++)
            {
                headers.Add(worksheet.Cells[1, col].Value?.ToString()?.Trim() ?? "");
            }

            // Mapping colonne Excel -> Entity
            // Assumendo formato: BadgeCode | FirstName | LastName | Email | Department | Role
            var badgeCodeCol = FindColumnIndex(headers, "badge", "codice", "matricola");
            var firstNameCol = FindColumnIndex(headers, "nome", "firstname", "first name");
            var lastNameCol = FindColumnIndex(headers, "cognome", "lastname", "last name");
            var emailCol = FindColumnIndex(headers, "email", "mail", "posta");
            var departmentCol = FindColumnIndex(headers, "reparto", "department", "settore");
            var roleCol = FindColumnIndex(headers, "ruolo", "role", "qualifica");

            if (badgeCodeCol == -1)
            {
                result.Errors.Add("Colonna 'BadgeCode' non trovata. Verificare le intestazioni.");
                return result;
            }

            // Inizia da riga 2 (dopo intestazioni)
            for (int row = 2; row <= rowCount; row++)
            {
                result.TotalRows++;

                try
                {
                    var badgeCode = GetCellValue(worksheet, row, badgeCodeCol);
                    var firstName = GetCellValue(worksheet, row, firstNameCol);
                    var lastName = GetCellValue(worksheet, row, lastNameCol);
                    var email = GetCellValue(worksheet, row, emailCol);
                    var department = GetCellValue(worksheet, row, departmentCol);
                    var role = GetCellValue(worksheet, row, roleCol);

                    // Validazioni
                    if (string.IsNullOrWhiteSpace(badgeCode))
                    {
                        result.Errors.Add($"Riga {row}: BadgeCode mancante");
                        result.FailedImports++;
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                    {
                        result.Errors.Add($"Riga {row}: Nome o Cognome mancante");
                        result.FailedImports++;
                        continue;
                    }

                    // Verifica se utente già esistente
                    var existingUser = await _context.Users
                        .FirstOrDefaultAsync(u => u.BadgeCode == badgeCode);

                    if (existingUser != null)
                    {
                        // Aggiorna utente esistente
                        existingUser.FirstName = firstName;
                        existingUser.LastName = lastName;
                        if (!string.IsNullOrEmpty(email))
                            existingUser.Email = email;
                        // Note: Department relationship needs to be handled separately

                        _context.Users.Update(existingUser);
                        result.SuccessfulImports++;
                        _logger.LogInformation($"Utente aggiornato: {badgeCode}");
                    }
                    else
                    {
                        // Crea nuovo utente
                        var newUser = new User
                        {
                            BadgeCode = badgeCode,
                            FirstName = firstName,
                            LastName = lastName,
                            Email = email,
                            // Department = null, // Department relationship needs to be handled separately
                            Role = DetermineUserRole(role),
                            PasswordHash = BCrypt.Net.BCrypt.HashPassword(badgeCode), // Password temporanea = badgeCode
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            HasCompletedSizeForm = false
                        };

                        _context.Users.Add(newUser);
                        result.SuccessfulImports++;
                        _logger.LogInformation($"Nuovo utente creato: {badgeCode}");
                    }
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Riga {row}: {ex.Message}");
                    result.FailedImports++;
                    _logger.LogError(ex, $"Errore import riga {row}");
                }
            }

            await _context.SaveChangesAsync();

            result.Success = result.FailedImports == 0;
            _logger.LogInformation($"Import dipendenti completato: {result.SuccessfulImports}/{result.TotalRows} successi");
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Errore generale: {ex.Message}");
            result.Success = false;
            _logger.LogError(ex, "Errore durante import dipendenti");
        }

        return result;
    }

    /// <summary>
    /// Importa taglie DPI da file Excel
    /// </summary>
    public async Task<ImportResultDto> ImportSizesFromExcelAsync(Stream fileStream)
    {
        var result = new ImportResultDto
        {
            TotalRows = 0,
            SuccessfulImports = 0,
            FailedImports = 0,
            Success = false,
            Errors = new List<string>()
        };

        try
        {
            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();

            if (worksheet == null)
            {
                result.Errors.Add("Il file Excel non contiene fogli di lavoro.");
                return result;
            }

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            if (rowCount <= 1)
            {
                result.Errors.Add("Il file Excel non contiene dati (solo intestazione).");
                return result;
            }

            // Verifica intestazioni
            var headers = new List<string>();
            for (int col = 1; col <= worksheet.Dimension.Columns; col++)
            {
                headers.Add(worksheet.Cells[1, col].Value?.ToString()?.Trim() ?? "");
            }

            // Mapping colonne: BadgeCode | PPETypeName | Size
            var badgeCodeCol = FindColumnIndex(headers, "badge", "codice", "matricola");
            var ppeTypeCol = FindColumnIndex(headers, "dpi", "tipo dpi", "tipologia", "articolo");
            var sizeCol = FindColumnIndex(headers, "taglia", "size", "misura");

            if (badgeCodeCol == -1 || ppeTypeCol == -1 || sizeCol == -1)
            {
                result.Errors.Add("Colonne richieste mancanti. Verificare intestazioni: BadgeCode, PPEType, Size");
                return result;
            }

            // Cache dei dati per performance
            var users = await _context.Users.ToDictionaryAsync(u => u.BadgeCode, u => u);
            var ppeTypes = await _context.PPETypes.ToDictionaryAsync(p => p.Name.ToLower(), p => p);

            // Inizia da riga 2
            for (int row = 2; row <= rowCount; row++)
            {
                result.TotalRows++;

                try
                {
                    var badgeCode = GetCellValue(worksheet, row, badgeCodeCol);
                    var ppeTypeName = GetCellValue(worksheet, row, ppeTypeCol);
                    var size = GetCellValue(worksheet, row, sizeCol);

                    // Validazioni
                    if (string.IsNullOrWhiteSpace(badgeCode))
                    {
                        result.Errors.Add($"Riga {row}: BadgeCode mancante");
                        result.FailedImports++;
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(ppeTypeName) || string.IsNullOrWhiteSpace(size))
                    {
                        result.Errors.Add($"Riga {row}: Tipo DPI o Taglia mancante");
                        result.FailedImports++;
                        continue;
                    }

                    // Trova utente
                    if (!users.TryGetValue(badgeCode, out var user))
                    {
                        result.Errors.Add($"Riga {row}: Utente con BadgeCode '{badgeCode}' non trovato");
                        result.FailedImports++;
                        continue;
                    }

                    // Trova PPEType (case insensitive, match parziale)
                    var matchingType = ppeTypes.FirstOrDefault(p =>
                        p.Key.Contains(ppeTypeName.ToLower()) ||
                        ppeTypeName.ToLower().Contains(p.Key)).Value;

                    if (matchingType == null)
                    {
                        result.Errors.Add($"Riga {row}: Tipo DPI '{ppeTypeName}' non trovato nel sistema");
                        result.FailedImports++;
                        continue;
                    }

                    // Verifica se taglia già esistente
                    var existingSize = await _context.UserSizes
                        .FirstOrDefaultAsync(s => s.UserId == user.Id && s.PPETypeId == matchingType.Id);

                    if (existingSize != null)
                    {
                        // Aggiorna taglia esistente
                        existingSize.Size = size;
                        existingSize.UpdatedAt = DateTime.UtcNow;
                        _context.UserSizes.Update(existingSize);
                    }
                    else
                    {
                        // Crea nuova taglia
                        var newSize = new UserSize
                        {
                            UserId = user.Id,
                            PPETypeId = matchingType.Id,
                            Size = size,
                            RecordedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        _context.UserSizes.Add(newSize);
                    }

                    result.SuccessfulImports++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Riga {row}: {ex.Message}");
                    result.FailedImports++;
                    _logger.LogError(ex, $"Errore import taglia riga {row}");
                }
            }

            await _context.SaveChangesAsync();

            // Aggiorna flag HasCompletedSizeForm per utenti con tutte le taglie mandatory
            var userIds = users.Values.Select(u => u.Id).ToList();
            foreach (var userId in userIds)
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null && !user.HasCompletedSizeForm)
                {
                    var mandatoryTypes = await _context.PPETypes
                        .Where(p => p.IsMandatory)
                        .Select(p => p.Id)
                        .ToListAsync();

                    var userSizes = await _context.UserSizes
                        .Where(s => s.UserId == userId)
                        .Select(s => s.PPETypeId)
                        .ToListAsync();

                    if (mandatoryTypes.All(mt => userSizes.Contains(mt)))
                    {
                        user.HasCompletedSizeForm = true;
                        user.SizeFormCompletedAt = DateTime.UtcNow;
                        _context.Users.Update(user);
                    }
                }
            }

            await _context.SaveChangesAsync();

            result.Success = result.FailedImports == 0;
            _logger.LogInformation($"Import taglie completato: {result.SuccessfulImports}/{result.TotalRows} successi");
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Errore generale: {ex.Message}");
            result.Success = false;
            _logger.LogError(ex, "Errore durante import taglie");
        }

        return result;
    }

    /// <summary>
    /// Preview dipendenti da Excel senza salvare
    /// </summary>
    public async Task<List<ImportEmployeeDto>> PreviewEmployeesAsync(Stream fileStream)
    {
        var preview = new List<ImportEmployeeDto>();

        try
        {
            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();

            if (worksheet == null) return preview;

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            if (rowCount <= 1) return preview;

            var headers = new List<string>();
            for (int col = 1; col <= worksheet.Dimension.Columns; col++)
            {
                headers.Add(worksheet.Cells[1, col].Value?.ToString()?.Trim() ?? "");
            }

            var badgeCodeCol = FindColumnIndex(headers, "badge", "codice", "matricola");
            var firstNameCol = FindColumnIndex(headers, "nome", "firstname", "first name");
            var lastNameCol = FindColumnIndex(headers, "cognome", "lastname", "last name");
            var emailCol = FindColumnIndex(headers, "email", "mail", "posta");
            var departmentCol = FindColumnIndex(headers, "reparto", "department", "settore");
            var roleCol = FindColumnIndex(headers, "ruolo", "role", "qualifica");

            for (int row = 2; row <= Math.Min(rowCount, 51); row++) // Max 50 righe preview
            {
                preview.Add(new ImportEmployeeDto
                {
                    BadgeCode = GetCellValue(worksheet, row, badgeCodeCol),
                    FirstName = GetCellValue(worksheet, row, firstNameCol),
                    LastName = GetCellValue(worksheet, row, lastNameCol),
                    Email = GetCellValue(worksheet, row, emailCol),
                    Department = GetCellValue(worksheet, row, departmentCol),
                    Role = GetCellValue(worksheet, row, roleCol)
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore durante preview dipendenti");
        }

        return preview;
    }

    /// <summary>
    /// Preview taglie da Excel senza salvare
    /// </summary>
    public async Task<List<ImportSizeDto>> PreviewSizesAsync(Stream fileStream)
    {
        var preview = new List<ImportSizeDto>();

        try
        {
            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();

            if (worksheet == null) return preview;

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            if (rowCount <= 1) return preview;

            var headers = new List<string>();
            for (int col = 1; col <= worksheet.Dimension.Columns; col++)
            {
                headers.Add(worksheet.Cells[1, col].Value?.ToString()?.Trim() ?? "");
            }

            var badgeCodeCol = FindColumnIndex(headers, "badge", "codice", "matricola");
            var ppeTypeCol = FindColumnIndex(headers, "dpi", "tipo dpi", "tipologia", "articolo");
            var sizeCol = FindColumnIndex(headers, "taglia", "size", "misura");

            for (int row = 2; row <= Math.Min(rowCount, 51); row++)
            {
                preview.Add(new ImportSizeDto
                {
                    BadgeCode = GetCellValue(worksheet, row, badgeCodeCol),
                    PPETypeName = GetCellValue(worksheet, row, ppeTypeCol),
                    Size = GetCellValue(worksheet, row, sizeCol)
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore durante preview taglie");
        }

        return preview;
    }

    #region Helper Methods

    private int FindColumnIndex(List<string> headers, params string[] possibleNames)
    {
        for (int i = 0; i < headers.Count; i++)
        {
            var header = headers[i].ToLower();
            if (possibleNames.Any(name => header.Contains(name.ToLower())))
            {
                return i + 1; // EPPlus usa indice 1-based
            }
        }
        return -1;
    }

    private string GetCellValue(ExcelWorksheet worksheet, int row, int col)
    {
        if (col == -1) return string.Empty;
        return worksheet.Cells[row, col].Value?.ToString()?.Trim() ?? string.Empty;
    }

    private string DetermineUserRole(string? roleFromExcel)
    {
        if (string.IsNullOrWhiteSpace(roleFromExcel))
            return "User";

        var roleLower = roleFromExcel.ToLower();

        if (roleLower.Contains("admin") || roleLower.Contains("amministratore"))
            return "Admin";

        if (roleLower.Contains("manager") || roleLower.Contains("responsabile") ||
            roleLower.Contains("capo") || roleLower.Contains("dirigente"))
            return "Manager";

        return "User";
    }

    #endregion
}
