namespace SalesInventory.Application.Customers;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync(string? search, CancellationToken cancellationToken = default);

    Task<CustomerDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<CustomerDto> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);

    Task<CustomerDto> UpdateAsync(int id, CreateCustomerRequest request, CancellationToken cancellationToken = default);
}
