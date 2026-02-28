using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace BadgeSystem.API.Controllers;

[Route("api/ppe/import")]
public class PPEImportController : BaseApiController
{
    private readonly PPEImportService _importService;
    private readonly ILogger<PPEImportController> _logger;

    public PPEImportController(
        PPEImportService importService,
        ILogger<PPEImportController> logger)
    {
        _importService = importService;
        _logger = logger;
    }

    /// <summary>
    /// Importa dipendenti da file Excel
    /// </summary>
    [HttpPost("employees")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ImportResultDto>> ImportEmployees(IFormFile file)
    {
        EnsureIsAdmin();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "File is required" });

        // Verifica estensione file
        var extension = Path.GetExtension(file.FileName).ToLower();
        if (extension != ".xlsx" && extension != ".xls")
            return BadRequest(new { message = "Only Excel files (.xlsx, .xls) are allowed" });

        // Limita dimensione file (10MB)
        if (file.Length > 10 * 1024 * 1024)
            return BadRequest(new { message = "File size cannot exceed 10MB" });

        try
        {
            using var stream = file.OpenReadStream();
            var result = await _importService.ImportEmployeesFromExcelAsync(stream);

            _logger.LogInformation($"Employees import completed: {result.SuccessfulImports}/{result.TotalRows} successful");

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during employees import");
            return StatusCode(500, new
            {
                message = "An error occurred during import",
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Importa taglie DPI da file Excel
    /// </summary>
    [HttpPost("sizes")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ImportResultDto>> ImportSizes(IFormFile file)
    {
        EnsureIsAdmin();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "File is required" });

        var extension = Path.GetExtension(file.FileName).ToLower();
        if (extension != ".xlsx" && extension != ".xls")
            return BadRequest(new { message = "Only Excel files (.xlsx, .xls) are allowed" });

        if (file.Length > 10 * 1024 * 1024)
            return BadRequest(new { message = "File size cannot exceed 10MB" });

        try
        {
            using var stream = file.OpenReadStream();
            var result = await _importService.ImportSizesFromExcelAsync(stream);

            _logger.LogInformation($"Sizes import completed: {result.SuccessfulImports}/{result.TotalRows} successful");

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during sizes import");
            return StatusCode(500, new
            {
                message = "An error occurred during import",
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Preview dipendenti da Excel senza importare
    /// </summary>
    [HttpPost("employees/preview")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<ImportEmployeeDto>>> PreviewEmployees(IFormFile file)
    {
        EnsureIsAdmin();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "File is required" });

        var extension = Path.GetExtension(file.FileName).ToLower();
        if (extension != ".xlsx" && extension != ".xls")
            return BadRequest(new { message = "Only Excel files (.xlsx, .xls) are allowed" });

        if (file.Length > 10 * 1024 * 1024)
            return BadRequest(new { message = "File size cannot exceed 10MB" });

        try
        {
            using var stream = file.OpenReadStream();
            var preview = await _importService.PreviewEmployeesAsync(stream);

            return Ok(preview);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during employees preview");
            return StatusCode(500, new
            {
                message = "An error occurred during preview",
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Preview taglie da Excel senza importare
    /// </summary>
    [HttpPost("sizes/preview")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<ImportSizeDto>>> PreviewSizes(IFormFile file)
    {
        EnsureIsAdmin();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "File is required" });

        var extension = Path.GetExtension(file.FileName).ToLower();
        if (extension != ".xlsx" && extension != ".xls")
            return BadRequest(new { message = "Only Excel files (.xlsx, .xls) are allowed" });

        if (file.Length > 10 * 1024 * 1024)
            return BadRequest(new { message = "File size cannot exceed 10MB" });

        try
        {
            using var stream = file.OpenReadStream();
            var preview = await _importService.PreviewSizesAsync(stream);

            return Ok(preview);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during sizes preview");
            return StatusCode(500, new
            {
                message = "An error occurred during preview",
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Download template Excel per import dipendenti
    /// </summary>
    [HttpGet("employees/template")]
    [Authorize(Roles = "Admin")]
    public IActionResult DownloadEmployeesTemplate()
    {
        EnsureIsAdmin();

        try
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Dipendenti");

            // Intestazioni
            var headers = new[] { "BadgeCode", "FirstName", "LastName", "Email", "Department", "Role" };
            var italianHeaders = new[] { "Codice Badge", "Nome", "Cognome", "Email", "Reparto", "Ruolo" };

            // Prima riga: intestazioni inglesi (usate dall'import)
            for (int col = 1; col <= headers.Length; col++)
            {
                var cell = worksheet.Cells[1, col];
                cell.Value = headers[col - 1];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(68, 114, 196));
                cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            // Seconda riga: esempio dati
            worksheet.Cells[2, 1].Value = "EMP001";
            worksheet.Cells[2, 2].Value = "Mario";
            worksheet.Cells[2, 3].Value = "Rossi";
            worksheet.Cells[2, 4].Value = "mario.rossi@example.com";
            worksheet.Cells[2, 5].Value = "IT";
            worksheet.Cells[2, 6].Value = "Employee";

            // Terza riga: altro esempio
            worksheet.Cells[3, 1].Value = "EMP002";
            worksheet.Cells[3, 2].Value = "Luigi";
            worksheet.Cells[3, 3].Value = "Bianchi";
            worksheet.Cells[3, 4].Value = "luigi.bianchi@example.com";
            worksheet.Cells[3, 5].Value = "HR";
            worksheet.Cells[3, 6].Value = "Manager";

            // Auto-fit colonne
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Aggiungi foglio con istruzioni
            var instructionsSheet = package.Workbook.Worksheets.Add("Istruzioni");
            instructionsSheet.Cells[1, 1].Value = "ISTRUZIONI PER L'IMPORT DIPENDENTI";
            instructionsSheet.Cells[1, 1].Style.Font.Bold = true;
            instructionsSheet.Cells[1, 1].Style.Font.Size = 14;

            int row = 3;
            instructionsSheet.Cells[row++, 1].Value = "1. Compilare il foglio 'Dipendenti' con i dati dei dipendenti";
            instructionsSheet.Cells[row++, 1].Value = "2. NON modificare le intestazioni della prima riga";
            instructionsSheet.Cells[row++, 1].Value = "3. BadgeCode: Codice univoco del badge (obbligatorio)";
            instructionsSheet.Cells[row++, 1].Value = "4. FirstName: Nome del dipendente (obbligatorio)";
            instructionsSheet.Cells[row++, 1].Value = "5. LastName: Cognome del dipendente (obbligatorio)";
            instructionsSheet.Cells[row++, 1].Value = "6. Email: Email aziendale (opzionale ma consigliato)";
            instructionsSheet.Cells[row++, 1].Value = "7. Department: Nome del reparto (opzionale)";
            instructionsSheet.Cells[row++, 1].Value = "8. Role: Ruolo (Employee, Manager, Admin)";
            instructionsSheet.Cells[row++, 1].Value = "";
            instructionsSheet.Cells[row++, 1].Value = "NOTE:";
            instructionsSheet.Cells[row++, 1].Value = "- Eliminare le righe di esempio prima dell'import";
            instructionsSheet.Cells[row++, 1].Value = "- Ogni dipendente riceverà una password generata automaticamente";
            instructionsSheet.Cells[row++, 1].Value = "- L'username sarà generato automaticamente dal BadgeCode";

            instructionsSheet.Cells[instructionsSheet.Dimension.Address].AutoFitColumns();

            // Converti in byte array
            var fileBytes = package.GetAsByteArray();
            var fileName = $"Template_Dipendenti_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating employees template");
            return StatusCode(500, new { message = "Error generating template", error = ex.Message });
        }
    }

    /// <summary>
    /// Download template Excel per import taglie
    /// </summary>
    [HttpGet("sizes/template")]
    [Authorize(Roles = "Admin")]
    public IActionResult DownloadSizesTemplate()
    {
        EnsureIsAdmin();

        try
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Taglie");

            // Intestazioni
            var headers = new[] { "BadgeCode", "PPETypeName", "Size" };

            // Prima riga: intestazioni
            for (int col = 1; col <= headers.Length; col++)
            {
                var cell = worksheet.Cells[1, col];
                cell.Value = headers[col - 1];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(68, 114, 196));
                cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            // Esempi dati
            worksheet.Cells[2, 1].Value = "EMP001";
            worksheet.Cells[2, 2].Value = "Scarpe Antinfortunistiche";
            worksheet.Cells[2, 3].Value = "42";

            worksheet.Cells[3, 1].Value = "EMP001";
            worksheet.Cells[3, 2].Value = "Tuta da Lavoro";
            worksheet.Cells[3, 3].Value = "L";

            worksheet.Cells[4, 1].Value = "EMP002";
            worksheet.Cells[4, 2].Value = "Scarpe Antinfortunistiche";
            worksheet.Cells[4, 3].Value = "44";

            worksheet.Cells[5, 1].Value = "EMP002";
            worksheet.Cells[5, 2].Value = "Guanti Protettivi";
            worksheet.Cells[5, 3].Value = "M";

            // Auto-fit colonne
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Aggiungi foglio con istruzioni
            var instructionsSheet = package.Workbook.Worksheets.Add("Istruzioni");
            instructionsSheet.Cells[1, 1].Value = "ISTRUZIONI PER L'IMPORT TAGLIE DPI";
            instructionsSheet.Cells[1, 1].Style.Font.Bold = true;
            instructionsSheet.Cells[1, 1].Style.Font.Size = 14;

            int row = 3;
            instructionsSheet.Cells[row++, 1].Value = "1. Compilare il foglio 'Taglie' con i dati delle taglie dei dipendenti";
            instructionsSheet.Cells[row++, 1].Value = "2. NON modificare le intestazioni della prima riga";
            instructionsSheet.Cells[row++, 1].Value = "3. BadgeCode: Codice badge del dipendente (deve esistere nel sistema)";
            instructionsSheet.Cells[row++, 1].Value = "4. PPETypeName: Nome del tipo di DPI (deve corrispondere esattamente)";
            instructionsSheet.Cells[row++, 1].Value = "5. Size: Taglia del DPI per quel dipendente";
            instructionsSheet.Cells[row++, 1].Value = "";
            instructionsSheet.Cells[row++, 1].Value = "ESEMPI DI TAGLIE:";
            instructionsSheet.Cells[row++, 1].Value = "- Abbigliamento: XS, S, M, L, XL, XXL, XXXL";
            instructionsSheet.Cells[row++, 1].Value = "- Scarpe: 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48";
            instructionsSheet.Cells[row++, 1].Value = "- Guanti: XS, S, M, L, XL";
            instructionsSheet.Cells[row++, 1].Value = "- Caschi: 52, 54, 56, 58, 60, 62";
            instructionsSheet.Cells[row++, 1].Value = "";
            instructionsSheet.Cells[row++, 1].Value = "NOTE:";
            instructionsSheet.Cells[row++, 1].Value = "- Un dipendente può avere più righe (una per ogni tipo di DPI)";
            instructionsSheet.Cells[row++, 1].Value = "- Il nome del tipo DPI deve corrispondere esattamente a quello nel sistema";
            instructionsSheet.Cells[row++, 1].Value = "- Eliminare le righe di esempio prima dell'import";
            instructionsSheet.Cells[row++, 1].Value = "- Le taglie esistenti verranno aggiornate, quelle nuove verranno create";

            instructionsSheet.Cells[instructionsSheet.Dimension.Address].AutoFitColumns();

            // Converti in byte array
            var fileBytes = package.GetAsByteArray();
            var fileName = $"Template_Taglie_DPI_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating sizes template");
            return StatusCode(500, new { message = "Error generating template", error = ex.Message });
        }
    }
}
