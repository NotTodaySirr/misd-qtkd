using QTKD.Api.DTOs;
using QTKD.Api.Entities;
using QTKD.Api.Exceptions;
using QTKD.Api.Repositories;

namespace QTKD.Api.Services;

public sealed class CustomerService(ICustomerRepository customerRepository) : ICustomerService
{
    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var customers = await customerRepository.GetAllAsync(ct);

        return customers.Select(MapToResponse).ToList();
    }

    public async Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException("Customer", id);
        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct = default)
    {
        var id = Guid.NewGuid();
        var customer = new Customer
        {
            Id = id,
            CustomerCode = $"KH-{DateTime.UtcNow.Year}-{id.ToString("N")[..20].ToUpperInvariant()}",
            Status = CustomerStatus.Active
        };
        ApplyProfile(customer, request);
        await customerRepository.AddAsync(customer, ct);
        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken ct = default)
    {
        var customer = await customerRepository.GetForUpdateAsync(id, ct)
            ?? throw new EntityNotFoundException("Customer", id);
        var status = request.Status ?? throw new DomainValidationException("status", "Customer status is required.");

        ApplyProfile(customer, request);
        customer.Status = status;
        await customerRepository.SaveChangesAsync(ct);
        return MapToResponse(customer);
    }

    private static void ApplyProfile(Customer customer, CreateCustomerRequest request)
    {
        customer.Name = request.Name.Trim();
        customer.Address = request.Address.Trim();
        customer.TaxCode = string.IsNullOrWhiteSpace(request.TaxCode) ? null : request.TaxCode.Trim();
        customer.Representative = request.Representative?.Trim();
        customer.ContactInfo = request.ContactInfo?.Trim();
    }

    private static CustomerResponse MapToResponse(Customer customer) =>
        new(
            customer.Id,
            customer.CustomerCode,
            customer.Name,
            customer.Address,
            customer.TaxCode,
            customer.Representative,
            customer.ContactInfo,
            customer.Status.ToString(),
            customer.CreatedAt);
}
