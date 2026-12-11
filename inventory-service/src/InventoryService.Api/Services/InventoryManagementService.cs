using InventoryService.Api.Data;
using InventoryService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Api.Services;

public class InventoryManagementService : IInventoryService
{
    private readonly InventoryDbContext _context;

    public InventoryManagementService(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryItem>> GetAllInventoryAsync(CancellationToken ct = default)
    {
        return await _context.InventoryItems
            .OrderBy(i => i.ProductId)
            .ToListAsync(ct);
    }

    public async Task<InventoryItem?> GetInventoryByProductIdAsync(int productId, CancellationToken ct = default)
    {
        return await _context.InventoryItems
            .FirstOrDefaultAsync(i => i.ProductId == productId, ct);
    }

    public async Task<InventoryItem> CreateInventoryItemAsync(CreateInventoryItemRequest request, CancellationToken ct = default)
    {
        if (request.QuantityOnHand < 0)
            throw new ArgumentOutOfRangeException(nameof(request), "QuantityOnHand cannot be negative.");
        if (request.ReorderLevel < 0)
            throw new ArgumentOutOfRangeException(nameof(request), "ReorderLevel cannot be negative.");

        var exists = await _context.InventoryItems.AnyAsync(i => i.ProductId == request.ProductId, ct);
        if (exists)
            throw new InvalidOperationException($"Inventory record already exists for product {request.ProductId}.");

        var item = new InventoryItem
        {
            ProductId = request.ProductId,
            ProductName = request.ProductName,
            ProductSku = request.ProductSku,
            QuantityOnHand = request.QuantityOnHand,
            ReorderLevel = request.ReorderLevel,
            WarehouseLocation = request.WarehouseLocation,
            LastRestocked = DateTime.UtcNow
        };

        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync(ct);
        return item;
    }

    public async Task<InventoryItem?> UpdateInventoryItemAsync(int productId, UpdateInventoryItemRequest request, CancellationToken ct = default)
    {
        var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId, ct);
        if (item is null) return null;

        if (request.ProductName is not null) item.ProductName = request.ProductName;
        if (request.ProductSku is not null) item.ProductSku = request.ProductSku;
        if (request.ReorderLevel.HasValue)
        {
            if (request.ReorderLevel.Value < 0)
                throw new ArgumentOutOfRangeException(nameof(request), "ReorderLevel cannot be negative.");
            item.ReorderLevel = request.ReorderLevel.Value;
        }
        if (request.WarehouseLocation is not null) item.WarehouseLocation = request.WarehouseLocation;

        await _context.SaveChangesAsync(ct);
        return item;
    }

    public async Task<InventoryItem> RestockAsync(int productId, int quantity, CancellationToken ct = default)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Restock quantity must be positive.");

        var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId, ct)
            ?? throw new KeyNotFoundException($"No inventory record for product {productId}");

        item.QuantityOnHand += quantity;
        item.LastRestocked = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
        return item;
    }

    public async Task<InventoryItem> DeductStockAsync(int productId, int quantity, CancellationToken ct = default)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Deduct quantity must be positive.");

        var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId, ct)
            ?? throw new KeyNotFoundException($"No inventory record for product {productId}");

        if (item.QuantityOnHand < quantity)
            throw new InvalidOperationException($"Insufficient stock for {item.ProductName}. Available: {item.QuantityOnHand}");

        item.QuantityOnHand -= quantity;
        await _context.SaveChangesAsync(ct);
        return item;
    }

    public async Task<List<InventoryItem>> GetLowStockItemsAsync(CancellationToken ct = default)
    {
        return await _context.InventoryItems
            .Where(i => i.QuantityOnHand <= i.ReorderLevel)
            .OrderBy(i => i.QuantityOnHand)
            .ToListAsync(ct);
    }
}
