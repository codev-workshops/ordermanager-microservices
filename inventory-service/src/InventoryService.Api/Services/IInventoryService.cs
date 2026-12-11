using InventoryService.Api.Models;

namespace InventoryService.Api.Services;

public interface IInventoryService
{
    Task<List<InventoryItem>> GetAllInventoryAsync(CancellationToken ct = default);
    Task<InventoryItem?> GetInventoryByProductIdAsync(int productId, CancellationToken ct = default);
    Task<InventoryItem> CreateInventoryItemAsync(CreateInventoryItemRequest request, CancellationToken ct = default);
    Task<InventoryItem?> UpdateInventoryItemAsync(int productId, UpdateInventoryItemRequest request, CancellationToken ct = default);
    Task<InventoryItem> RestockAsync(int productId, int quantity, CancellationToken ct = default);
    Task<InventoryItem> DeductStockAsync(int productId, int quantity, CancellationToken ct = default);
    Task<List<InventoryItem>> GetLowStockItemsAsync(CancellationToken ct = default);
}
