using BadgeSystem.API.Data;
using BadgeSystem.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BadgeSystem.API.Jobs;

public class PPEInventoryAlertJob
{
    private readonly ApplicationDbContext _context;
    private readonly PPEInventoryService _inventoryService;
    private readonly ILogger<PPEInventoryAlertJob> _logger;

    public PPEInventoryAlertJob(
        ApplicationDbContext context,
        PPEInventoryService inventoryService,
        ILogger<PPEInventoryAlertJob> logger)
    {
        _context = context;
        _inventoryService = inventoryService;
        _logger = logger;
    }

    /// <summary>
    /// Controlla i livelli di inventario e invia alert per scorte basse
    /// Eseguito daily alle 10:00
    /// </summary>
    public async Task CheckInventoryLevels()
    {
        _logger.LogInformation("Starting inventory level check job");

        try
        {
            // Ottieni tutti gli alert per scorte basse
            var lowStockItems = await _inventoryService.GetLowStockAlertsAsync();

            _logger.LogInformation($"Found {lowStockItems.Count} low stock items");

            int alertsSent = 0;

            foreach (var item in lowStockItems)
            {
                try
                {
                    // Trova il record completo di inventory dal database
                    var inventory = await _context.PPEInventories
                        .Include(i => i.PPEType)
                        .FirstOrDefaultAsync(i => i.Id == item.Id);

                    if (inventory != null)
                    {
                        // CheckAndNotifyLowStockAsync crea automaticamente le notifiche e invia email
                        await _inventoryService.CheckAndNotifyLowStockAsync(inventory.Id);
                        alertsSent++;

                        _logger.LogInformation($"Low stock alert sent for {inventory.PPEType.Name} (Size: {inventory.Size ?? "N/A"}, Available: {item.QuantityAvailable})");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error sending low stock alert for inventory {item.Id}");
                }
            }

            _logger.LogInformation($"Inventory level check job completed. Alerts sent: {alertsSent}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in inventory level check job");
            throw;
        }
    }
}
