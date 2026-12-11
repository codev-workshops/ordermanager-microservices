using InventoryService.Api.Data;
using InventoryService.Api.Models;
using InventoryService.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace InventoryService.Api.Tests;

public class InventoryManagementServiceTests
{
    private static InventoryDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var context = new InventoryDbContext(options);
        SeedData.Initialize(context);
        return context;
    }

    [Fact]
    public async Task GetAllInventory_ReturnsSeededItems()
    {
        using var context = CreateContext();
        var service = new InventoryManagementService(context);

        var items = await service.GetAllInventoryAsync();

        Assert.Equal(5, items.Count);
        Assert.Equal("Widget A", items[0].ProductName);
    }

    [Fact]
    public async Task GetInventoryByProductId_ReturnsNull_WhenNotFound()
    {
        using var context = CreateContext();
        var service = new InventoryManagementService(context);

        var item = await service.GetInventoryByProductIdAsync(999);

        Assert.Null(item);
    }

    [Fact]
    public async Task Restock_IncreasesQuantityOnHand()
    {
        using var context = CreateContext();
        var service = new InventoryManagementService(context);

        var updated = await service.RestockAsync(1, 25);

        Assert.Equal(75, updated.QuantityOnHand);
    }

    [Fact]
    public async Task DeductStock_DecreasesQuantityOnHand()
    {
        using var context = CreateContext();
        var service = new InventoryManagementService(context);

        var updated = await service.DeductStockAsync(1, 15);

        Assert.Equal(35, updated.QuantityOnHand);
    }

    [Fact]
    public async Task DeductStock_ThrowsOnInsufficientStock()
    {
        using var context = CreateContext();
        var service = new InventoryManagementService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeductStockAsync(1, 99999));
    }

    [Fact]
    public async Task GetLowStockItems_ReturnsItemsAtOrBelowReorderLevel()
    {
        using var context = CreateContext();
        var service = new InventoryManagementService(context);

        await service.DeductStockAsync(1, 45);
        var lowStock = await service.GetLowStockItemsAsync();

        var item = Assert.Single(lowStock);
        Assert.Equal(1, item.ProductId);
        Assert.Equal(5, item.QuantityOnHand);
    }

    [Fact]
    public async Task CreateInventoryItem_PersistsNewItem()
    {
        using var context = CreateContext();
        var service = new InventoryManagementService(context);

        var created = await service.CreateInventoryItemAsync(
            new CreateInventoryItemRequest(99, "New Item", "NEW-099", 40, 5, "B-01"));

        Assert.Equal(99, created.ProductId);
        Assert.Equal(40, created.QuantityOnHand);
    }
}
