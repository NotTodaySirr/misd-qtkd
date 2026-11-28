using Microsoft.EntityFrameworkCore;
using QTKD.Api.Data;
using QTKD.Api.Entities;

namespace QTKD.Api.Repositories;

public sealed class CustomerRepository(QtkdDbContext dbContext) : ICustomerRepository
{
    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct = default)
    {
        return await dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.CustomerCode)
            .ToListAsync(ct);
    }
}
