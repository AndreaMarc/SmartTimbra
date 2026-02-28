using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/ppe/inventory")]
public class PPEInventoryController : BaseApiController
{
    private readonly PPEInventoryService _inventoryService;

    public PPEInventoryController(PPEInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// Ottiene tutto l'inventario DPI con filtri opzionali
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<PPEInventoryDto>>> GetAll(
        [FromQuery] int? ppeTypeId = null,
        [FromQuery] bool lowStockOnly = false)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _inventoryService.GetAllInventoryAsync(ppeTypeId, lowStockOnly));
    }

    /// <summary>
    /// Ottiene dettagli di un inventario specifico
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPEInventoryDto>> GetById(int id)
    {
        EnsureIsAdminOrManager();
        var inventory = await _inventoryService.GetInventoryByIdAsync(id);

        if (inventory == null)
            return NotFound(new { message = "Inventory not found" });

        return Ok(inventory);
    }

    /// <summary>
    /// Ottiene inventario per tipo DPI e taglia
    /// </summary>
    [HttpGet("type/{ppeTypeId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPEInventoryDto>> GetByTypeAndSize(
        int ppeTypeId,
        [FromQuery] string? size = null)
    {
        EnsureIsAdminOrManager();
        var inventory = await _inventoryService.GetInventoryByTypeAndSizeAsync(ppeTypeId, size);

        if (inventory == null)
            return NotFound(new { message = "Inventory not found for this type and size" });

        return Ok(inventory);
    }

    /// <summary>
    /// Ottiene tutti gli alert per scorte basse
    /// </summary>
    [HttpGet("alerts")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<PPEInventoryDto>>> GetLowStockAlerts()
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _inventoryService.GetLowStockAlertsAsync());
    }

    /// <summary>
    /// Crea un nuovo record di inventario
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPEInventoryDto>> Create([FromBody] CreatePPEInventoryDto dto)
    {
        EnsureIsAdminOrManager();
        var inventory = await _inventoryService.CreateInventoryAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = inventory.Id }, inventory);
    }

    /// <summary>
    /// Aggiorna quantità inventario
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPEInventoryDto>> Update(int id, [FromBody] UpdatePPEInventoryDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _inventoryService.UpdateInventoryAsync(id, dto));
    }

    /// <summary>
    /// Modifica quantità inventario con motivo
    /// </summary>
    [HttpPost("{ppeTypeId}/adjust")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AdjustInventory(
        int ppeTypeId,
        [FromBody] AdjustInventoryDto dto)
    {
        EnsureIsAdminOrManager();
        await _inventoryService.AdjustInventoryAsync(
            ppeTypeId,
            dto.Size,
            dto.QuantityChange,
            dto.Reason ?? "Manual adjustment");
        return Ok(new { message = "Inventory adjusted successfully" });
    }

    /// <summary>
    /// Sincronizza quantità assegnate con gli articoli
    /// </summary>
    [HttpPost("sync/{ppeTypeId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> SyncInventory(int ppeTypeId)
    {
        EnsureIsAdminOrManager();
        await _inventoryService.SyncInventoryWithItemsAsync(ppeTypeId);
        return Ok(new { message = "Inventory synchronized successfully" });
    }

    /// <summary>
    /// Forza il controllo degli alert per un inventario specifico
    /// </summary>
    [HttpPost("{id}/check-alerts")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> CheckAlerts(int id)
    {
        EnsureIsAdminOrManager();
        await _inventoryService.CheckAndNotifyLowStockAsync(id);
        return Ok(new { message = "Alert check completed" });
    }
}

/// <summary>
/// DTO per modifica quantità inventario
/// </summary>
public class AdjustInventoryDto
{
    public string? Size { get; set; }
    public int QuantityChange { get; set; }
    public string? Reason { get; set; }
}
