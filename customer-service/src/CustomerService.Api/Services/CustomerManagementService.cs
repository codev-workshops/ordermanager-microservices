using CustomerService.Api.Data;
using CustomerService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerService.Api.Services;

public class CustomerManagementService : ICustomerService
{
    private readonly CustomerDbContext _context;

    public CustomerManagementService(CustomerDbContext context)
    {
        _context = context;
    }

    public async Task<List<CustomerDto>> GetAllAsync(string? search = null)
    {
        var query = _context.Customers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(c =>
                c.Name.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term) ||
                c.City.ToLower().Contains(term));
        }

        var customers = await query.OrderBy(c => c.Id).ToListAsync();
        return customers.Select(CustomerDto.FromEntity).ToList();
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? null : CustomerDto.FromEntity(customer);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request)
    {
        ValidateFields(request.Name, request.Email);

        var normalizedEmail = request.Email.Trim();
        var exists = await _context.Customers.AnyAsync(c => c.Email.ToLower() == normalizedEmail.ToLower());
        if (exists)
            throw new InvalidOperationException($"A customer with email '{normalizedEmail}' already exists.");

        var customer = new Customer
        {
            Name = request.Name.Trim(),
            Email = normalizedEmail,
            Phone = (request.Phone ?? string.Empty).Trim(),
            Address = (request.Address ?? string.Empty).Trim(),
            City = (request.City ?? string.Empty).Trim(),
            State = (request.State ?? string.Empty).Trim(),
            ZipCode = (request.ZipCode ?? string.Empty).Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return CustomerDto.FromEntity(customer);
    }

    public async Task<CustomerDto> UpdateAsync(int id, UpdateCustomerRequest request)
    {
        ValidateFields(request.Name, request.Email);

        var customer = await _context.Customers.FindAsync(id)
            ?? throw new KeyNotFoundException($"Customer {id} not found.");

        var normalizedEmail = request.Email.Trim();
        var emailConflict = await _context.Customers.AnyAsync(c =>
            c.Id != id && c.Email.ToLower() == normalizedEmail.ToLower());
        if (emailConflict)
            throw new InvalidOperationException($"A customer with email '{normalizedEmail}' already exists.");

        customer.Name = request.Name.Trim();
        customer.Email = normalizedEmail;
        customer.Phone = (request.Phone ?? string.Empty).Trim();
        customer.Address = (request.Address ?? string.Empty).Trim();
        customer.City = (request.City ?? string.Empty).Trim();
        customer.State = (request.State ?? string.Empty).Trim();
        customer.ZipCode = (request.ZipCode ?? string.Empty).Trim();

        await _context.SaveChangesAsync();
        return CustomerDto.FromEntity(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null)
            return false;

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }

    private static void ValidateFields(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.");
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer email is required.");
    }
}
