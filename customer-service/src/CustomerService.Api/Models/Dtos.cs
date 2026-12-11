namespace CustomerService.Api.Models;

public record CustomerDto(
    int Id,
    string Name,
    string Email,
    string Phone,
    string Address,
    string City,
    string State,
    string ZipCode,
    DateTime CreatedAt)
{
    public static CustomerDto FromEntity(Customer customer) => new(
        customer.Id,
        customer.Name,
        customer.Email,
        customer.Phone,
        customer.Address,
        customer.City,
        customer.State,
        customer.ZipCode,
        customer.CreatedAt);
}

public record CreateCustomerRequest(
    string Name,
    string Email,
    string Phone = "",
    string Address = "",
    string City = "",
    string State = "",
    string ZipCode = "");

public record UpdateCustomerRequest(
    string Name,
    string Email,
    string Phone = "",
    string Address = "",
    string City = "",
    string State = "",
    string ZipCode = "");
