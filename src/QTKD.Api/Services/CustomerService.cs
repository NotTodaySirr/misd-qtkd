using QTKD.Api.DTOs;
using QTKD.Api.Repositories;

namespace QTKD.Api.Services;

public sealed class CustomerService(ICustomerRepository customerRepository) : ICustomerService
{
    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var customers = await customerRepository.GetAllAsync(ct);

        return customers
            .Select(c => new CustomerResponse(
                c.Id,
                c.CustomerCode,
                c.Name,
                c.Address,
                c.TaxCode,
                c.Representative,
                c.ContactInfo,
                c.Status.ToString(),
                c.CreatedAt))
            .ToList();
    }
}
