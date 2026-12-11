using CustomerService.Api.Data;
using CustomerService.Api.Models;
using CustomerService.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CustomerService.Api.Tests;

public class CustomerManagementServiceTests
{
    private static CustomerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var context = new CustomerDbContext(options);
        SeedData.Initialize(context);
        return context;
    }

    [Fact]
    public async Task GetAllAsync_ReturnsSeededCustomers()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);

        var customers = await service.GetAllAsync();

        Assert.Equal(3, customers.Count);
        Assert.Contains(customers, c => c.Name == "Acme Corp");
    }

    [Fact]
    public async Task GetAllAsync_FiltersBySearchTerm()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);

        var results = await service.GetAllAsync("globex");

        var customer = Assert.Single(results);
        Assert.Equal("Globex Inc", customer.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenMissing()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);

        var customer = await service.GetByIdAsync(9999);

        Assert.Null(customer);
    }

    [Fact]
    public async Task CreateAsync_PersistsNewCustomer()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);

        var created = await service.CreateAsync(new CreateCustomerRequest(
            Name: "Umbrella Corp",
            Email: "orders@umbrella.com",
            Phone: "555-0400",
            Address: "100 Raccoon Way",
            City: "Raccoon City",
            State: "CO",
            ZipCode: "80001"));

        Assert.True(created.Id > 0);
        Assert.Equal("Umbrella Corp", created.Name);
        Assert.Equal("orders@umbrella.com", created.Email);
        Assert.Equal(4, await context.Customers.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_ThrowsOnDuplicateEmail()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateCustomerRequest("Duplicate Acme", "ORDERS@ACME.COM")));
    }

    [Fact]
    public async Task CreateAsync_ThrowsOnMissingNameOrEmail()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateCustomerRequest("", "valid@example.com")));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateCustomerRequest("Valid Name", "   ")));
    }

    [Fact]
    public async Task UpdateAsync_UpdatesCustomerDetails()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);
        var existing = (await service.GetAllAsync()).First();

        var updated = await service.UpdateAsync(existing.Id, new UpdateCustomerRequest(
            Name: "Acme Corporation",
            Email: existing.Email,
            Phone: "555-9999",
            Address: "999 Updated Blvd",
            City: "Chicago",
            State: "IL",
            ZipCode: "60601"));

        Assert.Equal("Acme Corporation", updated.Name);
        Assert.Equal("555-9999", updated.Phone);
        Assert.Equal("Chicago", updated.City);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsKeyNotFound_WhenMissing()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.UpdateAsync(9999, new UpdateCustomerRequest("Ghost", "ghost@example.com")));
    }

    [Fact]
    public async Task DeleteAsync_RemovesCustomer_AndReturnsFalseWhenMissing()
    {
        using var context = CreateContext();
        var service = new CustomerManagementService(context);
        var existing = (await service.GetAllAsync()).First();

        Assert.True(await service.DeleteAsync(existing.Id));
        Assert.False(await service.DeleteAsync(existing.Id));
        Assert.Null(await service.GetByIdAsync(existing.Id));
    }
}
