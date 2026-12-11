namespace InventoryService.Api.Models;

public record RestockRequest(int Quantity);

public record DeductStockRequest(int Quantity);

public record CreateInventoryItemRequest(
    int ProductId,
    string ProductName,
    string ProductSku,
    int QuantityOnHand,
    int ReorderLevel = 10,
    string WarehouseLocation = "");

public record UpdateInventoryItemRequest(
    string? ProductName,
    string? ProductSku,
    int? ReorderLevel,
    string? WarehouseLocation);
